using UnityEngine;

namespace FaroNorte
{
    public enum Tipo { Canon, Doble, Radar, Hielo, Rayo }

    public class Torre : MonoBehaviour
    {
        public Tipo tipo;
        public string titulo;
        public Color color;
        public Transform cabezal;
        public Transform[] bocas;
        public Proyectil proyectil;
        public Material luz;
        public float alcance, intervalo;
        public int potencia;
        public int Disparos { get; private set; }

        private Defensa partida;
        private float proximo;
        public void Conectar(Defensa juego) => partida = juego;

        private void Update()
        {
            if (!partida || !partida.EnCombate || Time.timeScale == 0) return;
            Enemigo blanco = null;
            foreach (var e in partida.enemigos)
            {
                var d = e.transform.position - transform.position;
                if (d.x * d.x + d.z * d.z > alcance * alcance) continue;
                if (!blanco || e.Progreso > blanco.Progreso) blanco = e;
            }
            if (!blanco) return;
            Vector3 direccion = blanco.Centro - cabezal.position;
            direccion.y = 0;
            if (direccion.sqrMagnitude > 0.001f)
            {
                var giro = Quaternion.LookRotation(direccion);
                cabezal.rotation = Quaternion.RotateTowards(cabezal.rotation, giro, 350 * Time.deltaTime);
                if (Quaternion.Angle(cabezal.rotation, giro) > 6) return;
            }
            if (Time.time < proximo) return;
            proximo = Time.time + intervalo;
            Disparos++;
            foreach (Transform boca in bocas)
            {
                if (tipo == Tipo.Radar || tipo == Tipo.Rayo)
                    Descargar(boca.position, blanco);
                else
                    Instantiate(proyectil, boca.position, boca.rotation).Lanzar(partida, blanco, potencia, tipo == Tipo.Hielo);
            }
        }

        private void Descargar(Vector3 inicio, Enemigo actual)
        {
            // El radar concentra el disparo. La bobina salta sin repetir blanco.
            Enemigo primero = actual;
            int saltos = tipo == Tipo.Rayo ? 3 : 1;
            for (int i = 0; i < saltos && actual; ++i)
            {
                Vector3 fin = actual.Centro;
                var rayo = new GameObject("방전").AddComponent<LineRenderer>();
                rayo.sharedMaterial = luz;
                rayo.startWidth = 0.105f;
                rayo.endWidth = 0.045f;
                rayo.positionCount = 6;
                for (int n = 0; n < 6; n++)
                {
                    var punto = Vector3.Lerp(inicio, fin, n / 5f);
                    if (tipo == Tipo.Rayo && n > 0 && n < 5) punto += Random.insideUnitSphere * 0.18f;
                    rayo.SetPosition(n, punto);
                }
                Destroy(rayo.gameObject, 0.15f);
                actual.Recibir(potencia - i);
                if (i == saltos - 1) break;
                inicio = fin;
                float distancia = 3.4f;
                Enemigo siguiente = null;
                foreach (var e in partida.enemigos)
                {
                    if (e == primero || e == actual) continue;
                    float d = Vector3.Distance(inicio, e.Centro);
                    if (d >= distancia) continue;
                    siguiente = e;
                    distancia = d;
                }
                actual = siguiente;
            }
        }
    }
}
