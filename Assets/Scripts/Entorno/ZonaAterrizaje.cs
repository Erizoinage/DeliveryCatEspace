using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Collider))]
public class ZonaAterrizaje : MonoBehaviour
{
    [SerializeField] private float margenAltura = 0.5f;
    [SerializeField] private float alturaMaximaAproximacion = 12f;

    private Collider zonaCollider;

    public Vector3 NormalAterrizaje => transform.up;

    private void Awake()
    {
        zonaCollider = GetComponent<Collider>();
        zonaCollider.isTrigger = true;
    }

    private void Reset()
    {
        zonaCollider = GetComponent<Collider>();
        zonaCollider.isTrigger = true;
    }

    private void OnValidate()
    {
        zonaCollider = GetComponent<Collider>();
        if (zonaCollider != null)
            zonaCollider.isTrigger = true;

        margenAltura = Mathf.Max(0f, margenAltura);
        alturaMaximaAproximacion = Mathf.Max(0f, alturaMaximaAproximacion);
    }

    public bool TryGetSuperficieAterrizaje(
        Vector3 posicionNave,
        LayerMask capasSuperficie,
        out Vector3 punto,
        out Vector3 normal)
    {
        punto = default;
        normal = NormalAterrizaje;

        if (zonaCollider == null)
            zonaCollider = GetComponent<Collider>();

        if (zonaCollider == null)
            return false;

        float distanciaMaxima =
            alturaMaximaAproximacion + zonaCollider.bounds.extents.magnitude;

        if (!Physics.Raycast(
                posicionNave,
                -normal,
                out RaycastHit hit,
                distanciaMaxima,
                capasSuperficie,
                QueryTriggerInteraction.Ignore))
        {
            return false;
        }

        if (Vector3.Dot(hit.normal, normal) < 0.5f)
            return false;

        punto = hit.point;
        normal = hit.normal;
        return true;
    }

    public bool EstaDentro(Vector3 posicion)
    {
        if (zonaCollider == null)
            zonaCollider = GetComponent<Collider>();

        if (zonaCollider == null)
            return false;

        Vector3 puntoMasCercano = zonaCollider.ClosestPoint(posicion);

        Vector3 diferencia = posicion - puntoMasCercano;
        float altura = Vector3.Dot(diferencia, NormalAterrizaje);
        Vector3 desviacionLateral =
            Vector3.ProjectOnPlane(diferencia, NormalAterrizaje);

        return altura >= -margenAltura &&
               altura <= alturaMaximaAproximacion &&
               desviacionLateral.sqrMagnitude <= margenAltura * margenAltura;
    }

}
