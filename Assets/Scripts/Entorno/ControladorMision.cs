using TMPro;
using UnityEngine;

public class ControladorFlujoMision : MonoBehaviour
{
    public enum EtapaMision
    {
        Inicio,
        IrATienda,
        RecogerCaja,
        LlevarCajaANave,
        EntrarEnNave,
        ViajarAlDestino,
        AterrizarEnDestino,
        SalirDeNave,
        BajarPaquete,
        EntregarPaquete,
        DialogoCliente,
        MisionCompletada
    }

    public static ControladorFlujoMision Instancia { get; private set; }

    [Header("Estado actual")]
    [SerializeField] private EtapaMision etapaActual;

    [Header("Objetos de la misión")]
    [SerializeField] private GameObject rutaDeAros;
    [SerializeField] private GameObject zonaInteraccionTienda;
    [SerializeField] private GameObject zonaEntregaCasa;
    [SerializeField] private GameObject zonaDialogoCliente;

    [Header("Interfaz")]
    [SerializeField] private TextMeshProUGUI textoObjetivo;
    [SerializeField] private GameObject panelMisionCumplida;

    [Header("Depuración")]
    [SerializeField] private bool mostrarCambiosEnConsola = true;

    public EtapaMision EtapaActual => etapaActual;

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Debug.LogWarning(
                "Ya existe otro ControladorFlujoMision en la escena.",
                this
            );

            Destroy(gameObject);
            return;
        }

        Instancia = this;
    }

    private void Start()
    {
        IniciarMision();
    }

    public void IniciarMision()
    {
        if (panelMisionCumplida != null)
        {
            panelMisionCumplida.SetActive(false);
        }

        CambiarEtapa(EtapaMision.IrATienda);
    }

    public void CambiarEtapa(EtapaMision nuevaEtapa)
    {
        etapaActual = nuevaEtapa;

        ActualizarObjetosDeMision();
        ActualizarTextoObjetivo();

        if (mostrarCambiosEnConsola)
        {
            Debug.Log(
                "Nueva etapa de misión: " + etapaActual,
                this
            );
        }
    }

    private void ActualizarObjetosDeMision()
    {
        EstablecerActivo(
            zonaInteraccionTienda,
            etapaActual == EtapaMision.IrATienda
        );

        bool mostrarRuta =
            etapaActual == EtapaMision.ViajarAlDestino ||
            etapaActual == EtapaMision.AterrizarEnDestino;

        EstablecerActivo(
            rutaDeAros,
            mostrarRuta
        );

        EstablecerActivo(
            zonaEntregaCasa,
            etapaActual == EtapaMision.EntregarPaquete
        );

        EstablecerActivo(
            zonaDialogoCliente,
            etapaActual == EtapaMision.DialogoCliente
        );

        EstablecerActivo(
            panelMisionCumplida,
            etapaActual == EtapaMision.MisionCompletada
        );
    }

    private void ActualizarTextoObjetivo()
    {
        if (textoObjetivo == null)
        {
            return;
        }

        switch (etapaActual)
        {
            case EtapaMision.Inicio:
                textoObjetivo.text = string.Empty;
                break;

            case EtapaMision.IrATienda:
                textoObjetivo.text =
                    "Objetivo: ve a la tienda.";
                break;

            case EtapaMision.RecogerCaja:
                textoObjetivo.text =
                    "Objetivo: recoge la caja.";
                break;

            case EtapaMision.LlevarCajaANave:
                textoObjetivo.text =
                    "Objetivo: lleva la caja hasta la nave.";
                break;

            case EtapaMision.EntrarEnNave:
                textoObjetivo.text =
                    "Objetivo: guarda la caja y entra en la nave.";
                break;

            case EtapaMision.ViajarAlDestino:
                textoObjetivo.text =
                    "Objetivo: sigue los aros hasta el destino.";
                break;

            case EtapaMision.AterrizarEnDestino:
                textoObjetivo.text =
                    "Objetivo: aterriza en el lugar indicado.";
                break;

            case EtapaMision.SalirDeNave:
                textoObjetivo.text =
                    "Objetivo: sal de la nave.";
                break;

            case EtapaMision.BajarPaquete:
                textoObjetivo.text =
                    "Objetivo: baja el paquete de la nave.";
                break;

            case EtapaMision.EntregarPaquete:
                textoObjetivo.text =
                    "Objetivo: lleva el paquete hasta la casa.";
                break;

            case EtapaMision.DialogoCliente:
                textoObjetivo.text =
                    "Objetivo: habla con el cliente.";
                break;

            case EtapaMision.MisionCompletada:
                textoObjetivo.text =
                    "Misión cumplida";
                break;
        }
    }

    private void EstablecerActivo(
        GameObject objeto,
        bool activo
    )
    {
        if (objeto != null && objeto.activeSelf != activo)
        {
            objeto.SetActive(activo);
        }
    }

    public void NotificarDialogoTiendaFinalizado()
    {
        if (etapaActual != EtapaMision.IrATienda)
        {
            return;
        }

        CambiarEtapa(EtapaMision.RecogerCaja);
    }

    public void NotificarCajaRecogida()
    {
        if (etapaActual != EtapaMision.RecogerCaja)
        {
            return;
        }

        CambiarEtapa(EtapaMision.LlevarCajaANave);
    }

    public void NotificarCajaGuardadaEnNave()
    {
        if (etapaActual != EtapaMision.LlevarCajaANave)
        {
            return;
        }

        CambiarEtapa(EtapaMision.EntrarEnNave);
    }

    public void NotificarJugadorEntroEnNave()
    {
        if (etapaActual != EtapaMision.EntrarEnNave)
        {
            return;
        }

        CambiarEtapa(EtapaMision.ViajarAlDestino);
    }

    public void NotificarTodosLosArosCompletados()
    {
        if (etapaActual != EtapaMision.ViajarAlDestino)
        {
            return;
        }

        CambiarEtapa(EtapaMision.AterrizarEnDestino);
    }

    public void NotificarNaveAterrizadaEnDestino()
    {
        if (etapaActual != EtapaMision.AterrizarEnDestino &&
            etapaActual != EtapaMision.ViajarAlDestino)
        {
            return;
        }

        CambiarEtapa(EtapaMision.SalirDeNave);
    }

    public void NotificarJugadorSalioDeNave()
    {
        if (etapaActual != EtapaMision.SalirDeNave)
        {
            return;
        }

        CambiarEtapa(EtapaMision.BajarPaquete);
    }

    public void NotificarPaqueteBajado()
    {
        if (etapaActual != EtapaMision.BajarPaquete)
        {
            return;
        }

        CambiarEtapa(EtapaMision.EntregarPaquete);
    }

    public void NotificarPaqueteEntregado()
    {
        if (etapaActual != EtapaMision.EntregarPaquete)
        {
            return;
        }

        CambiarEtapa(EtapaMision.DialogoCliente);
    }

    public void NotificarDialogoClienteFinalizado()
    {
        if (etapaActual != EtapaMision.DialogoCliente)
        {
            return;
        }

        CambiarEtapa(EtapaMision.MisionCompletada);
    }

    [ContextMenu("Prueba - Reiniciar misión")]
    private void PruebaReiniciarMision()
    {
        IniciarMision();
    }

    [ContextMenu("Prueba - Siguiente etapa")]
    private void PruebaSiguienteEtapa()
    {
        int siguiente = (int)etapaActual + 1;
        int ultimaEtapa =
            (int)EtapaMision.MisionCompletada;

        siguiente = Mathf.Clamp(
            siguiente,
            0,
            ultimaEtapa
        );

        CambiarEtapa(
            (EtapaMision)siguiente
        );
    }
}