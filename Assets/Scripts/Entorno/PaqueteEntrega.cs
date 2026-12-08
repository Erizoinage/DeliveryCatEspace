using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class PaqueteEntrega : MonoBehaviour
{
    [Header("Entrega de nave (opcional)")]
    [SerializeField] private Transform puntoEntrega;

    private Rigidbody rb;
    private Collider[] colliders;
    private bool[] collidersEnabled;
    private Transform padreOriginal;
    private bool gravityBeforePickup;
    private bool kinematicBeforePickup;
    private bool collisionsBeforePickup;
    private bool recogido;
    private NaveEspacial naveQueLleva;

    public bool Recogido => recogido;
    public bool PuedeRecogerse => isActiveAndEnabled && !recogido;
    public Transform PuntoEntrega => puntoEntrega;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        colliders = GetComponentsInChildren<Collider>(true);
        padreOriginal = transform.parent;
    }

    public bool IntentarRecoger(Transform puntoCarga)
    {
        if (!RecogerEn(puntoCarga))
            return false;

        naveQueLleva = null;
        Debug.Log("Paquete recogido. Llévalo a Casa.", this);
        return true;
    }

    public bool IntentarRecoger(NaveEspacial nave, Transform puntoCarga)
    {
        if (nave == null || !RecogerEn(puntoCarga))
            return false;

        naveQueLleva = nave;
        GestorEntregasNave gestor = FindAnyObjectByType<GestorEntregasNave>();
        if (gestor != null)
            gestor.PaqueteRecogido(this);

        Debug.Log("Paquete recogido por la nave.", this);
        return true;
    }

    public bool TransferirANave(NaveEspacial nave, Transform puntoCarga)
    {
        if (!recogido || naveQueLleva != null || nave == null || puntoCarga == null)
            return false;

        naveQueLleva = nave;
        transform.SetParent(puntoCarga, true);
        transform.SetPositionAndRotation(puntoCarga.position, puntoCarga.rotation);
        Physics.SyncTransforms();
        
        if (ControladorFlujoMision.Instancia !=null)
        { 
            ControladorFlujoMision.Instancia.NotificarCajaGuardadaEnNave();
        }

        return true;


    }

    public bool IntentarRecogerDesdeNave(
    Transform puntoCarga
)
    {
        if (!recogido ||
            naveQueLleva == null ||
            puntoCarga == null)
        {
            return false;
        }

        NaveEspacial naveAnterior = naveQueLleva;
        naveQueLleva = null;

        transform.SetParent(puntoCarga, true);

        transform.SetPositionAndRotation(
            puntoCarga.position,
            puntoCarga.rotation
        );

        Physics.SyncTransforms();

        if (naveAnterior != null)
        {
            naveAnterior.LiberarPaquete();
        }

        if (ControladorFlujoMision.Instancia != null)
        {
            ControladorFlujoMision.Instancia
                .NotificarPaqueteBajado();
        }

        Debug.Log(
            "El jugador bajó el paquete de la nave.",
            this
        );

        return true;
    }

    private bool RecogerEn(Transform puntoCarga)
    {
        if (!PuedeRecogerse || puntoCarga == null)
            return false;

        recogido = true;
        gravityBeforePickup = rb.useGravity;
        kinematicBeforePickup = rb.isKinematic;
        collisionsBeforePickup = rb.detectCollisions;
        collidersEnabled = new bool[colliders.Length];
        for (int i = 0; i < colliders.Length; i++)
        {
            collidersEnabled[i] = colliders[i].enabled;
            colliders[i].enabled = false;
        }

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;
        rb.useGravity = false;
        rb.detectCollisions = false;

        transform.SetParent(puntoCarga, true);
        transform.SetPositionAndRotation(puntoCarga.position, puntoCarga.rotation);
        Physics.SyncTransforms();
        
        if(ControladorFlujoMision.Instancia != null)
        {
            ControladorFlujoMision.Instancia.NotificarCajaRecogida();
        }

        return true;

    }

    public void Soltar()
    {
        if (!recogido)
            return;

        DesvincularYRestaurarFisica(null);
        if (naveQueLleva != null)
            naveQueLleva.LiberarPaquete();

        naveQueLleva = null;
        recogido = false;
    }

    public bool IntentarEntregar()
    {
        if (!recogido || naveQueLleva == null)
            return false;

        GestorEntregasNave gestor = FindAnyObjectByType<GestorEntregasNave>();
        if (gestor != null && !gestor.EsEntregaCorrecta(this))
        {
            Debug.Log("Este no es el punto de entrega correcto.", this);
            return false;
        }

        NaveEspacial nave = naveQueLleva;
        DesvincularYRestaurarFisica(padreOriginal);
        if (puntoEntrega != null)
            transform.SetPositionAndRotation(puntoEntrega.position, puntoEntrega.rotation);

        naveQueLleva = null;
        recogido = false;
        nave.LiberarPaquete();

        if (gestor != null)
            gestor.PaqueteEntregado(this);

        gameObject.SetActive(false);
        return true;
    }

    public bool Entregar()
    {
        if (!recogido || naveQueLleva != null)
            return false;

        recogido = false;
        Destroy(gameObject);
        return true;
    }

    private void DesvincularYRestaurarFisica(Transform nuevoPadre)
    {
        transform.SetParent(nuevoPadre, true);

        for (int i = 0; i < colliders.Length; i++)
            colliders[i].enabled = collidersEnabled[i];

        rb.detectCollisions = collisionsBeforePickup;
        rb.useGravity = gravityBeforePickup;
        rb.isKinematic = kinematicBeforePickup;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        Physics.SyncTransforms();
    }

    private void OnTriggerEnter(Collider other)
    {
        RegistrarNaveCercana(other);
    }

    private void OnTriggerExit(Collider other)
    {
        NaveEspacial nave = other.GetComponentInParent<NaveEspacial>();
        if (nave != null)
            nave.QuitarPaqueteCercano(this);
    }

    private void RegistrarNaveCercana(Collider other)
    {
        NaveEspacial nave = other.GetComponentInParent<NaveEspacial>();
        if (nave != null && !recogido)
            nave.EstablecerPaqueteCercano(this);
    }


}
