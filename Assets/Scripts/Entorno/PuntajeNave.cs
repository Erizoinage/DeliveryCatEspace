using TMPro;
using UnityEngine;

public class PuntajeNave : MonoBehaviour
{
    [Header("Interfaz")]
    [SerializeField] private TextMeshProUGUI textoPuntaje;

    [Header("Configuración")]
    [SerializeField] private string prefijo = "Puntaje: ";
    [SerializeField] private int puntajeInicial;

    private int puntaje;

    public int PuntajeActual => puntaje;

    private void Awake()
    {
        puntaje = puntajeInicial;
        ActualizarUI();
    }

    public void SumarPuntos(int cantidad)
    {
        if (cantidad <= 0)
        {
            return;
        }

        puntaje += cantidad;
        ActualizarUI();

        Debug.Log(
            $"Puntaje actualizado: {puntaje}",
            this
        );
    }

    public void ReiniciarPuntaje()
    {
        puntaje = puntajeInicial;
        ActualizarUI();
    }

    public void EstablecerPuntaje(int nuevoPuntaje)
    {
        puntaje = Mathf.Max(0, nuevoPuntaje);
        ActualizarUI();
    }

    private void ActualizarUI()
    {
        if (textoPuntaje != null)
        {
            textoPuntaje.text =
                prefijo + puntaje;
        }
    }
}