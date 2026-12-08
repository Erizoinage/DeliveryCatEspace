using UnityEngine;

public class DialogoClienteMision : MonoBehaviour
{
    [Header("Diálogo")]
    [SerializeField] private DatosDialogo dialogoCliente;
    [SerializeField] private ControladorDialogo controladorDialogo;

    private bool dialogoEnCurso;
    private bool dialogoCompletado;

    public void Interactuar(EntradaClienteJugador jugador)
    {
        if (jugador == null ||
            dialogoEnCurso ||
            dialogoCompletado)
        {
            return;
        }

        if (ControladorFlujoMision.Instancia == null)
        {
            return;
        }

        if (ControladorFlujoMision.Instancia.EtapaActual !=
            ControladorFlujoMision.EtapaMision.DialogoCliente)
        {
            return;
        }

        if (dialogoCliente == null ||
            controladorDialogo == null)
        {
            Debug.LogError(
                "Falta asignar el diálogo o el ControladorDialogo.",
                this
            );

            return;
        }

        dialogoEnCurso = true;
        jugador.BloquearPorDialogo(true);

        controladorDialogo.IniciarDialogo(
            dialogoCliente,
            () => FinalizarDialogo(jugador)
        );
    }

    private void FinalizarDialogo(
        EntradaClienteJugador jugador
    )
    {
        dialogoEnCurso = false;
        dialogoCompletado = true;

        if (jugador != null)
        {
            jugador.BloquearPorDialogo(false);
        }

        if (ControladorFlujoMision.Instancia != null)
        {
            ControladorFlujoMision.Instancia
                .NotificarDialogoClienteFinalizado();
        }
    }
}