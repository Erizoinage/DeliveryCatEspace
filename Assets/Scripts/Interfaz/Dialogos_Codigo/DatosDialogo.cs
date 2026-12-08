using System;
using UnityEngine;

[CreateAssetMenu(
    fileName = "NuevoDialogo",
    menuName = "Dialogos/Datos de dialogo"
)]
public class DatosDialogo : ScriptableObject
{
    [Serializable]
    public class LineaDialogo
    {
        [Header("Personaje")]
        public string nombrePersonaje;

        [TextArea(3, 8)]
        public string texto;

        [Header("Retrato")]
        public Sprite retrato;

        [Tooltip("Permite mostrar el retrato mirando hacia el otro lado.")]
        public bool voltearRetrato;
    }

    [Header("Conversación")]
    [SerializeField] private LineaDialogo[] lineas;

    public int CantidadLineas =>
        lineas != null ? lineas.Length : 0;

    public LineaDialogo ObtenerLinea(int indice)
    {
        if (lineas == null ||
            indice < 0 ||
            indice >= lineas.Length)
        {
            return null;
        }

        return lineas[indice];
    }
}
