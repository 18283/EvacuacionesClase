using UnityEngine;
using UnityEngine.AI;

// Un foco de fuego. Está apagado hasta que empieza la emergencia.
// Encendido, quema al jugador que entra en su zona.
public class Fuego : MonoBehaviour
{
    [Header("Partes del fuego")]
    [SerializeField] ParticleSystem llamas;
    [SerializeField] ParticleSystem humo;
    [SerializeField] Light luz;
    [SerializeField] AudioSource sonido;

    [Header("Luz")]
    [SerializeField] float intensidadLuz = 3f;
    [SerializeField] float velocidadParpadeo = 8f;

    [Header("Tamaño")]
    [SerializeField] bool iniciarEncendido = false;
    [SerializeField] bool grande = false;
    [SerializeField] bool bloqueaSalidaPrincipal = false;

    bool encendido;
    SaludJugador jugadorDentro;   // el jugador, mientras está dentro de la zona del fuego
    NavMeshObstacle obstaculo;

    public bool EsGrande => grande;
    public bool EstaEncendido => encendido;
    public bool BloqueaSalidaPrincipal => bloqueaSalidaPrincipal;

    void Awake()
    {
        obstaculo = GetComponent<NavMeshObstacle>();
        if (obstaculo != null)
        {
            obstaculo.carving = true;
            obstaculo.enabled = false; // solo bloquea cuando el fuego esté encendido
        }
        if (luz != null) luz.enabled = false;
        AplicarTamano();
        if (iniciarEncendido) Encender();
    }

    // La llama el evento "Al Iniciar Emergencia" del GestorEmergencia.
    public void Encender()
    {
        if (encendido) return;
        encendido = true;
        if (llamas != null) llamas.Play();
        if (humo != null) humo.Play();
        if (luz != null) luz.enabled = true;
        if (sonido != null) sonido.Play();
        if (obstaculo != null) obstaculo.enabled = true;

        // Si este fuego bloquea la salida principal, todos toman la ruta alternativa por las puertas traseras.
        if (bloqueaSalidaPrincipal)
        {
            PersonaEvacuando.ActivarRutaAlternativaGlobal();
        }
        else
        {
            var personas = FindObjectsByType<PersonaEvacuando>(FindObjectsSortMode.None);
            foreach (var p in personas)
                p.RecalcularRutaAhora();
        }
    }

    public void EncenderPequeno()
    {
        grande = false;
        AplicarTamano();
        Encender();
    }

    public void EncenderGrande()
    {
        grande = true;
        AplicarTamano();
        Encender();
    }

    public void Crecer()
    {
        grande = true;
        AplicarTamano();
        if (!encendido) Encender();
    }

    public bool IntentarApagar()
    {
        if (!encendido) return false;
        if (grande) return false; // los grandes no se apagan

        encendido = false;
        if (llamas != null) llamas.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        if (humo != null) humo.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        if (luz != null) luz.enabled = false;
        if (sonido != null) sonido.Stop();
        if (obstaculo != null) obstaculo.enabled = false;
        jugadorDentro = null;
        return true;
    }

    void AplicarTamano()
    {
        float escala = grande ? 2.3f : 1f;
        // No escalamos el root para no depender del scaling mode de partículas.
        transform.localScale = Vector3.one;

        if (llamas != null) llamas.transform.localScale = Vector3.one * escala;
        if (humo != null) humo.transform.localScale = Vector3.one * escala;

        if (luz != null)
        {
            luz.range = grande ? 13f : 6f;
            if (!encendido) luz.intensity = grande ? 6.5f : intensidadLuz;
        }

        // Ajuste simple de collider trigger (si existe)
        var box = GetComponent<BoxCollider>();
        if (box != null)
        {
            box.size = grande ? new Vector3(2.6f, 2.6f, 2.6f) : new Vector3(1.2f, 1.2f, 1.2f);
            box.center = new Vector3(0f, 1f, 0f);
            box.isTrigger = true;
        }

        var sphere = GetComponent<SphereCollider>();
        if (sphere != null)
        {
            sphere.radius = grande ? 1.6f : 0.8f;
            sphere.center = new Vector3(0f, 1f, 0f);
            sphere.isTrigger = true;
        }

        if (obstaculo != null)
        {
            obstaculo.carving = true;
            obstaculo.carveOnlyStationary = false;
            // Ajustar tamaño del obstáculo para que bloquee el paso
            if (obstaculo.shape == NavMeshObstacleShape.Box)
            {
                obstaculo.size = grande ? new Vector3(3.0f, 2.5f, 3.0f) : new Vector3(1.4f, 1.5f, 1.4f);
                obstaculo.center = new Vector3(0f, 1f, 0f);
            }
            else
            {
                obstaculo.radius = grande ? 1.6f : 0.8f;
                obstaculo.height = grande ? 2.5f : 1.5f;
                obstaculo.center = new Vector3(0f, 1f, 0f);
            }
        }
    }

    void Update()
    {
        if (!encendido) return;

        // PerlinNoise da números entre 0 y 1 que cambian suave: la luz titila como una llama.
        float ruido = Mathf.PerlinNoise(Time.time * velocidadParpadeo, 0f);
        float baseIntensidad = grande ? 6.5f : intensidadLuz;
        if (luz != null) luz.intensity = baseIntensidad * (0.6f + 0.4f * ruido);

        // Mientras el jugador siga dentro, lo mantiene en llamas.
        if (jugadorDentro != null)
        {
            jugadorDentro.Prender();
        }
    }

    // Unity llama a estas dos funciones cuando algo entra o sale del Box Collider con Is Trigger.
    void OnTriggerEnter(Collider otro)
    {
        SaludJugador salud = otro.GetComponent<SaludJugador>();
        if (salud != null)
        {
            jugadorDentro = salud;
        }
    }

    void OnTriggerExit(Collider otro)
    {
        if (otro.GetComponent<SaludJugador>() != null)
        {
            jugadorDentro = null;
        }
    }
}
