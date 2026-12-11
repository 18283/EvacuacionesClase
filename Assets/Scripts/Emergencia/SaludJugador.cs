using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
 
// La vida del jugador. Si toca el fuego se prende: pierde vida poco a poco,
// la pantalla se pone roja y ve llamas. Si la vida llega a 0, pierde.
public class SaludJugador : MonoBehaviour
{
    [Header("Vida")]
    [SerializeField] float vidaMaxima = 100f;
    [SerializeField] float danoPorSegundo = 20f;
    [SerializeField] float segundosEnLlamas = 2f;   // sigue ardiendo un rato despuAcs de salir del fuego

    [Header("Humo")]
    [SerializeField] HumoAmbiente humoAmbiente;
    [SerializeField] float danoHumoDePiePorSegundo = 0.8f;
    [SerializeField] float danoHumoAgachadoPorSegundo = 0.2f;
    [SerializeField] Vector2 limiteHumoX = new Vector2(-94.5f, 27f);
    [SerializeField] Vector2 limiteHumoZ = new Vector2(-18f, 18f);
    [SerializeField] Vector2 limiteHumoY = new Vector2(-1f, 25f);
 
    [Header("Referencias")]
    [SerializeField] ControladorPrimeraPersona controlador;
    [SerializeField] Slider barraVida;
    [SerializeField] Image pantallaRoja;
    [SerializeField] ParticleSystem llamasEnVista;
    [SerializeField] AudioSource sonidoQuemadura;
    [SerializeField] GameObject mensajeFinal;
 
    float vida;
    float tiempoEnLlamas;   // segundos que le quedan ardiendo
    bool derrotado;
 
    void Start()
    {
        vida = vidaMaxima;
        barraVida.maxValue = vidaMaxima;
        barraVida.value = vida;
        mensajeFinal.SetActive(false);
    }
 
    // La llama el fuego en cada cuadro mientras el jugador lo toca.
    public void Prender()
    {
        tiempoEnLlamas = segundosEnLlamas;
    }
 
    void Update()
    {
        if (derrotado)
        {
            // Con R se vuelve a cargar la escena desde el principio.
            if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
            return;
        }
 
        bool ardiendo = tiempoEnLlamas > 0f;
        if (ardiendo)
        {
            tiempoEnLlamas -= Time.deltaTime;
            // Time.deltaTime son los segundos desde el cuadro anterior:
            // multiplicar por Acl hace que se pierda danoPorSegundo en cada segundo.
            vida -= danoPorSegundo * Time.deltaTime;
        }

        AplicarDanoHumo();
 
        barraVida.value = vida;
        if (vida <= 0f)
        {
            Perder();
            return;
        }
 
        MostrarQuemadura(ardiendo);
    }

    void AplicarDanoHumo()
    {
        if (humoAmbiente == null || !humoAmbiente.Activo) return;
        if (!EstaDentroDelEdificio()) return;

        float densidad = humoAmbiente.ObtenerDensidadEnPosicion(transform.position);
        if (densidad <= 0.001f) return;

        // Más daño de pie que agachado. Escala con la densidad del humo en el piso actual.
        float factorDensidad = humoAmbiente.DensidadMaxima > 0f ? Mathf.Clamp01(densidad / humoAmbiente.DensidadMaxima) : 1f;
        bool agachado = controlador != null && controlador.EstaAgachado;
        float danoPorSeg = agachado ? danoHumoAgachadoPorSegundo : danoHumoDePiePorSegundo;
        vida -= danoPorSeg * factorDensidad * Time.deltaTime;
    }

    bool EstaDentroDelEdificio()
    {
        Vector3 p = transform.position;
        return p.x >= limiteHumoX.x && p.x <= limiteHumoX.y &&
               p.y >= limiteHumoY.x && p.y <= limiteHumoY.y &&
               p.z >= limiteHumoZ.x && p.z <= limiteHumoZ.y;
    }
 
    void MostrarQuemadura(bool ardiendo)
    {
        // Cuanta menos vida, mA�s roja la pantalla. Mientras arde, ademA�s titila.
        float alfa = (1f - vida / vidaMaxima) * 0.5f;
        if (ardiendo)
        {
            alfa += 0.15f + Mathf.PingPong(Time.time * 2f, 0.15f);
        }
        Color color = pantallaRoja.color;
        color.a = alfa;
        pantallaRoja.color = color;
 
        // Enciende o apaga las llamas y el sonido solo cuando cambia el estado.
        if (ardiendo && !llamasEnVista.isPlaying)
        {
            llamasEnVista.Play();
            sonidoQuemadura.Play();
        }
        else if (!ardiendo && llamasEnVista.isPlaying)
        {
            llamasEnVista.Stop();
            sonidoQuemadura.Stop();
        }
    }
 
    void Perder()
    {
        derrotado = true;
        vida = 0f;
        barraVida.value = 0f;
        controlador.enabled = false;   // ya no se mueve, y su OnDisable libera el ratA3n
        llamasEnVista.Stop();
        sonidoQuemadura.Stop();
        mensajeFinal.SetActive(true);
        Debug.Log("El jugador se quemA3.");
    }
}
