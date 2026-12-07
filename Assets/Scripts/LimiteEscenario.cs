using UnityEngine;

// Red de seguridad: si el jugador cae o sale del escenario, vuelve al punto de inicio.
public class LimiteEscenario : MonoBehaviour
{
    [SerializeField] ControladorPrimeraPersona controlador;
    // Cubre todo el edificio (X -93.9..26) y el patio de encuentro
    // (Entrada_40x80, X 25.9..65.9), ambos en Z -37..43, con margen.
    // X: -97..69 | Y: -8.5..23.5 (Piso_4=17.9) | Z: -40..46
    [SerializeField] Bounds limites = new Bounds(new Vector3(-14f, 7.5f, 3f), new Vector3(166f, 32f, 86f));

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
