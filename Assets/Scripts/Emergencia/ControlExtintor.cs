using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class ControlExtintor : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] Camera camara;
    [SerializeField] Transform puntoSujecion; // donde se coloca el extintor al recogerlo
    [SerializeField] ParticleSystem particulasExtintor; // spray
    [SerializeField] TMP_Text textoAviso;

    [Header("Config")]
    [SerializeField] float distanciaRecoger = 2.2f;
    [SerializeField] float distanciaRociar = 3.5f;
    [SerializeField] Key teclaRecoger = Key.G;

    ExtintorPickup extintorEquipado;
    ExtintorPickup extintorCercano;
    float mensajeHasta;

    void Start()
    {
        if (particulasExtintor != null)
        {
            particulasExtintor.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }

    void Update()
    {
        BuscarExtintorCercano();
        ManejarRecogida();
        ManejarUso();
        ActualizarTexto();
    }

    void BuscarExtintorCercano()
    {
        extintorCercano = null;
        if (extintorEquipado != null) return;

        var pickups = FindObjectsByType<ExtintorPickup>(FindObjectsSortMode.None);
        float mejor = float.MaxValue;
        foreach (var p in pickups)
        {
            if (p == null || p.Recogido) continue;
            float d = Vector3.Distance(transform.position, p.transform.position);
            if (d <= distanciaRecoger && d < mejor)
            {
                mejor = d;
                extintorCercano = p;
            }
        }
    }

    void ManejarRecogida()
    {
        if (Keyboard.current == null) return;
        if (!Keyboard.current[teclaRecoger].wasPressedThisFrame) return;

        // Si ya tiene uno, permitir devolverlo cuando está cerca de su lugar original
        if (extintorEquipado != null)
        {
            float d = extintorEquipado.DistanciaAOriginal(transform.position);
            if (d <= distanciaRecoger)
            {
                extintorEquipado.Devolver();
                extintorEquipado = null;
                if (particulasExtintor != null)
                    particulasExtintor.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                MostrarMensaje("Extintor colocado en su lugar", 1.5f);
            }
            else
            {
                MostrarMensaje("Acércate al lugar original para devolver el extintor", 1.2f);
            }
            return;
        }

        if (extintorCercano == null) return;

        extintorEquipado = extintorCercano;
        extintorEquipado.Recoger(puntoSujecion != null ? puntoSujecion : camara.transform);
        MostrarMensaje("Extintor equipado. Clic izquierdo para usar", 2f);
    }

    void ManejarUso()
    {
        if (extintorEquipado == null) return;
        if (Mouse.current == null) return;

        bool rociando = Mouse.current.leftButton.isPressed;
        if (rociando)
        {
            if (particulasExtintor != null && !particulasExtintor.isPlaying) particulasExtintor.Play();
            IntentarApagar();
        }
        else
        {
            if (particulasExtintor != null && particulasExtintor.isPlaying)
                particulasExtintor.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }

    void IntentarApagar()
    {
        if (camara == null) return;
        Ray ray = new Ray(camara.transform.position, camara.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, distanciaRociar))
        {
            var fuego = hit.collider.GetComponentInParent<Fuego>();
            if (fuego == null) return;

            if (!fuego.EstaEncendido) return;

            if (fuego.EsGrande)
            {
                MostrarMensaje("Fuego grande: no se puede apagar. ¡Evacúa!", 1.0f);
                return;
            }

            bool apagado = fuego.IntentarApagar();
            if (apagado)
            {
                MostrarMensaje("Fuego apagado", 1.5f);
            }
        }
    }

    void ActualizarTexto()
    {
        if (textoAviso == null) return;

        if (Time.time < mensajeHasta) return; // mantener mensaje temporal

        if (extintorEquipado != null)
        {
            float d = extintorEquipado.DistanciaAOriginal(transform.position);
            if (d <= distanciaRecoger)
                textoAviso.text = "Presiona G para colocar extintor | Clic izquierdo para usar";
            else
                textoAviso.text = "Extintor listo (clic izquierdo)";
        }
        else if (extintorCercano != null)
        {
            textoAviso.text = "Presiona G para recoger extintor";
        }
        else
        {
            // no pisar otros textos del HUD si no hay nada que decir
            if (textoAviso.text == "Presiona G para recoger extintor" ||
                textoAviso.text == "Extintor listo (clic izquierdo)" ||
                textoAviso.text.StartsWith("Presiona G para colocar extintor") ||
                textoAviso.text.StartsWith("Fuego grande") ||
                textoAviso.text == "Fuego apagado" ||
                textoAviso.text == "Extintor colocado en su lugar" ||
                textoAviso.text.StartsWith("Acércate al lugar original"))
                textoAviso.text = "";
        }
    }

    void MostrarMensaje(string msg, float duracion)
    {
        if (textoAviso == null) return;
        textoAviso.text = msg;
        mensajeHasta = Time.time + duracion;
    }
}
