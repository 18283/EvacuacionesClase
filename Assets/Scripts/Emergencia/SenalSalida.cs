using UnityEngine;

public class SenalSalida : MonoBehaviour
{
    public enum Estado { Normal = 0, Emergencia = 1, Bloqueada = 2 }

    [SerializeField] bool esSalidaPrincipal = false;
    [SerializeField] string puertaName;

    public bool EsSalidaPrincipal => esSalidaPrincipal;
    public string PuertaName => puertaName;

    [SerializeField] Renderer targetRenderer;
    [SerializeField] Light luzSenal;

    MaterialPropertyBlock mpb;
    Estado estadoActual = (Estado)(-1);
    float blinkTimer;

    static readonly Color Verde = new Color(0.1f, 1f, 0.25f, 1f);
    static readonly Color Rojo = new Color(1f, 0.15f, 0.1f, 1f);
    static readonly Color Amarillo = new Color(1f, 0.9f, 0.1f, 1f);

    void Awake()
    {
        if (targetRenderer == null) targetRenderer = GetComponentInChildren<Renderer>();
        if (luzSenal == null) luzSenal = GetComponentInChildren<Light>();
        mpb = new MaterialPropertyBlock();
        AplicarEstado(Estado.Normal, true);
    }

    public void SetEstado(Estado estado)
    {
        if (estado == estadoActual) return;
        AplicarEstado(estado, true);
    }

    void Update()
    {
        if (estadoActual == Estado.Emergencia || estadoActual == Estado.Bloqueada)
        {
            // parpadeo
            blinkTimer += Time.deltaTime;
            bool on = Mathf.FloorToInt(blinkTimer * 2f) % 2 == 0; // 2 Hz
            float intensity = on ? 1.2f : 0.15f;
            Color c = estadoActual == Estado.Bloqueada ? Amarillo : Rojo;
            AplicarColor(c * intensity, c);
        }
    }

    void AplicarEstado(Estado estado, bool force)
    {
        estadoActual = estado;
        blinkTimer = 0f;
        Color c = Verde;
        if (estado == Estado.Emergencia) c = Rojo;
        if (estado == Estado.Bloqueada) c = Amarillo;
        AplicarColor(c * 1.2f, c);
    }

    void AplicarColor(Color emissive, Color lightColor)
    {
        if (targetRenderer != null)
        {
            targetRenderer.GetPropertyBlock(mpb);
            if (targetRenderer.sharedMaterial != null)
            {
                if (targetRenderer.sharedMaterial.HasProperty("_BaseColor")) mpb.SetColor("_BaseColor", emissive);
                if (targetRenderer.sharedMaterial.HasProperty("_Color")) mpb.SetColor("_Color", emissive);
                if (targetRenderer.sharedMaterial.HasProperty("_EmissionColor")) mpb.SetColor("_EmissionColor", emissive);
                if (targetRenderer.sharedMaterial.HasProperty("_ColorSenal")) mpb.SetColor("_ColorSenal", emissive);
            }
            targetRenderer.SetPropertyBlock(mpb);
        }
        if (luzSenal != null)
        {
            luzSenal.color = lightColor;
            luzSenal.enabled = true;
            luzSenal.intensity = Mathf.Max(emissive.r, Mathf.Max(emissive.g, emissive.b));
        }
    }
}
