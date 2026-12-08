using UnityEngine;

// Red de seguridad: si el jugador cae o sale del escenario, vuelve al punto de inicio.
public class LimiteEscenario : MonoBehaviour
{
    [SerializeField] ControladorPrimeraPersona controlador;
    // Cubre todo el condominio: edificio + los 4 bordes (X -117.93..66.1, Z -61..67),
    // con un pequeño margen. X: -120..69 | Y: -8.5..23.5 (Piso_4=17.9) | Z: -63.5..69.5
    [SerializeField] Bounds limites = new Bounds(new Vector3(-25.92f, 7.5f, 3f), new Vector3(189.03f, 32f, 133f));

    Vector3 puntoInicio;

    void Start()
    {
        puntoInicio = transform.position;
    }

    void Update()
    {
        if (!limites.Contains(transform.position))
        {
            controlador.Teletransportar(puntoInicio);
            Debug.Log("El jugador volvió al punto de inicio.");
        }
    }

    // Dibuja los límites en la vista Scene cuando el objeto está seleccionado.
    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.5f, 0f, 0.6f);
        Gizmos.DrawWireCube(limites.center, limites.size);
    }
}
