using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ControladorDialogo : MonoBehaviour
{
    [Header("Panel principal")]
    [SerializeField] private GameObject panelDialogo;

    [Header("Elementos visuales")]
    [SerializeField] private TextMeshProUGUI textoNombre;
    [SerializeField] private TextMeshProUGUI textoDialogo;
    [SerializeField] private Image imagenRetrato;
    [SerializeField] private GameObject indicadorContinuar;

    [Header("Escritura")]
    [SerializeField] private bool escribirProgresivamente = true;
    [SerializeField] private float caracteresPorSegundo = 35f;

    [Header("Entrada")]
    [Tooltip("Permite avanzar haciendo clic en cualquier zona de la pantalla.")]
    [SerializeField] private bool avanzarConClic = true;

    private DatosDialogo dialogoActual;
    private DatosDialogo.LineaDialogo lineaActual;

    private int indiceLinea;
    private int caracteresVisibles;

    private float acumuladorCaracteres;

    private bool dialogoActivo;
    private bool escribiendo;

    private Action accionAlTerminar;

    public bool DialogoActivo => dialogoActivo;

    private void Awake()
    {
        if (panelDialogo != null)
        {
            panelDialogo.SetActive(false);
        }
    }

    private void Update()
    {
        if (!dialogoActivo)
        {
            return;
        }

        ActualizarEscritura();

        if (!avanzarConClic)
        {
            return;
        }

        if (Mouse.current == null ||
            !Mouse.current.leftButton.wasPressedThisFrame)
        {
            return;
        }

        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        AvanzarDialogo();
    }

    public void IniciarDialogo(
        DatosDialogo nuevoDialogo,
        Action alTerminar = null
    )
    {
        if (nuevoDialogo == null ||
            nuevoDialogo.CantidadLineas == 0)
        {
            Debug.LogWarning(
                "No hay líneas de diálogo para mostrar.",
                this
            );

            alTerminar?.Invoke();
            return;
        }

        dialogoActual = nuevoDialogo;
        accionAlTerminar = alTerminar;
        indiceLinea = 0;
        dialogoActivo = true;

        if (panelDialogo != null)
        {
            panelDialogo.SetActive(true);
        }

        // El botón permanece activo siempre que el panel esté activo.
        if (indicadorContinuar != null)
        {
            indicadorContinuar.SetActive(true);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        MostrarLineaActual();
    }

    public void AvanzarDialogo()
    {
        if (!dialogoActivo)
        {
            return;
        }

        // Si el texto sigue escribiéndose, muestra la frase completa.
        if (escribiendo)
        {
            CompletarTextoActual();
            return;
        }

        indiceLinea++;

        if (dialogoActual == null ||
            indiceLinea >= dialogoActual.CantidadLineas)
        {
            FinalizarDialogo();
            return;
        }

        MostrarLineaActual();
    }

    private void MostrarLineaActual()
    {
        lineaActual = dialogoActual.ObtenerLinea(indiceLinea);

        if (lineaActual == null)
        {
            FinalizarDialogo();
            return;
        }

        if (textoNombre != null)
        {
            textoNombre.text = lineaActual.nombrePersonaje;
        }

        if (imagenRetrato != null)
        {
            imagenRetrato.sprite = lineaActual.retrato;
            imagenRetrato.enabled = lineaActual.retrato != null;

            RectTransform rectRetrato = imagenRetrato.rectTransform;
            Vector3 escala = rectRetrato.localScale;

            escala.x =
                Mathf.Abs(escala.x) *
                (lineaActual.voltearRetrato ? -1f : 1f);

            rectRetrato.localScale = escala;
        }

        // El botón continúa activo durante toda la escritura.
        if (indicadorContinuar != null)
        {
            indicadorContinuar.SetActive(true);
        }

        caracteresVisibles = 0;
        acumuladorCaracteres = 0f;

        if (escribirProgresivamente)
        {
            escribiendo = true;

            if (textoDialogo != null)
            {
                textoDialogo.text = string.Empty;
            }
        }
        else
        {
            CompletarTextoActual();
        }
    }

    private void ActualizarEscritura()
    {
        if (!escribiendo ||
            lineaActual == null ||
            textoDialogo == null)
        {
            return;
        }

        acumuladorCaracteres +=
            caracteresPorSegundo * Time.unscaledDeltaTime;

        int nuevaCantidad =
            Mathf.FloorToInt(acumuladorCaracteres);

        if (nuevaCantidad <= caracteresVisibles)
        {
            return;
        }

        caracteresVisibles = Mathf.Clamp(
            nuevaCantidad,
            0,
            lineaActual.texto.Length
        );

        textoDialogo.text = lineaActual.texto.Substring(
            0,
            caracteresVisibles
        );

        if (caracteresVisibles >= lineaActual.texto.Length)
        {
            CompletarTextoActual();
        }
    }

    private void CompletarTextoActual()
    {
        escribiendo = false;

        if (textoDialogo != null && lineaActual != null)
        {
            textoDialogo.text = lineaActual.texto;
        }

        // Se mantiene activo, aunque el texto haya terminado.
        if (indicadorContinuar != null)
        {
            indicadorContinuar.SetActive(true);
        }
    }

    public void FinalizarDialogo()
    {
        if (!dialogoActivo)
        {
            return;
        }

        dialogoActivo = false;
        escribiendo = false;
        dialogoActual = null;
        lineaActual = null;

        if (panelDialogo != null)
        {
            panelDialogo.SetActive(false);
        }

        Action accionGuardada = accionAlTerminar;
        accionAlTerminar = null;

        accionGuardada?.Invoke();
    }
}