using UnityEngine;
using UnityEngine.InputSystem;

public class EntradaTiendaJugador : MonoBehaviour
{
    [Header("Componentes del jugador")]
    [SerializeField] private Movimiento_Player movimiento;
    [SerializeField] private GravityBody gravedad;
    [SerializeField] private ThirdPersonCamera controlCamara;

    private Tienda tiendaCercana;
    private bool bloqueadoPorDialogo;

    public bool BloqueadoPorDialogo =>
        bloqueadoPorDialogo;

    private void Awake()
    {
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
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (!context.performed || bloqueadoPorDialogo)
        {
            return;
        }

        if (tiendaCercana != null)
        {
            tiendaCercana.Interactuar(this);
        }
    }

    public void BloquearPorDialogo(bool bloquear)
    {
        bloqueadoPorDialogo = bloquear;

        if (movimiento != null)
        {
            movimiento.enabled = !bloquear;
        }

        if (controlCamara != null)
        {
            controlCamara.enabled = !bloquear;
        }

        if (bloquear)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public void EstablecerTiendaCercana(Tienda tienda)
    {
        tiendaCercana = tienda;
    }

    public void QuitarTiendaCercana(Tienda tienda)
    {
        if (tiendaCercana == tienda)
        {
            tiendaCercana = null;
        }
    }
}