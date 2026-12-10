using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GestorResultados : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] GestorEmergencia gestorEmergencia;
    [SerializeField] PersonaEvacuando personaDesorientada;
    [SerializeField] PersonaEvacuando personaHerida1;
    [SerializeField] PersonaEvacuando personaHerida2;
    [SerializeField] PersonaEvacuando personaHerida3;

    [Header("UI")]
    [SerializeField] GameObject panelResultados;
    [SerializeField] TMP_Text textoTiempo;
    [SerializeField] TMP_Text textoPersonas;
    [SerializeField] TMP_Text textoMisionDesorientada;
    [SerializeField] TMP_Text textoMisionHeridas;
    [SerializeField] TMP_Text textoResultado;
    [SerializeField] Button botonReiniciar;

    [Header("Configuración")]
    [SerializeField] float tiempoLimiteSegundos = 600f;

    bool finalizado;

    void Start()
    {
        if (panelResultados != null) panelResultados.SetActive(false);
        if (botonReiniciar != null) botonReiniciar.onClick.AddListener(Reiniciar);
    }

    void Update()
    {
        if (finalizado) return;
        if (gestorEmergencia == null || !gestorEmergencia.Iniciada) return;

        if (gestorEmergencia.TiempoDesdeInicio >= tiempoLimiteSegundos)
        {
            MostrarResultados();
        }
    }

    void MostrarResultados()
    {
        finalizado = true;

        int desorientada = (personaDesorientada != null && personaDesorientada.LlegoAlPuntoEncuentro) ? 1 : 0;
        int heridas = 0;
        if (personaHerida1 != null && personaHerida1.LlegoAlPuntoEncuentro) heridas++;
        if (personaHerida2 != null && personaHerida2.LlegoAlPuntoEncuentro) heridas++;
        if (personaHerida3 != null && personaHerida3.LlegoAlPuntoEncuentro) heridas++;

        int total = desorientada + heridas;
        bool exito = total >= 3;

        float tiempo = Mathf.Min(gestorEmergencia.TiempoDesdeInicio, tiempoLimiteSegundos);
        int minutos = Mathf.FloorToInt(tiempo / 60f);
        int segundos = Mathf.FloorToInt(tiempo % 60f);

        if (textoTiempo != null) textoTiempo.text = $"Tiempo de evacuación: {minutos:00}:{segundos:00}";
        if (textoPersonas != null) textoPersonas.text = $"Personas salvadas: {total}/4";
        if (textoMisionDesorientada != null) textoMisionDesorientada.text = $"Apoyo a persona desorientada: {desorientada}/1";
        if (textoMisionHeridas != null) textoMisionHeridas.text = $"Apoyo a personas heridas: {heridas}/3";
        if (textoResultado != null) textoResultado.text = exito ? "Resultado: ÉXITO" : "Resultado: FRACASO";

        if (panelResultados != null) panelResultados.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;

        Debug.Log($"[Resultados] Tiempo={minutos:00}:{segundos:00} Salvadas={total}/4 Desorientada={desorientada}/1 Heridas={heridas}/3 Exito={exito}");
    }

    public void Reiniciar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
