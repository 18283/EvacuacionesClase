using UnityEngine;
using UnityEngine.Events;

public class GestorEmergencia : MonoBehaviour
{
    [SerializeField] bool iniciarAutomaticamente = false;
    [SerializeField] float segundosAntesDeEmpezar = 20f;
    [SerializeField] UnityEvent alIniciarEmergencia;

    bool iniciada;
    float tiempoInicio;

    public bool Iniciada => iniciada;
    public float TiempoDesdeInicio => iniciada ? Time.time - tiempoInicio : 0f;

    void Start()
    {
        if (iniciarAutomaticamente)
            Invoke(nameof(IniciarEmergencia), segundosAntesDeEmpezar);
    }

    public void IniciarEmergencia()
    {
        if (iniciada) return;
        iniciada = true;
        tiempoInicio = Time.time;

        Debug.Log("!Empezo la emergencia!");
        alIniciarEmergencia.Invoke();
    }
}
