using UnityEngine;

public class Tienda : MonoBehaviour
{
    [Header("Caja disponible")]
    [SerializeField] private PaqueteEntrega prefabPaquete;
    [SerializeField] private Transform puntoAparicionCaja;
    [SerializeField] private float distanciaDesdeTienda = 1.5f;

    private void Start()
    {
        if (prefabPaquete == null)
        {
            Debug.LogError("Asigna el prefab de PaqueteEntrega a la tienda.", this);
            return;
        }

        Vector3 posicion = puntoAparicionCaja != null
            ? puntoAparicionCaja.position
            : ObtenerPosicionAparicion();

        Quaternion rotacion = puntoAparicionCaja != null
            ? puntoAparicionCaja.rotation
            : transform.rotation;

        Instantiate(prefabPaquete, posicion, rotacion);
    }

    private Vector3 ObtenerPosicionAparicion()
    {
        Collider tiendaCollider = GetComponent<Collider>();
        float distancia = distanciaDesdeTienda;

        if (tiendaCollider != null)
            distancia += tiendaCollider.bounds.extents.magnitude;

        return transform.position
            + transform.forward * distancia
            + transform.up * 0.75f;
    }
}
