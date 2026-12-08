using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ZonaDialogoCliente : MonoBehaviour
{
    [SerializeField]
    private DialogoClienteMision cliente;

    private void Awake()
    {
        if (cliente == null)
        {
            cliente =
                GetComponentInParent<DialogoClienteMision>();
        }

        Collider zona = GetComponent<Collider>();

        if (zona != null && !zona.isTrigger)
        {
            Debug.LogWarning(
                "ZonaDialogoCliente necesita Is Trigger activado.",
                this
            );
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        EntradaClienteJugador jugador =
            other.GetComponentInParent<EntradaClienteJugador>();

        if (jugador == null || cliente == null)
        {
            return;
        }

        jugador.EstablecerClienteCercano(cliente);

        Debug.Log("Presiona E para hablar con el cliente.");
    }

    private void OnTriggerStay(Collider other)
    {
        EntradaClienteJugador jugador =
            other.GetComponentInParent<EntradaClienteJugador>();

        if (jugador != null && cliente != null)
        {
            jugador.EstablecerClienteCercano(cliente);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        EntradaClienteJugador jugador =
            other.GetComponentInParent<EntradaClienteJugador>();

        if (jugador != null && cliente != null)
        {
            jugador.QuitarClienteCercano(cliente);
        }
    }
}