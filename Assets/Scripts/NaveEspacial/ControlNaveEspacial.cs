using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody))]
public class ControlNaveEspacial : MonoBehaviour
{
    private enum EstadoNave
    {
        Estacionada,
        Despegando,
        Volando,
        Aterrizando
    }

    [Header("Movimiento")]
    [SerializeField] private float velocidadVuelo = 12f;
    [SerializeField] private float velocidadVertical = 6f;
    [SerializeField] private float velocidadRotacion = 5f;

    [Header("Control con mouse")]
    [SerializeField] private float sensibilidadMouse = 0.12f;

    [Header("Despegue")]
    [SerializeField] private float alturaDespegue = 4f;
    [SerializeField] private float velocidadDespegue = 4f;

    [Header("Detecci�n de superficie")]
    [SerializeField] private LayerMask capasSuperficie;
    [SerializeField] private Transform puntoDetectorSuelo;
    [SerializeField] private float distanciaDeteccionSuelo = 20f;
    [SerializeField] private float radioDeteccion = 0.5f;

    [Header("Aterrizaje")]
    [SerializeField] private float alturaSobreSuelo = 0.5f;
    [SerializeField] private float velocidadAterrizaje = 3f;

    [Header("Inclinacion lateral")]

    [SerializeField] private float velocidadPitch = 1f;
    [SerializeField] private float velocidadYaw = 1f;
    [SerializeField] private float velocidadRoll = 80f;
    [SerializeField] private float suavizadoRotacion = 12f;
    private Quaternion rotacionObjetivo;

    [Header("Zona de aterrizaje")]
    [SerializeField] private ZonaAterrizaje zonaAterrizajeAsignada;
    [SerializeField] private float radioBusquedaZonas = 40f;

    [Header("Entrega")]
    [SerializeField] private NaveEspacial naveEspacial;

    private Rigidbody rb;
    private EstadoNave estado = EstadoNave.Estacionada;

    private Vector3 posicionInicioDespegue;
    private bool tienePiloto;

    private RaycastHit ultimoSuelo;
    private bool superficieDetectada;
    private ZonaAterrizaje zonaAterrizaje;
    private Vector3 posicionObjetivoAterrizaje;
    private Vector3 normalAterrizaje;
    private readonly List<Vector3> normalesColision = new();
    private readonly ContactPoint[] contactosColision = new ContactPoint[8];

    public bool TienePiloto => tienePiloto;
    public bool EstaEstacionada => estado == EstadoNave.Estacionada;
    public bool PuedeSalir => estado == EstadoNave.Estacionada;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.useGravity = false;
        rb.isKinematic = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        rotacionObjetivo = transform.rotation;

        if (naveEspacial == null)
        {
            naveEspacial = GetComponent<NaveEspacial>();
        }
    }

    private void FixedUpdate()
    {
        DetectarSuperficie();

        if (!tienePiloto)
            return;

        switch (estado)
        {
            case EstadoNave.Despegando:
                Despegar();
                break;

            case EstadoNave.Volando:
                Volar();
                break;

            case EstadoNave.Aterrizando:
                Aterrizar();
                break;
        }
    }

    public void ActivarNave()
    {
        if (tienePiloto)
            return;

        tienePiloto = true;
        estado = EstadoNave.Despegando;
        normalesColision.Clear();

        posicionInicioDespegue = rb.position;

        rb.isKinematic = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rotacionObjetivo = rb.rotation;
    }

    public void DesactivarNave()
    {
        tienePiloto = false;
        estado = EstadoNave.Estacionada;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;
    }

    private void Despegar()
    {
        Vector3 arriba = transform.up;

        rb.linearVelocity = arriba * velocidadDespegue;

        float alturaActual = Vector3.Distance(
            posicionInicioDespegue,
            rb.position
        );

        if (alturaActual >= alturaDespegue)
        {
            rb.linearVelocity = Vector3.zero;
            estado = EstadoNave.Volando;
        }
    }

    private void Volar()
    {
        LeerRotacionMouse();

        float movimientoAdelante = 0f;
        float movimientoVertical = 0f;
        float rollInput = 0f;

        Keyboard teclado = Keyboard.current;

        if (teclado != null)
        {
            if (teclado.wKey.isPressed)
                movimientoAdelante += 1f;

            if (teclado.sKey.isPressed)
                movimientoAdelante -= 1f;

            // A y D hacen roll libre.
            if (teclado.aKey.isPressed)
                rollInput += 1f;

            if (teclado.dKey.isPressed)
                rollInput -= 1f;

            if (teclado.spaceKey.isPressed)
                movimientoVertical -= 1f;

            if (teclado.leftCtrlKey.isPressed)
                movimientoVertical += 1f;

            if (teclado.shiftKey.wasPressedThisFrame)
                IntentarAterrizar();

            if (teclado.fKey.wasPressedThisFrame)
            {
                if (naveEspacial != null)
                    naveEspacial.IntentarRecogerOEntregar();
            }
        }

        float rollDelta =
            rollInput *
            velocidadRoll *
            Time.fixedDeltaTime;

        Quaternion giroRoll = Quaternion.AngleAxis(
            rollDelta,
            Vector3.forward
        );

        rotacionObjetivo =
            rotacionObjetivo * giroRoll;

        rotacionObjetivo.Normalize();

        Quaternion rotacionSuave = Quaternion.Slerp(
            rb.rotation,
            rotacionObjetivo,
            suavizadoRotacion * Time.fixedDeltaTime
        );

        rb.MoveRotation(rotacionSuave);

        Vector3 velocidadAdelante =
            transform.forward *
            movimientoAdelante *
            velocidadVuelo;

        // Sube respecto a la orientación actual de la nave.
        Vector3 velocidadAscenso =
            transform.up *
            movimientoVertical *
            velocidadVertical;

        Vector3 velocidadDeseada =
            velocidadAdelante +
            velocidadAscenso;

        foreach (Vector3 normal in normalesColision)
        {
            if (Vector3.Dot(velocidadDeseada, normal) < 0f)
                velocidadDeseada = Vector3.ProjectOnPlane(velocidadDeseada, normal);
        }

        rb.linearVelocity = velocidadDeseada;
        normalesColision.Clear();
    }
    private void LeerRotacionMouse()
    {
        Mouse mouse = Mouse.current;

        if (mouse == null)
            return;

        Vector2 deltaMouse = mouse.delta.ReadValue();

        float pitchDelta =
            -deltaMouse.y *
            sensibilidadMouse *
            velocidadPitch;

        float yawDelta =
            deltaMouse.x *
            sensibilidadMouse *
            velocidadYaw;

        Quaternion giroMouse = Quaternion.Euler(
            pitchDelta,
            yawDelta,
            0f
        );
        rotacionObjetivo =
            rotacionObjetivo * giroMouse;

        rotacionObjetivo.Normalize();
    }

    public void IntentarAterrizar()
    {
        zonaAterrizaje = BuscarZonaAterrizaje();
        if (zonaAterrizaje == null ||
            !zonaAterrizaje.TryGetSuperficieAterrizaje(
                rb.position,
                capasSuperficie,
                out Vector3 puntoSuperficie,
                out normalAterrizaje))
        {
            zonaAterrizaje = null;
            Debug.LogWarning("No se puede aterrizar: acerca la nave a una zona válida con suelo debajo.");
            return;
        }

        posicionObjetivoAterrizaje =
            puntoSuperficie + normalAterrizaje * alturaSobreSuelo;
        estado = EstadoNave.Aterrizando;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;
        normalesColision.Clear();
    }

    private void Aterrizar()
    {
        if (zonaAterrizaje == null)
        {
            rb.isKinematic = false;
            estado = EstadoNave.Volando;
            return;
        }

        Vector3 nuevaPosicion = Vector3.MoveTowards(
            rb.position,
            posicionObjetivoAterrizaje,
            velocidadAterrizaje * Time.fixedDeltaTime
        );

        rb.MovePosition(nuevaPosicion);

        Vector3 frenteProyectado =
            Vector3.ProjectOnPlane(transform.forward, normalAterrizaje).normalized;

        if (frenteProyectado.sqrMagnitude > 0.001f)
        {
            Quaternion rotacionObjetivo =
                Quaternion.LookRotation(frenteProyectado, normalAterrizaje);

            rb.MoveRotation(
                Quaternion.Slerp(
                    rb.rotation,
                    rotacionObjetivo,
                    velocidadRotacion * Time.fixedDeltaTime
                )
            );
        }

        float distanciaRestante =
            Vector3.Distance(rb.position, posicionObjetivoAterrizaje);

        if (distanciaRestante <= 0.08f)
        {
            rb.position = posicionObjetivoAterrizaje;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;

            estado = EstadoNave.Estacionada;
            zonaAterrizaje = null;

            Debug.Log("La nave ha aterrizado.");
        }

        if (ControladorFlujoMision.Instancia != null)
        {
            ControladorFlujoMision.Instancia.NotificarNaveAterrizadaEnDestino();
        }
    }

    private ZonaAterrizaje BuscarZonaAterrizaje()
    {
        if (zonaAterrizajeAsignada != null &&
            zonaAterrizajeAsignada.EstaDentro(rb.position) &&
            zonaAterrizajeAsignada.gameObject.activeInHierarchy)
        {
            return zonaAterrizajeAsignada;
        }

        ZonaAterrizaje mejorZona = null;
        float distanciaMejor = radioBusquedaZonas;

        ZonaAterrizaje[] zonas =
            FindObjectsByType<ZonaAterrizaje>(
                FindObjectsInactive.Exclude
            );

        foreach (ZonaAterrizaje zona in zonas)
        {
            if (!zona.gameObject.activeInHierarchy)
                continue;

            if (!zona.EstaDentro(rb.position))
                continue;

            float distancia = Vector3.Distance(
                rb.position,
                zona.transform.position
            );

            if (distancia <= distanciaMejor)
            {
                mejorZona = zona;
                distanciaMejor = distancia;
            }
        }

        return mejorZona;
    }

    private void OnCollisionEnter(Collision collision)
    {
        RegistrarNormalesColision(collision);
    }

    private void OnCollisionStay(Collision collision)
    {
        RegistrarNormalesColision(collision);
    }

    private void RegistrarNormalesColision(Collision collision)
    {
        int cantidadContactos = collision.GetContacts(contactosColision);

        for (int i = 0; i < cantidadContactos; i++)
        {
            ContactPoint contacto = contactosColision[i];
            Vector3 normal = contacto.normal;

            if (Vector3.Dot(rb.position - contacto.point, normal) < 0f)
                normal = -normal;

            bool normalDuplicada = false;
            foreach (Vector3 normalRegistrada in normalesColision)
            {
                if (Vector3.Dot(normalRegistrada, normal) > 0.98f)
                {
                    normalDuplicada = true;
                    break;
                }
            }

            if (!normalDuplicada)
                normalesColision.Add(normal);
        }
    }

    private void DetectarSuperficie()
    {
        Vector3 origen = puntoDetectorSuelo != null
            ? puntoDetectorSuelo.position
            : transform.position;

        Vector3 direccionAbajo = -transform.up;

        superficieDetectada = Physics.SphereCast(origen, radioDeteccion, direccionAbajo, out ultimoSuelo, distanciaDeteccionSuelo, capasSuperficie, QueryTriggerInteraction.Ignore);
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 origen = puntoDetectorSuelo != null
            ? puntoDetectorSuelo.position
            : transform.position;

        Vector3 direccionAbajo = -transform.up;
        Vector3 final = origen + direccionAbajo * distanciaDeteccionSuelo;

        Gizmos.color = superficieDetectada
            ? Color.green
            : Color.red;
        Gizmos.DrawLine(origen, final);
        Gizmos.DrawWireSphere(origen, radioDeteccion);
        if (superficieDetectada)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(ultimoSuelo.point, radioDeteccion);

            Gizmos.DrawLine(ultimoSuelo.point, ultimoSuelo.point + ultimoSuelo.normal * 2f);
        }
        else
        {
            Gizmos.DrawWireSphere(final, radioDeteccion);
        }
    }
}