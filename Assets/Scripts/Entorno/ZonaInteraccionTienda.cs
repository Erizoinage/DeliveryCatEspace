using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ZonaInteraccionTienda : MonoBehaviour
{
    [SerializeField] private Tienda tienda;

    private readonly Dictionary<EntradaTiendaJugador, int> collidersDentro =
        new Dictionary<EntradaTiendaJugador, int>();

    private void Awake()
    {
        if (tienda == null)
        {
            tienda = GetComponentInParent<Tienda>();
        }

        Collider zona = GetComponent<Collider>();

        if (zona != null)
        {
            zona.isTrigger = true;
        }

        if (tienda == null)
        {
            Debug.LogError(
                "ZonaInteraccionTienda no encontró el componente Tienda.",
                this
            );
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        EntradaTiendaJugador jugador =
            other.GetComponentInParent<EntradaTiendaJugador>();

        if (jugador == null || tienda == null)
        {
            return;
        }

        if (collidersDentro.TryGetValue(jugador, out int cantidad))
        {
            collidersDentro[jugador] = cantidad + 1;
            return;
        }

        collidersDentro.Add(jugador, 1);
        jugador.EstablecerTiendaCercana(tienda);

        Debug.Log("Presiona E para hablar.");
    }

    private void OnTriggerExit(Collider other)
    {
        EntradaTiendaJugador jugador =
            other.GetComponentInParent<EntradaTiendaJugador>();

        if (jugador == null || tienda == null)
        {
            return;
        }

        if (!collidersDentro.TryGetValue(jugador, out int cantidad))
        {
            return;
        }

        cantidad--;

        if (cantidad > 0)
        {
            collidersDentro[jugador] = cantidad;
            return;
        }

        collidersDentro.Remove(jugador);
        jugador.QuitarTiendaCercana(tienda);
    }

    private void OnDisable()
    {
        if (tienda != null)
        {
            foreach (EntradaTiendaJugador jugador in collidersDentro.Keys)
            {
                if (jugador != null)
                {
                    jugador.QuitarTiendaCercana(tienda);
                }
            }
        }

        collidersDentro.Clear();
    }
}