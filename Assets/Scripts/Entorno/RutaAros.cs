using System.Collections.Generic;
using UnityEngine;

public class RutaAros : MonoBehaviour
{
    [Header("Puntos de la ruta")]
    [Tooltip("Arrastra aquí el objeto raíz de la nave.")]
    [SerializeField] private Transform puntoA_Nave;

    [Tooltip("Objeto fijo que representa el destino final.")]
    [SerializeField] private Transform puntoB_Destino;

    [Header("Generación de aros")]
    [SerializeField] private AroRuta prefabAro;

    [Min(2)]
    [SerializeField] private int cantidadAros = 10;

    [Tooltip("Distancia mínima desde la nave hasta el primer aro.")]
    [SerializeField] private float separacionInicial = 5f;

    [Tooltip("Distancia que se deja libre antes del destino.")]
    [SerializeField] private float separacionFinal = 2f;

    [Header("Orientación de los aros")]
    [Tooltip("Permite corregir la orientación visual del modelo del aro.")]
    [SerializeField] private Vector3 rotacionExtraAros;

    [Header("Puntuación")]
    [SerializeField] private PuntajeNave puntajeNave;
    [SerializeField] private int puntosPorAro = 10;
    [SerializeField] private int bonusCompletarRuta = 100;

    [Header("Comportamiento")]
    [SerializeField] private bool generarAlComenzar = true;
    [SerializeField] private bool exigirOrden = true;

    [Header("Gizmos")]
    [SerializeField] private bool mostrarGizmos = true;
    [SerializeField] private Color colorLinea = Color.cyan;
    [SerializeField] private Color colorAros = Color.yellow;
    [SerializeField] private float radioGizmoAro = 1.5f;

    private readonly List<AroRuta> arosGenerados =
        new List<AroRuta>();

    private int siguienteAro;
    private bool rutaCompletada;

    public bool RutaCompletada => rutaCompletada;
    public int SiguienteAro => siguienteAro;

    private void Start()
    {
        if (generarAlComenzar)
        {
            GenerarRuta();
        }
    }

    [ContextMenu("Generar ruta")]
    public void GenerarRuta()
    {
        LimpiarRuta();

        if (!ValidarReferencias())
        {
            return;
        }

        Vector3 inicio = puntoA_Nave.position;
        Vector3 destino = puntoB_Destino.position;

        Vector3 direccion = destino - inicio;
        float distanciaTotal = direccion.magnitude;

        if (distanciaTotal <= 0.01f)
        {
            Debug.LogWarning(
                "RutaAros: la nave y el destino están en la misma posición.",
                this
            );

            return;
        }

        direccion.Normalize();

        float distanciaDisponible = distanciaTotal - separacionInicial - separacionFinal;

        if (distanciaDisponible <= 0f)
        {
            Debug.LogWarning(
                "RutaAros: no hay suficiente distancia entre la nave " +
                "y el destino para generar los aros.",
                this);

            return;
        }

        siguienteAro = 0;
        rutaCompletada = false;

        for (int i = 0; i < cantidadAros; i++)
        {
            float progreso =
                (i + 1f) / (cantidadAros + 1f);

            float distanciaSobreRuta =
                separacionInicial +
                distanciaDisponible * progreso;

            Vector3 posicionAro =
                inicio + direccion * distanciaSobreRuta;

            Quaternion rotacionAro =
                Quaternion.LookRotation(
                    direccion,
                    ObtenerArribaRuta()
                );

            rotacionAro *= Quaternion.Euler(rotacionExtraAros);

            AroRuta nuevoAro = Instantiate(
                prefabAro,
                posicionAro,
                rotacionAro,
                transform
            );

            nuevoAro.name = $"AroRuta_{i + 1:00}";

            nuevoAro.Configurar(this,i,puntosPorAro);

            arosGenerados.Add(nuevoAro);
        }

        ActualizarVisualAros();

        Debug.Log(
            $"Ruta generada con {arosGenerados.Count} aros.",
            this
        );
    }

    private Vector3 ObtenerArribaRuta()
    {
        if (puntoB_Destino != null)
        {
            return puntoB_Destino.up;
        }

        return Vector3.up;
    }

    public bool IntentarAtravesarAro(
        AroRuta aro,
        NaveEspacial nave
    )
    {
        if (aro == null || nave == null || rutaCompletada)
        {
            return false;
        }

        int indice = aro.Indice;

        if (exigirOrden && indice != siguienteAro)
        {
            Debug.Log(
                $"Debes atravesar primero el aro {siguienteAro + 1}.",
                aro
            );

            return false;
        }

        RegistrarAroSuperado(aro);

        return true;
    }

    private void RegistrarAroSuperado(AroRuta aro)
    {
        if (aro == null || aro.FueAtravesado)
        {
            return;
        }

        aro.MarcarComoAtravesado();

        if (puntajeNave != null)
        {
            puntajeNave.SumarPuntos(aro.Puntos);
        }

        if (exigirOrden)
        {
            siguienteAro++;
        }
        else
        {
            siguienteAro = ContarArosSuperados();
        }

        ActualizarVisualAros();

        if (ContarArosSuperados() >= arosGenerados.Count)
        {
            CompletarRuta();
        }
    }

    private int ContarArosSuperados()
    {
        int cantidad = 0;

        foreach (AroRuta aro in arosGenerados)
        {
            if (aro != null && aro.FueAtravesado)
            {
                cantidad++;
            }
        }

        return cantidad;
    }

    private void CompletarRuta()
    {
        if (rutaCompletada)
        {
            return;
        }

        rutaCompletada = true;

        if (puntajeNave != null && bonusCompletarRuta > 0)
        {
            puntajeNave.SumarPuntos(bonusCompletarRuta);
        }

        if (ControladorFlujoMision.Instancia !=null)
        {
            ControladorFlujoMision.Instancia.NotificarTodosLosArosCompletados();
        }
        Debug.Log(
            $"Ruta completada. Bonus: {bonusCompletarRuta} puntos.",
            this
        );

    }

    private void ActualizarVisualAros()
    {
        for (int i = 0; i < arosGenerados.Count; i++)
        {
            AroRuta aro = arosGenerados[i];

            if (aro == null || aro.FueAtravesado)
            {
                continue;
            }

            bool esSiguiente =!exigirOrden || i == siguienteAro;

            aro.EstablecerComoSiguiente(esSiguiente);
        }
    }

    [ContextMenu("Limpiar ruta")]
    public void LimpiarRuta()
    {
        for (int i = arosGenerados.Count - 1; i >= 0; i--)
        {
            AroRuta aro = arosGenerados[i];

            if (aro == null)
            {
                continue;
            }

            if (Application.isPlaying)
            {
                Destroy(aro.gameObject);
            }
            else
            {
                DestroyImmediate(aro.gameObject);
            }
        }
        AroRuta[] arosHijos =GetComponentsInChildren<AroRuta>(true);

        foreach (AroRuta aro in arosHijos)
        {
            if (aro == null)
            {
                continue;
            }

            if (Application.isPlaying)
            {
                Destroy(aro.gameObject);
            }
            else
            {
                DestroyImmediate(aro.gameObject);
            }
        }

        arosGenerados.Clear();
        siguienteAro = 0;
        rutaCompletada = false;
    }

    private bool ValidarReferencias()
    {
        if (puntoA_Nave == null)
        {
            Debug.LogError( "RutaAros: falta asignar Punto A Nave.", this);

            return false;
        }

        if (puntoB_Destino == null)
        {
            Debug.LogError("RutaAros: falta asignar Punto B Destino.",this);

            return false;
        }

        if (prefabAro == null)
        {
            Debug.LogError("RutaAros: falta asignar el prefab del aro.",this);

            return false;
        }

        if (cantidadAros < 1)
        {
            Debug.LogError("RutaAros: Cantidad Aros debe ser mayor que cero.",this );

            return false;
        }

        return true;
    }

    private void OnDrawGizmos()
    {
        if (!mostrarGizmos || puntoA_Nave == null ||puntoB_Destino == null)
        {
            return;
        }

        Vector3 inicio = puntoA_Nave.position;
        Vector3 destino = puntoB_Destino.position;

        Gizmos.color = colorLinea;
        Gizmos.DrawLine(inicio, destino);

        Gizmos.DrawWireSphere(inicio, 0.75f);
        Gizmos.DrawWireSphere(destino, 1f);

        Vector3 direccion = destino - inicio;
        float distanciaTotal = direccion.magnitude;

        if (distanciaTotal <= 0.01f || cantidadAros <= 0)
        {
            return;
        }

        direccion.Normalize();

        float distanciaDisponible =
            distanciaTotal - separacionInicial - separacionFinal;

        if (distanciaDisponible <= 0f)
        {
            return;
        }

        Gizmos.color = colorAros;

        for (int i = 0; i < cantidadAros; i++)
        {
            float progreso =
                (i + 1f) / (cantidadAros + 1f);

            float distanciaSobreRuta =
                separacionInicial +distanciaDisponible * progreso;

            Vector3 posicion = inicio + direccion * distanciaSobreRuta;

            Gizmos.DrawWireSphere( posicion,radioGizmoAro);
        }
    }
}