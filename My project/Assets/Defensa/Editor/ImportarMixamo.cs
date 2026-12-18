using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace FaroNorte.Editor
{
    public static class ImportarMixamo
    {
        // Esta carpeta local está excluida del repositorio, incluidos los metadatos.
        private const string Raiz = "Assets/MixamoLocal/";
        private const string Destino = Raiz + "Resources/InvasorMixamo.prefab";
        private static readonly string[] Estados = { "Idle", "Walk", "Attack" };

        [MenuItem("Faro Norte/Importar tres FBX de Mixamo", true)]
        private static bool Disponible() => !EditorApplication.isPlayingOrWillChangePlaymode;

        [MenuItem("Faro Norte/Importar tres FBX de Mixamo")]
        public static void Seleccionar()
        {
            var ruta = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            var archivos = new string[3];
            for (int i = 0; i < Estados.Length; ++i)
            {
                string pista = i == 0 ? "With Skin" : i == 1 ? "In Place" : "golpe";
                archivos[i] = EditorUtility.OpenFilePanel($"Elige {Estados[i]} ({pista})", ruta, "fbx");
                if (string.IsNullOrEmpty(archivos[i])) return;
                ruta = Path.GetDirectoryName(archivos[i]);
            }
            if (File.Exists(Destino) && !EditorUtility.DisplayDialog("Faro Norte",
                "¿Sustituir el enemigo de Mixamo de esta copia local?", "Sustituir", "Cancelar")) return;
            Integrar(archivos);
        }

        public static void Integrar(string[] archivos)
        {
            if (archivos.Length != 3 || archivos.Any(p => !File.Exists(p)) ||
                archivos.Distinct(StringComparer.OrdinalIgnoreCase).Count() != 3)
                throw new ArgumentException("Elige tres FBX distintos del mismo personaje en orden Idle, Walk y Attack.");

            Directory.CreateDirectory(Raiz + "Resources");
            AssetDatabase.Refresh();
            // Mantener la última versión válida si la importación falla.
            string carpeta = AssetDatabase.GenerateUniqueAssetPath(Raiz + "Personaje");
            Directory.CreateDirectory(carpeta);
            AssetDatabase.Refresh();
            var clips = new AnimationClip[3];
            GameObject personaje = null;
            Avatar avatar = null;
            for (int i = 0; i < Estados.Length; ++i)
            {
                var fbx = carpeta + "/" + Estados[i] + ".fbx";
                File.Copy(archivos[i], fbx);
                AssetDatabase.ImportAsset(fbx, ImportAssetOptions.ForceSynchronousImport);
                var importador = (ModelImporter)AssetImporter.GetAtPath(fbx);
                importador.animationType = ModelImporterAnimationType.Human;
                importador.importAnimation = true;
                importador.avatarSetup = i == 0 ? ModelImporterAvatarSetup.CreateFromThisModel
                                              : ModelImporterAvatarSetup.CopyFromOther;
                if (i > 0) importador.sourceAvatar = avatar;
                var tomas = importador.defaultClipAnimations;
                if (tomas.Length != 1) throw new InvalidDataException($"Se necesita un clip en {fbx}.");
                var toma = tomas[0];
                toma.name = Estados[i];
                toma.loopTime = i < 2;
                toma.lockRootRotation = true;
                toma.lockRootHeightY = true;
                toma.lockRootPositionXZ = true;
                importador.clipAnimations = tomas;
                importador.SaveAndReimport();
                if (i == 0)
                {
                    personaje = AssetDatabase.LoadAssetAtPath<GameObject>(fbx);
                    avatar = personaje.GetComponent<Animator>()?.avatar;
                    if (!avatar || !avatar.isValid || !avatar.isHuman || !personaje.GetComponentInChildren<SkinnedMeshRenderer>())
                        throw new InvalidDataException("Usa Idle con el personaje incluido (With Skin) y un rig humanoide válido.");
                }
                clips[i] = AssetDatabase.LoadAllAssetsAtPath(fbx).OfType<AnimationClip>()
                    .FirstOrDefault(c => c.name == Estados[i] && c.isHumanMotion && c.length > 0);
                if (!clips[i]) throw new InvalidDataException($"No hay animación humanoide válida en {fbx}.");
            }

            var controller = AnimatorController.CreateAnimatorControllerAtPath(carpeta + "/Invasor.controller");
            var maquina = controller.layers[0].stateMachine;
            for (int i = 0; i < clips.Length; ++i)
            {
                var estado = maquina.AddState(Estados[i], new Vector3(310, 40 + i * 74, 0));
                estado.motion = clips[i];
                if (i == 0) maquina.defaultState = estado;
            }

            var modelo = UnityEngine.Object.Instantiate(personaje);
            try
            {
                modelo.name = "침입자";
                var anim = modelo.GetComponent<Animator>();
                anim.applyRootMotion = false;
                anim.runtimeAnimatorController = controller;
                float altura = anim.humanScale;
                if (altura > 0) modelo.transform.localScale *= 0.85f / altura;
                if (!PrefabUtility.SaveAsPrefabAsset(modelo, Destino))
                    throw new IOException("Unity no pudo guardar el prefab local.");
                AssetDatabase.SaveAssets();
                Debug.Log("Enemigo de Mixamo listo. Inicia una oleada para verlo.");
            }
            finally { UnityEngine.Object.DestroyImmediate(modelo); }
        }
    }
}
