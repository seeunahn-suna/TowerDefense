using UnityEngine;

namespace FaroNorte
{
    public class Proyectil : MonoBehaviour
    {
        public float rapidez = 16f;
        public LineRenderer onda;
        private Defensa partida;
        private Enemigo blanco;
        private bool hielo;
        private int potencia;
        private float expansion;

        public void Lanzar(Defensa juego, Enemigo objetivo, int fuerza, bool congelar)
        {
            partida = juego;
            blanco = objetivo;
            potencia = fuerza;
            hielo = congelar;
        }

        private void Update()
        {
            if (Time.timeScale == 0) return;
            if (expansion > 0)
            {
                expansion += Time.deltaTime * 8;
                transform.localScale = Vector3.one * expansion;
                if (expansion >= 2.5f) Destroy(gameObject);
                return;
            }
            if (!blanco || !blanco.Vivo || !partida.EnCombate)
            {
                Destroy(gameObject);
                return;
            }
            transform.position = Vector3.MoveTowards(transform.position, blanco.Centro, rapidez * Time.deltaTime);
            if (transform.position != blanco.Centro) return;
            if (!hielo)
            {
                blanco.Recibir(potencia);
                Destroy(gameObject);
                return;
            }
            for (int i = partida.enemigos.Count - 1; i >= 0; --i)
            {
                Enemigo e = partida.enemigos[i];
                if (Vector3.Distance(transform.position, e.Centro) <= 2.5f) e.Recibir(potencia, 2.2f);
            }
            transform.GetChild(0).gameObject.SetActive(false);
            onda.enabled = true;
            expansion = 0.1f;
        }
    }
}
