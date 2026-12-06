using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class EntradaNaveJugador1 : MonoBehaviour
{
    [Header("Componentes del jugador")]
    [SerializeField] private Movimiento_Player movimiento;
    [SerializeField] private GravityBody gravedad;
    [SerializeField] private ThirdPersonCamera controlCamara;
    [SerializeField] private Collider colliderJugador;

    [Header("Objeto visual")]
    [Tooltip("Asigna solamente el modelo hijo. No asignes el objeto raíz del jugador.")]
    [SerializeField] private GameObject modeloJugador;

    [Header("Carga")]
    [SerializeField] private Transform puntoCargaCaja;
    [SerializeField] private float distanciaRecogidaCaja = 2.5f;
    [SerializeField] private float distanciaEntregaCasa = 2f;

    private Rigidbody rb;

    private NaveEspacial naveCercana;
    private NaveEspacial naveActual;
    private PaqueteEntrega paqueteEnManos;
    private float tiempoProximaCargaEnNave;

    private Transform padreOriginal;
    private bool dentroDeNave;

    public bool DentroDeNave => dentroDeNave;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (movimiento == null)
        {
            movimiento = GetComponent<Movimiento_Player>();
        }

        if (gravedad == null)
        {
            gravedad = GetComponent<GravityBody>();
        }

        if (controlCamara == null)
        {
            controlCamara = GetComponent<ThirdPersonCamera>();
        }

        if (colliderJugador == null)
        {
            colliderJugador = GetComponent<Collider>();
        }

        padreOriginal = transform.parent;

        if (puntoCargaCaja == null)
        {
            GameObject puntoCarga = new GameObject("PuntoCargaCaja");
            puntoCarga.transform.SetParent(transform, false);
            puntoCarga.transform.localPosition = new Vector3(0f, 0.2f, 1.6f);
            puntoCargaCaja = puntoCarga.transform;
        }
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (!context.performed)
        {
            return;
        }

        Debug.Log(
            "Interact recibido. Dentro de nave: " + dentroDeNave
        );

        if (dentroDeNave)
        {
            if (naveActual != null)
            {
                naveActual.Salir();
            }
            else
            {
                Debug.LogError(
                    "El jugador está dentro, pero NaveActual es null."
                );
            }

            return;
        }

        if (paqueteEnManos != null)
        {
            if (HayCasaCercana())
            {
                EntregarPaquete();
            }
            else
            {
                paqueteEnManos.Soltar();
                paqueteEnManos = null;
                Debug.Log("Paquete soltado.");
            }

            return;
        }

        if (IntentarRecogerPaqueteDeNave() ||
            IntentarRecogerPaqueteCercano())
            return;

        if (naveCercana != null)
        {
            Debug.Log("Presiona Q para subir a la nave.");
            return;
        }

        Debug.Log("No hay una nave cercana para interactuar.");
    }

    private void Update()
    {
        if (Keyboard.current == null ||
            !Keyboard.current.qKey.wasPressedThisFrame)
        {
            return;
        }

        if (dentroDeNave)
        {
            if (naveActual != null)
                naveActual.Salir();

            return;
        }

        if (naveCercana != null)
            naveCercana.Entrar(this);
    }

    public bool EntregarPaquete()
    {
        if (paqueteEnManos == null)
            return false;

        PaqueteEntrega paquete = paqueteEnManos;
        paqueteEnManos = null;

        if (!paquete.Entregar())
        {
            Debug.LogError("No se pudo completar la entrega del paquete.", this);
            return false;
        }

        Debug.Log("Paquete entregado en Casa.");
        return true;
    }

    private bool IntentarRecogerPaqueteCercano()
    {
        PaqueteEntrega[] paquetes =
            FindObjectsByType<PaqueteEntrega>(FindObjectsInactive.Exclude);

        PaqueteEntrega paqueteCercano = null;
        float distanciaMasCercana = distanciaRecogidaCaja;

        foreach (PaqueteEntrega paquete in paquetes)
        {
            if (!paquete.PuedeRecogerse)
                continue;

            float distancia = Vector3.Distance(
                puntoCargaCaja.position,
                paquete.transform.position
            );

            if (distancia <= distanciaMasCercana)
            {
                paqueteCercano = paquete;
                distanciaMasCercana = distancia;
            }
        }

        if (paqueteCercano == null ||
            !paqueteCercano.IntentarRecoger(puntoCargaCaja))
        {
            return false;
        }

        paqueteEnManos = paqueteCercano;
        Debug.Log("Paquete recogido. Llévalo a Casa.");
        return true;
    }

    private bool IntentarRecogerPaqueteDeNave()
    {
        NaveEspacial[] naves =
            FindObjectsByType<NaveEspacial>(FindObjectsInactive.Exclude);

        NaveEspacial naveCercana = null;
        PaqueteEntrega paqueteCercano = null;
        float distanciaMasCercana = distanciaRecogidaCaja;

        foreach (NaveEspacial nave in naves)
        {
            PaqueteEntrega paquete = nave.PaqueteActual;
            if (paquete == null)
                continue;

            float distancia = Vector3.Distance(
                puntoCargaCaja.position,
                paquete.transform.position
            );

            if (distancia <= distanciaMasCercana)
            {
                naveCercana = nave;
                paqueteCercano = paquete;
                distanciaMasCercana = distancia;
            }
        }

        if (naveCercana == null ||
            !naveCercana.IntentarDescargarPaquete(puntoCargaCaja))
        {
            return false;
        }

        paqueteEnManos = paqueteCercano;
        tiempoProximaCargaEnNave = Time.time + 2f;
        Debug.Log("Paquete descargado de la nave y recogido.");
        return true;
    }

    private bool HayCasaCercana()
    {
        CasaEntrega[] casas =
            FindObjectsByType<CasaEntrega>(FindObjectsInactive.Exclude);

        foreach (CasaEntrega casa in casas)
        {
            if (casa.EstaCerca(transform.position, distanciaEntregaCasa))
                return true;
        }

        return false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        IntentarGuardarPaqueteEnNave(collision.collider);
    }

    private void OnCollisionStay(Collision collision)
    {
        IntentarGuardarPaqueteEnNave(collision.collider);
    }

    private void OnTriggerEnter(Collider other)
    {
        IntentarGuardarPaqueteEnNave(other);
    }

    private void OnTriggerStay(Collider other)
    {
        IntentarGuardarPaqueteEnNave(other);
    }

    private void IntentarGuardarPaqueteEnNave(Collider other)
    {
        if (paqueteEnManos == null || Time.time < tiempoProximaCargaEnNave)
            return;

        NaveEspacial nave = other.GetComponentInParent<NaveEspacial>();
        if (nave == null || !nave.RecibirPaqueteDelJugador(paqueteEnManos))
            return;

        paqueteEnManos = null;
    }

    public void EntrarEnNave(NaveEspacial nave,Transform puntoJugador)
    {
        if (dentroDeNave || nave == null || puntoJugador == null)
        {
            return;
        }

        dentroDeNave = true;
        naveActual = nave;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;

        if (movimiento != null)
        {
            movimiento.enabled = false;
        }

        if (gravedad != null)
        {
            gravedad.enabled = false;
        }

        if (controlCamara != null)
        {
            controlCamara.enabled = false;
        }

        if (colliderJugador != null)
        {
            colliderJugador.enabled = false;
        }

        transform.SetParent(puntoJugador);

        transform.SetPositionAndRotation(
            puntoJugador.position,
            puntoJugador.rotation
        );

        if (modeloJugador != null)
        {
            modeloJugador.SetActive(false);
        }
    }

    public void SalirDeNave(Transform puntoSalida)
    {
        if (!dentroDeNave || puntoSalida == null)
            return;

        transform.SetParent(padreOriginal);

        // Primero coloca al jugador en el nuevo planeta o zona.
        transform.SetPositionAndRotation(
            puntoSalida.position,
            puntoSalida.rotation
        );

        // Obliga a Unity a actualizar posiciones físicas antes
        // de reactivar el collider y la gravedad.
        Physics.SyncTransforms();

        if (modeloJugador != null)
            modeloJugador.SetActive(true);

        rb.isKinematic = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        if (colliderJugador != null)
            colliderJugador.enabled = true;

        if (movimiento != null)
            movimiento.enabled = true;

        if (controlCamara != null)
            controlCamara.enabled = true;

        // Reactiva la gravedad al final.
        if (gravedad != null)
        {
            gravedad.ClearGravityZones();
            gravedad.enabled = true;
        }

        dentroDeNave = false;
        naveActual = null;
    }

    public void EstablecerNaveCercana(NaveEspacial nave)
    {
        naveCercana = nave;
    }

    public void QuitarNaveCercana(NaveEspacial nave)
    {
        if (naveCercana == nave)
        {
            naveCercana = null;
        }
    }
}