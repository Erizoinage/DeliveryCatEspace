using UnityEngine;
using UnityEngine.InputSystem;

public class EntradaClienteJugador : MonoBehaviour
{
    [Header("Componentes del jugador")]
    [SerializeField] private Movimiento_Player movimiento;
    [SerializeField] private ThirdPersonCamera controlCamara;

    private DialogoClienteMision clienteCercano;
    private bool bloqueadoPorDialogo;

    private void Awake()
    {
        if (movimiento == null)
        {
            movimiento = GetComponent<Movimiento_Player>();
        }

        if (controlCamara == null)
        {
            controlCamara = GetComponent<ThirdPersonCamera>();
        }
    }

    public void OnInteract(
        InputAction.CallbackContext context
    )
    {
        if (!context.performed ||
            bloqueadoPorDialogo ||
            clienteCercano == null)
        {
            return;
        }

        clienteCercano.Interactuar(this);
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

    public void EstablecerClienteCercano(
        DialogoClienteMision cliente
    )
    {
        clienteCercano = cliente;
    }

    public void QuitarClienteCercano(
        DialogoClienteMision cliente
    )
    {
        if (clienteCercano == cliente)
        {
            clienteCercano = null;
        }
    }
}