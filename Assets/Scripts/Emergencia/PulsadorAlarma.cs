using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PulsadorAlarma : MonoBehaviour
{
    [SerializeField] GestorEmergencia gestorEmergencia;
    [SerializeField] float distanciaInteraccion = 2.5f;
    [SerializeField] KeyCode tecla = KeyCode.F;

    bool activado;

    void Update()
    {
        if (activado || gestorEmergencia == null) return;

        Transform jugador = Camera.main != null ? Camera.main.transform : null;
        if (jugador == null)
        {
            var go = GameObject.FindGameObjectWithTag("Player");
            if (go != null) jugador = go.transform;
        }
        if (jugador == null) return;

        float distancia = Vector3.Distance(transform.position, jugador.position);
        if (distancia <= distanciaInteraccion && TeclaPresionada())
        {
            activado = true;
            Debug.Log("Pulsador de alarma activado por el jugador.");
            gestorEmergencia.IniciarEmergencia();
        }
    }

    bool TeclaPresionada()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(tecla);
#endif
    }
}
