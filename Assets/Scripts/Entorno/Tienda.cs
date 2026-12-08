using UnityEngine;

public class Tienda : MonoBehaviour
{
    [Header("Diálogo")]
    [SerializeField] private DatosDialogo dialogoTienda;
    [SerializeField] private ControladorDialogo controladorDialogo;

    [Header("Caja disponible")]
    [SerializeField] private PaqueteEntrega prefabPaquete;
    [SerializeField] private Transform puntoAparicionCaja;
    [SerializeField] private float distanciaDesdeTienda = 1.5f;

    [Header("Comportamiento")]
    [Tooltip("Si está activo, la caja aparece después de terminar el diálogo.")]
    [SerializeField] private bool entregarCajaAlTerminarDialogo = true;

    [Tooltip("Evita crear varias cajas al hablar repetidamente.")]
    [SerializeField] private bool entregarCajaSoloUnaVez = true;

    private EntradaTiendaJugador jugadorInteractuando;
    private PaqueteEntrega paqueteGenerado;

    private bool cajaEntregada;
    private bool conversacionActiva;

    public bool ConversacionActiva => conversacionActiva;

    public void Interactuar(EntradaTiendaJugador jugador)
    {
        if (jugador == null || conversacionActiva)
        {
            return;
        }

        if (controladorDialogo == null)
        {
            Debug.LogError(
                "Tienda: falta asignar ControladorDialogo.",
                this
            );

            return;
        }

        if (dialogoTienda == null)
        {
            Debug.LogError(
                "Tienda: falta asignar DialogoTienda.",
                this
            );

            return;
        }

        jugadorInteractuando = jugador;
        conversacionActiva = true;

        jugador.BloquearPorDialogo(true);

        controladorDialogo.IniciarDialogo(
            dialogoTienda,
            FinalizarInteraccion
        );
    }

    private void FinalizarInteraccion()
    {
        conversacionActiva = false;

        if (entregarCajaAlTerminarDialogo)
        {
            GenerarPaquete();
        }

        if (jugadorInteractuando != null)
        {
            jugadorInteractuando.BloquearPorDialogo(false);
        }

        jugadorInteractuando = null;

        if (ControladorFlujoMision.Instancia != null)
        {
            ControladorFlujoMision.Instancia.NotificarDialogoTiendaFinalizado();
        }
    }

    public void GenerarPaquete()
    {
        if (prefabPaquete == null)
        {
            Debug.LogWarning(
                "Tienda: no se asignó el prefab de PaqueteEntrega.",
                this
            );

            return;
        }

        if (entregarCajaSoloUnaVez && cajaEntregada)
        {
            return;
        }

        if (paqueteGenerado != null)
        {
            return;
        }

        Vector3 posicion = puntoAparicionCaja != null
            ? puntoAparicionCaja.position
            : ObtenerPosicionAparicion();

        Quaternion rotacion = puntoAparicionCaja != null
            ? puntoAparicionCaja.rotation
            : transform.rotation;

        paqueteGenerado = Instantiate(
            prefabPaquete,
            posicion,
            rotacion
        );

        cajaEntregada = true;

        Debug.Log(
            "La tienda entregó el paquete.",
            this
        );
    }

    private Vector3 ObtenerPosicionAparicion()
    {
        Collider tiendaCollider = GetComponent<Collider>();

        float distancia = distanciaDesdeTienda;

        if (tiendaCollider != null)
        {
            distancia +=
                tiendaCollider.bounds.extents.magnitude;
        }

        return transform.position
            + transform.forward * distancia
            + transform.up * 0.75f;
    }
}