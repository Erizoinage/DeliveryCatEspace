using UnityEngine;

[RequireComponent(typeof(Collider))]
public class AroRuta : MonoBehaviour
{
    [Header("Visual")]
    [SerializeField] private GameObject objetoVisual;

    [SerializeField] private Renderer[] renderizadores;

    [Header("Colores")]
    [SerializeField] private Color colorNormal = Color.cyan;
    [SerializeField] private Color colorSiguiente = Color.yellow;

    [Header("Desaparición")]
    [SerializeField] private bool desactivarAlAtravesar = true;

    private RutaAros ruta;
    private Collider triggerAro;

    private int indice;
    private int puntos;
    private bool fueAtravesado;

    public int Indice => indice;
    public int Puntos => puntos;
    public bool FueAtravesado => fueAtravesado;

    private void Awake()
    {
        triggerAro = GetComponent<Collider>();

        if (!triggerAro.isTrigger)
        {
            Debug.LogWarning("El collider de AroRuta debe tener Is Trigger activado.",this);
        }

        if (renderizadores == null || renderizadores.Length == 0)
        {
            renderizadores =
                GetComponentsInChildren<Renderer>(true);
        }
    }

    public void Configurar(RutaAros nuevaRuta,int nuevoIndice,int nuevosPuntos)
    {
        ruta = nuevaRuta;
        indice = nuevoIndice;
        puntos = nuevosPuntos;
        fueAtravesado = false;

        if (triggerAro == null)
        {
            triggerAro = GetComponent<Collider>();
        }

        if (triggerAro != null)
        {
            triggerAro.enabled = true;
        }

        if (objetoVisual != null)
        {
            objetoVisual.SetActive(true);
        }

        EstablecerComoSiguiente(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (fueAtravesado || ruta == null)
        {
            return;
        }

        NaveEspacial nave = other.GetComponentInParent<NaveEspacial>();

        if (nave == null)
        {
            return;
        }

        ruta.IntentarAtravesarAro(this, nave);
    }

    public void MarcarComoAtravesado()
    {
        if (fueAtravesado)
        {
            return;
        }

        fueAtravesado = true;

        if (triggerAro != null)
        {
            triggerAro.enabled = false;
        }

        Debug.Log($"Aro {indice + 1} superado. +{puntos} puntos.",this);

        if (desactivarAlAtravesar)
        {
            gameObject.SetActive(false);
        }
        else if (objetoVisual != null)
        {
            objetoVisual.SetActive(false);
        }
    }

    public void EstablecerComoSiguiente(bool esSiguiente)
    {
        Color colorObjetivo =
            esSiguiente ? colorSiguiente : colorNormal;

        if (renderizadores == null)
        {
            return;
        }

        foreach (Renderer renderizador in renderizadores)
        {
            if (renderizador == null)
            {
                continue;
            }
            Material material = renderizador.material;

            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor(
                    "_BaseColor",
                    colorObjetivo
                );
            }
            else if (material.HasProperty("_Color"))
            {
                material.SetColor(
                    "_Color",
                    colorObjetivo
                );
            }

            if (material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");

                material.SetColor(
                    "_EmissionColor",
                    colorObjetivo * 2f
                );
            }
        }
    }

    private void OnValidate()
    {
        Collider aroCollider = GetComponent<Collider>();
    }
}