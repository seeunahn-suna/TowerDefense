using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FaroNorte
{
    public class Defensa : MonoBehaviour
    {
        public Camera camara;
        public Transform[] camino, bases;
        public Torre[] catalogo;
        public Enemigo invasor;
        public Text vida, ronda, aviso, accion, resultado, resumen, ritmo;
        public Button empezar, pausa, velocidad, volver, reinicio;
        public Button[] fichas;
        public Image[] marcas;
        public GameObject panel;
        public readonly List<Enemigo> enemigos = new List<Enemigo>();
        public bool EnCombate { get; private set; }
        public int Integridad { get; private set; } = 4;
        public int Oleada { get; private set; } = 1;
        public bool Final { get; private set; }
        public Animator ModeloLocal { get; private set; }

        private readonly int[] salud = { 44, 54, 62 };
        private readonly int[] cantidad = { 7, 10, 13 };
        private Torre[] torres;
        private int faltan, elegido, multiplicador = 1;
        private float siguiente;
        private bool pausado;

        private void Awake()
        {
            Time.timeScale = 1;
            var local = Resources.Load<GameObject>("InvasorMixamo");
            ModeloLocal = local ? local.GetComponent<Animator>() : null;
            torres = new Torre[bases.Length];
            for (int i = 0; i < torres.Length; i++)
            {
                torres[i] = bases[i].GetComponentInChildren<Torre>();
                torres[i].Conectar(this);
            }
            for (int i = 0; i < fichas.Length; i++)
            {
                int indice = i;
                fichas[i].onClick.AddListener(() => Elegir(indice));
            }
            empezar.onClick.AddListener(Iniciar);
            pausa.onClick.AddListener(Pausar);
            volver.onClick.AddListener(Pausar);
            reinicio.onClick.AddListener(() => SceneManager.LoadScene(gameObject.scene.name));
            velocidad.onClick.AddListener(CambiarRitmo);
            panel.SetActive(false);
            Preparar();
        }

        private void Preparar()
        {
            EnCombate = false;
            ronda.text = $"OLEADA   {Oleada} / {cantidad.Length}";
            vida.text = $"FARO   {Integridad} / 4";
            accion.text = Oleada == 1 ? "Iniciar oleada" : "Siguiente oleada";
            empezar.interactable = true;
            foreach (var b in fichas) b.interactable = true;
            Elegir(-1);
            faltan = cantidad[Oleada - 1];
        }

        public void Elegir(int indice)
        {
            if (EnCombate || pausado || Final) return;
            elegido = indice;
            for (int i = 0; i < marcas.Length; i++) marcas[i].enabled = i == elegido;
            aviso.text = elegido < 0 ? "Elige una torre y pulsa una base para sustituirla." :
                catalogo[elegido].titulo + "   /   Elige una base en la isla.";
        }

        public void Instalar(int indice)
        {
            if (EnCombate || pausado || Final || elegido < 0) return;
            var anterior = torres[indice];
            var nueva = Instantiate(catalogo[elegido], bases[indice], false);
            nueva.transform.localPosition = Vector3.zero;
            nueva.transform.localRotation = Quaternion.identity;
            nueva.Conectar(this);
            anterior.gameObject.SetActive(false);
            Destroy(anterior.gameObject);
            torres[indice] = nueva;
            Elegir(-1);
        }

        public void Iniciar()
        {
            if (EnCombate || pausado || Final) return;
            Elegir(-1);
            EnCombate = true;
            empezar.interactable = false;
            foreach (var b in fichas) b.interactable = false;
            siguiente = Time.time;
            aviso.text = "Defiende el faro. Podrás cambiar torres al final de la oleada.";
        }

        private void Update()
        {
            camara.orthographicSize = Mathf.Max(9.05f, 14.4f / camara.aspect);
            if (Final) return;
            if (Input.GetKeyDown(KeyCode.Escape)) Pausar();
            if (pausado) return;
            if (!EnCombate)
            {
                if (Input.GetKeyDown(KeyCode.Space)) Iniciar();
                if (elegido >= 0 && Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject()
                    && Physics.Raycast(camara.ScreenPointToRay(Input.mousePosition), out var hit))
                {
                    for (int i = 0; i < bases.Length; i++)
                        if (hit.transform == bases[i]) Instalar(i);
                }
                return;
            }
            if (faltan > 0 && Time.time >= siguiente)
            {
                var nuevo = Instantiate(invasor);
                nuevo.Preparar(this, salud[Oleada - 1]);
                enemigos.Add(nuevo);
                siguiente = Time.time + 1.58f - 0.13f * Oleada;
                --faltan;
            }
            int restantes = enemigos.Count + faltan;
            accion.text = restantes == 1 ? "1 enemigo" : $"{restantes} enemigos";
            if (restantes > 0) return;
            if (Oleada == cantidad.Length) Terminar(true);
            else { Oleada++; Preparar(); }
        }

        public void GolpearFaro()
        {
            if (Final) return;
            Integridad--;
            vida.text = $"FARO   {Integridad} / 4";
            if (Integridad == 0) Terminar(false);
        }

        public void CambiarRitmo()
        {
            if (pausado || Final) return;
            multiplicador = multiplicador == 1 ? 2 : 1;
            ritmo.text = multiplicador + "x";
            Time.timeScale = multiplicador;
        }

        public void Pausar()
        {
            if (Final) return;
            pausado = !pausado;
            Time.timeScale = pausado ? 0 : multiplicador;
            resultado.text = "En pausa";
            resumen.text = "La defensa se ha detenido.";
            panel.SetActive(pausado);
        }

        private void Terminar(bool victoria)
        {
            Final = true;
            EnCombate = false;
            resultado.text = victoria ? "Faro a salvo" : "El faro ha caído";
            reinicio.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -100);
            resumen.text = victoria ? "Resististe las tres oleadas." : $"La defensa cedió en la oleada {Oleada}.";
            volver.gameObject.SetActive(false);
            panel.SetActive(true);
            Time.timeScale = 0;
        }

        private void OnDestroy() => Time.timeScale = 1;
    }
}
