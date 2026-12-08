using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class ZonaEntregaCasa : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private ControladorFlujoMision controladorMision;

    [Header("Configuración")]
    [SerializeField] private bool destruirPaqueteAlEntregar = true;

    private bool paqueteEntregado;

    private void Awake()
    {
        BoxCollider zona = GetComponent<BoxCollider>();
        zona.isTrigger = true;

        if (controladorMision == null)
        {
            controladorMision =
                FindAnyObjectByType<ControladorFlujoMision>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        IntentarEntregar(other);
    }

    private void OnTriggerStay(Collider other)
    {
        IntentarEntregar(other);
    }

    private void IntentarEntregar(Collider other)
    {
        if (paqueteEntregado)
        {
            return;
        }

        PaqueteEntrega paquete = BuscarPaquete(other);

        if (paquete == null)
        {
            return;
        }

        if (controladorMision == null)
        {
            Debug.LogError(
                "ZonaEntregaCasa no tiene conectado " +
                "el ControladorFlujoMision.",
                this
            );

            return;
        }

        Debug.Log(
            "ZonaEntregaCasa detectó el paquete: " +
            paquete.gameObject.name,
            paquete
        );

        paqueteEntregado = true;

        controladorMision.NotificarPaqueteEntregado();

        if (destruirPaqueteAlEntregar)
        {
            Destroy(paquete.gameObject);
        }
        else
        {
            paquete.gameObject.SetActive(false);
        }
    }

    private PaqueteEntrega BuscarPaquete(Collider other)
    {
        // Caso 1: entró directamente el collider del paquete.
        PaqueteEntrega paquete =
            other.GetComponentInParent<PaqueteEntrega>();

        if (paquete != null)
        {
            return paquete;
        }

        // Caso 2: entró el collider del jugador y el paquete
        // está colocado como hijo del jugador.
        Transform raiz = other.transform.root;

        paquete = raiz.GetComponentInChildren<PaqueteEntrega>(true);

        if (paquete != null)
        {
            return paquete;
        }

        // Caso 3: busca desde cada padre del collider.
        Transform objetoActual = other.transform;

        while (objetoActual != null)
        {
            paquete =
                objetoActual.GetComponentInChildren<PaqueteEntrega>(true);

            if (paquete != null)
            {
                return paquete;
            }

            objetoActual = objetoActual.parent;
        }

        return null;
    }

    public void ReiniciarZonaEntrega()
    {
        paqueteEntregado = false;
    }

    private void OnDrawGizmos()
    {
        BoxCollider zona = GetComponent<BoxCollider>();

        if (zona == null)
        {
            return;
        }

        Gizmos.color = new Color(0f, 1f, 0f, 0.35f);
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawCube(zona.center, zona.size);
    }
}