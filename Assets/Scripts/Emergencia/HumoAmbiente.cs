using UnityEngine;

public class HumoAmbiente : MonoBehaviour
{
    [System.Serializable]
    public class HumoPiso
    {
        public string nombre;
        public float yMin;
        public float yMax;
        [HideInInspector] public float densidad;
        [HideInInspector] public int fuegosTotales;
        [HideInInspector] public int fuegosEncendidos;
    }

    [SerializeField] Color colorHumo = new Color(0.35f, 0.35f, 0.35f);
    [SerializeField] float densidadMaximaPorPiso = 0.06f;
    [SerializeField] float segundosParaLlenar = 30f;
    [SerializeField] float segundosParaDisipar = 20f;
    [SerializeField] Transform jugador;

    [SerializeField] HumoPiso[] pisos = new HumoPiso[]
    {
        new HumoPiso{ nombre="PB", yMin=-1f,  yMax=2.5f },
        new HumoPiso{ nombre="P1", yMin=2.5f, yMax=7f },
        new HumoPiso{ nombre="P2", yMin=7f,   yMax=11.5f },
        new HumoPiso{ nombre="P3", yMin=11.5f,yMax=16f },
        new HumoPiso{ nombre="P4", yMin=16f,  yMax=25f },
    };

    bool activo;
    Fuego[] fuegos;

    public bool Activo => activo;
    public float DensidadMaxima => densidadMaximaPorPiso;
    public float DensidadActual => RenderSettings.fog ? RenderSettings.fogDensity : 0f;

    public void Activar()
    {
        activo = true;
        AsegurarPisos();
        if (fuegos == null || fuegos.Length == 0)
            fuegos = FindObjectsByType<Fuego>(FindObjectsSortMode.None);

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = colorHumo;
        RenderSettings.fogDensity = 0f;
    }

    void Awake()
    {
        AsegurarPisos();
    }

    void Start()
    {
        if (jugador == null)
        {
            var go = GameObject.Find("Jugador");
            if (go != null) jugador = go.transform;
        }
        AsegurarPisos();
    }

    void AsegurarPisos()
    {
        if (pisos != null && pisos.Length > 0) return;
        pisos = new HumoPiso[]
        {
            new HumoPiso{ nombre="PB", yMin=-1f,  yMax=2.5f },
            new HumoPiso{ nombre="P1", yMin=2.5f, yMax=7f },
            new HumoPiso{ nombre="P2", yMin=7f,   yMax=11.5f },
            new HumoPiso{ nombre="P3", yMin=11.5f,yMax=16f },
            new HumoPiso{ nombre="P4", yMin=16f,  yMax=25f },
        };
    }

    void Update()
    {
        if (!activo || pisos == null) return;

        if (fuegos == null || fuegos.Length == 0)
            fuegos = FindObjectsByType<Fuego>(FindObjectsSortMode.None);

        ActualizarConteoFuegos();

        for (int i = 0; i < pisos.Length; i++)
        {
            var p = pisos[i];
            float objetivo = 0f;
            if (p.fuegosTotales > 0)
                objetivo = (p.fuegosEncendidos / (float)p.fuegosTotales) * densidadMaximaPorPiso;
            else
                objetivo = 0f;

            float velocidad = (objetivo > p.densidad)
                ? (densidadMaximaPorPiso / Mathf.Max(0.1f, segundosParaLlenar))
                : (densidadMaximaPorPiso / Mathf.Max(0.1f, segundosParaDisipar));

            p.densidad = Mathf.MoveTowards(p.densidad, objetivo, velocidad * Time.deltaTime);
        }

        // Visual: usar densidad del piso donde está el jugador
        float densidadVisual = ObtenerDensidadEnPosicion(jugador != null ? jugador.position : Vector3.zero);
        RenderSettings.fogDensity = densidadVisual;
    }

    void ActualizarConteoFuegos()
    {
        for (int i = 0; i < pisos.Length; i++)
        {
            pisos[i].fuegosTotales = 0;
            pisos[i].fuegosEncendidos = 0;
        }

        if (fuegos == null) return;
        foreach (var f in fuegos)
        {
            if (f == null) continue;
            int idx = IndicePiso(f.transform.position.y);
            if (idx < 0) continue;
            pisos[idx].fuegosTotales++;
            if (f.EstaEncendido) pisos[idx].fuegosEncendidos++;
        }
    }

    int IndicePiso(float y)
    {
        for (int i = 0; i < pisos.Length; i++)
        {
            if (y >= pisos[i].yMin && y < pisos[i].yMax) return i;
        }
        // si está justo en el límite superior del último
        if (pisos.Length > 0 && y >= pisos[pisos.Length - 1].yMin) return pisos.Length - 1;
        return -1;
    }

    public float ObtenerDensidadEnPosicion(Vector3 posicion)
    {
        if (!activo || pisos == null) return 0f;
        int idx = IndicePiso(posicion.y);
        if (idx < 0) return 0f;
        return pisos[idx].densidad;
    }
}
