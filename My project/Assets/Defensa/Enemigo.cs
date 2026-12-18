using UnityEngine;

namespace FaroNorte
{
    public class Enemigo : MonoBehaviour
    {
        public Animator modelo;
        public Transform barra;
        public Transform frente;
        public float velocidad = 2.25f;
        public Vector3 Centro => transform.position + Vector3.up * 0.67f;
        public bool Vivo => vida > 0;
        public float Progreso { get; private set; }
        public bool Congelado => Time.time < finHielo;
        public bool Atacando { get; private set; }

        private Defensa partida;
        private Transform[] ruta;
        private int tramo, vida, maxima;
        private float salida, finHielo, impacto;

        public void Preparar(Defensa juego, int salud)
        {
            partida = juego;
            ruta = juego.camino;
            vida = maxima = salud;
            salida = Time.time + 0.65f;
            transform.SetPositionAndRotation(ruta[0].position, Quaternion.LookRotation(ruta[1].position - ruta[0].position));
            // La versión local puede incluir el modelo y los clips de Adobe.
            if (juego.ModeloLocal != null)
            {
                modelo.gameObject.SetActive(false);
                modelo = Instantiate(juego.ModeloLocal, transform, false);
            }
            modelo.Play("Idle");
            barra.rotation = juego.camara.transform.rotation;
        }

        private void LateUpdate()
        {
            if (partida) barra.rotation = partida.camara.transform.rotation;
        }

        private void Update()
        {
            if (!Vivo || !partida.EnCombate || Time.timeScale == 0 || Time.time < salida) return;
            if (Atacando)
            {
                if (Time.time >= impacto)
                {
                    partida.GolpearFaro();
                    Retirar();
                }
                return;
            }
            if (tramo == 0)
            {
                modelo.CrossFadeInFixedTime("Walk", 0.12f);
                tramo = 1;
            }
            modelo.speed = Congelado ? 0.42f : 1f;
            Vector3 destino = ruta[tramo].position;
            Vector3 delta = destino - transform.position;
            if (delta.sqrMagnitude > 0.00001f)
                transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(delta), 460 * Time.deltaTime);
            Vector3 siguiente = Vector3.MoveTowards(transform.position, destino, velocidad * modelo.speed * Time.deltaTime);
            Progreso += Vector3.Distance(transform.position, siguiente);
            transform.position = siguiente;
            if (siguiente != destino) return;
            tramo++;
            if (tramo < ruta.Length) return;
            Atacando = true;
            modelo.speed = 1;
            modelo.CrossFadeInFixedTime("Attack", 0.08f);
            impacto = Time.time + 0.8f;
        }

        public void Recibir(int cantidad, float hielo = 0)
        {
            if (!Vivo || !partida.EnCombate) return;
            if (hielo > 0) finHielo = Mathf.Max(finHielo, Time.time + hielo);
            vida = Mathf.Max(0, vida - cantidad);
            frente.localScale = new Vector3((float)vida / maxima, 1, 1);
            if (!Vivo) Retirar();
        }

        private void Retirar()
        {
            vida = 0;
            partida.enemigos.Remove(this);
            Destroy(gameObject);
        }
    }
}
