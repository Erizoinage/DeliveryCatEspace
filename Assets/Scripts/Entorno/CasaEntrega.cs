using UnityEngine;

[RequireComponent(typeof(Collider))]
public class CasaEntrega : MonoBehaviour
{
    private Collider zonaEntrega;

    private void Awake()
    {
        zonaEntrega = GetComponent<Collider>();
        zonaEntrega.isTrigger = true;
    }

    private void Reset()
    {
        zonaEntrega = GetComponent<Collider>();
        zonaEntrega.isTrigger = true;
    }

    public bool EstaCerca(Vector3 posicion, float distancia)
    {
        if (zonaEntrega == null)
            zonaEntrega = GetComponent<Collider>();

        if (zonaEntrega == null)
            return false;

        Vector3 puntoCercano = zonaEntrega.ClosestPoint(posicion);
        return (posicion - puntoCercano).sqrMagnitude <= distancia * distancia;
    }

    private void OnTriggerEnter(Collider other)
    {
        IntentarRecibir(other);
    }

    private void OnTriggerStay(Collider other)
    {
        IntentarRecibir(other);
    }

    private void IntentarRecibir(Collider other)
    {
        EntradaNaveJugador1 jugador =
            other.GetComponentInParent<EntradaNaveJugador1>();

        if (jugador != null)
            jugador.EntregarPaquete();
    }
}
