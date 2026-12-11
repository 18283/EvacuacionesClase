using System.Collections;
using UnityEngine;

public class GestorFuego : MonoBehaviour
{
    [Header("Referencia")]
    [SerializeField] GestorEmergencia gestorEmergencia;

    [Header("Fuegos")]
    [SerializeField] Fuego[] fuegosInicialesPequenos;   // se encienden al inicio de la emergencia
    [SerializeField] Fuego[] fuegosPequenosProgramados; // se encienden de a uno cada intervalo
    [SerializeField] Fuego[] fuegosGrandesProgramados;  // crecen/aparecen como grandes cada intervalo

    [Header("Tiempos (segundos)")]
    [SerializeField] float intervaloPequenos = 35f;
    [SerializeField] float intervaloGrandes = 75f;
    [SerializeField] float retardoPrimerPequeno = 35f;
    [SerializeField] float retardoPrimerGrande = 75f;

    bool iniciado;

    void Start()
    {
        // Si la emergencia ya inició (por seguridad), arrancar.
        if (gestorEmergencia != null && gestorEmergencia.Iniciada)
            IniciarPropagacion();
    }

    void Update()
    {
        if (iniciado) return;
        if (gestorEmergencia != null && gestorEmergencia.Iniciada)
            IniciarPropagacion();
    }

    public void IniciarPropagacion()
    {
        if (iniciado) return;
        iniciado = true;
        StartCoroutine(Propagar());
    }

    IEnumerator Propagar()
    {
        // Fuegos iniciales pequeños
        if (fuegosInicialesPequenos != null)
        {
            foreach (var f in fuegosInicialesPequenos)
            {
                if (f != null) f.EncenderPequeno();
            }
        }

        // Programar pequeños
        StartCoroutine(EncenderSecuenciaPequenos());
        // Programar grandes
        StartCoroutine(EncenderSecuenciaGrandes());
        yield break;
    }

    IEnumerator EncenderSecuenciaPequenos()
    {
        if (fuegosPequenosProgramados == null || fuegosPequenosProgramados.Length == 0) yield break;
        yield return new WaitForSeconds(retardoPrimerPequeno);
        for (int i = 0; i < fuegosPequenosProgramados.Length; i++)
        {
            var f = fuegosPequenosProgramados[i];
            if (f != null) f.EncenderPequeno();
            if (i < fuegosPequenosProgramados.Length - 1)
                yield return new WaitForSeconds(intervaloPequenos);
        }
    }

    IEnumerator EncenderSecuenciaGrandes()
    {
        if (fuegosGrandesProgramados == null || fuegosGrandesProgramados.Length == 0) yield break;
        yield return new WaitForSeconds(retardoPrimerGrande);
        for (int i = 0; i < fuegosGrandesProgramados.Length; i++)
        {
            var f = fuegosGrandesProgramados[i];
            if (f != null) f.EncenderGrande(); // si ya estaba encendido, crece
            if (i < fuegosGrandesProgramados.Length - 1)
                yield return new WaitForSeconds(intervaloGrandes);
        }
    }
}
