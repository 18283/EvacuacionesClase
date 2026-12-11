using UnityEngine;
using UnityEngine.AI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PersonaEvacuando : MonoBehaviour
{
    [SerializeField] Transform puntoEncuentro;
    [SerializeField] Transform cuerpo;
    [SerializeField] float alturaRebote = 0.12f;
    [SerializeField] float pasosPorSegundo = 3f;

    [Header("Actividad antes de la alarma (opcional)")]
    [SerializeField] bool deambularAntesDeAlarma = false;
    [SerializeField] float radioDeambulacion = 8f;
    [SerializeField] float esperaMin = 1f;
    [SerializeField] float esperaMax = 3f;
    [SerializeField] float alturaMinimaPiso = -1f;
    [SerializeField] float alturaMaximaPiso = 1.5f;
    [SerializeField] bool usarLimitesXZ = false;
    [SerializeField] float limiteMinX = -999f;
    [SerializeField] float limiteMaxX = 999f;
    [SerializeField] float limiteMinZ = -999f;
    [SerializeField] float limiteMaxZ = 999f;

    [Header("Guia del jugador (opcional)")]
    [SerializeField] bool requiereGuia = false;
    [SerializeField] float distanciaGuia = 4f;
    [SerializeField] float distanciaPerderGuia = 7f;
    [SerializeField] float distanciaLlegadaPunto = 2.5f;

    [Header("Persona herida (opcional)")]
    [SerializeField] bool heridaTrasAlarma = false;
    [SerializeField] float distanciaInteraccion = 2.5f;
    [SerializeField] KeyCode teclaInteraccion = KeyCode.E;
    [SerializeField] bool usarPosicionFijaAlHerirse = false;
    [SerializeField] Vector3 posicionHeridaFija = Vector3.zero;

    NavMeshAgent agente;
    Vector3 positionCuerpo;
    Quaternion rotacionCuerpo;
    Vector3 origen;
    bool evacuando;
    float tiempoEspera;
    bool esperandoGuia;
    bool fueGuiada;
    bool estaHerida;
    bool fueRescatada;
    bool llegoAlPuntoEncuentro;
    float tiempoRecalcularRuta;

    // Ruta alternativa por la puerta trasera (se activa cuando la entrada principal se bloquea)
    static readonly System.Collections.Generic.List<PersonaEvacuando> Todas = new System.Collections.Generic.List<PersonaEvacuando>();
    bool rutaTrasera;
    int indiceWaypoint;
    Vector3[] waypoints;
    float tiempoEsperaWaypoint;
    int retriesWaypoint;

    public bool LlegoAlPuntoEncuentro => llegoAlPuntoEncuentro;

    void OnEnable() { if (!Todas.Contains(this)) Todas.Add(this); }
    void OnDisable() { Todas.Remove(this); }

    public static void ActivarRutaAlternativaGlobal()
    {
        foreach (var p in Todas)
        {
            if (p != null) p.IniciarRutaTrasera();
        }
    }

    void IniciarRutaTrasera()
    {
        if (!evacuando || estaHerida || esperandoGuia || requiereGuia || llegoAlPuntoEncuentro) return;
        if (agente == null || !agente.isOnNavMesh) return;
        if (rutaTrasera) return;
        rutaTrasera = true;
        indiceWaypoint = 0;
        retriesWaypoint = 0;
        ConstruirWaypoints();
        IrAlWaypointActual();
        Debug.Log(name + " usa ruta alternativa por puerta trasera.");
    }

    void ConstruirWaypoints()
    {
        float y = transform.position.y;
        float[] pisos = { 0f, 4.5f, 9f, 13.5f, 18f };
        float yPiso = pisos[0];
        foreach (var py in pisos) if (y >= py - 1f) yPiso = py;

        waypoints = new Vector3[]
        {
            new Vector3(-91f, yPiso, 3f),      // puerta trasera (interior, piso actual)
            new Vector3(-97f, yPiso, 3f),     // salir al exterior oeste (mismo piso)
            new Vector3(-97f, 0f, -22f),      // costado sur
            new Vector3(-97f, 0f, -37f),      // rodear por el sur
            new Vector3(26f, 0f, -37f),       // llegar al lado este por fuera
            new Vector3(40.7f, 0f, -3.8f),    // punto de encuentro
        };
        for (int i = 0; i < waypoints.Length; i++)
        {
            if (NavMesh.SamplePosition(waypoints[i], out var hit, 3f, NavMesh.AllAreas))
                waypoints[i] = hit.position;
        }
    }

    void IrAlWaypointActual()
    {
        if (waypoints == null || indiceWaypoint >= waypoints.Length) return;
        agente.isStopped = false;
        agente.ResetPath();
        agente.SetDestination(waypoints[indiceWaypoint]);
    }

    public void RecalcularRutaAhora()
    {
        if (!evacuando || llegoAlPuntoEncuentro || estaHerida || esperandoGuia || requiereGuia) return;
        if (agente == null || puntoEncuentro == null || !agente.isOnNavMesh) return;
        agente.isStopped = false;
        agente.ResetPath();
        agente.SetDestination(rutaTrasera && waypoints != null && indiceWaypoint < waypoints.Length ? waypoints[indiceWaypoint] : puntoEncuentro.position);
        tiempoRecalcularRuta = 1.0f;
    }

    void Awake()
    {
        agente = GetComponent<NavMeshAgent>();
        if (cuerpo != null)
        {
            positionCuerpo = cuerpo.localPosition;
            rotacionCuerpo = cuerpo.localRotation;
        }
        origen = transform.position;
    }

    void Start()
    {
        if (deambularAntesDeAlarma)
        {
            tiempoEspera = Random.Range(0f, esperaMax);
            ElegirNuevoDestino();
        }
    }

    public void Evacuar()
    {
        evacuando = true;
        if (agente == null || puntoEncuentro == null) return;

        // Persona herida tras la alarma: queda recostada hasta que el jugador la ayude con E.
        if (heridaTrasAlarma && !fueRescatada)
        {
            estaHerida = true;
            esperandoGuia = false;

            if (usarPosicionFijaAlHerirse)
            {
                MoverAPosicionHeridaFija();
            }

            if (agente.isOnNavMesh)
            {
                agente.isStopped = true;
                agente.ResetPath();
            }
            PonerHerida();
            Debug.Log(name + " está herida. Acércate y presiona E para ayudarla.");
            return;
        }

        // Esta persona se desorienta al sonar la alarma y espera a que el jugador la guíe.
        if (requiereGuia && !fueGuiada)
        {
            esperandoGuia = true;
            if (agente.isOnNavMesh)
            {
                agente.isStopped = true;
                agente.ResetPath();
            }
            Debug.Log(name + " se desorientó y espera que el jugador la guíe.");
            return;
        }

        agente.isStopped = false;
        if (agente.isOnNavMesh)
            agente.SetDestination(puntoEncuentro.position);
    }

    void Update()
    {
        if (estaHerida)
        {
            RevisarRescate();
            return;
        }

        AnimarCuerpo();

        if (esperandoGuia || (requiereGuia && evacuando && !fueGuiada))
        {
            RevisarGuiaJugador();
            return;
        }

        if (agente == null) return;

        if (rutaTrasera && evacuando && !llegoAlPuntoEncuentro)
        {
            ProcesarRutaTrasera();
            return;
        }

        // Marcar llegada al punto para personas que evacúan solas (no guiadas).
        if (evacuando && !requiereGuia && !llegoAlPuntoEncuentro && puntoEncuentro != null)
        {
            float dist = Vector3.Distance(transform.position, puntoEncuentro.position);
            if (dist <= distanciaLlegadaPunto)
            {
                llegoAlPuntoEncuentro = true;
                if (agente.isOnNavMesh)
                {
                    agente.isStopped = true;
                    agente.ResetPath();
                }
                Debug.Log(name + " llegó al punto de encuentro.");
            }
            else if (agente.isOnNavMesh)
            {
                // Recalcular solo si la ruta está bloqueada o el agente se quedó atascado.
                tiempoRecalcularRuta -= Time.deltaTime;
                bool rutaBloqueada = agente.hasPath && agente.pathStatus != NavMeshPathStatus.PathComplete;
                bool atascado = !agente.pathPending && agente.remainingDistance > distanciaLlegadaPunto && agente.velocity.sqrMagnitude < 0.01f;
                bool sinRuta = !agente.hasPath && !agente.pathPending;

                if (rutaBloqueada || atascado || sinRuta)
                {
                    if (tiempoRecalcularRuta <= 0f)
                    {
                        agente.isStopped = false;
                        agente.ResetPath();
                        agente.SetDestination(puntoEncuentro.position);
                        tiempoRecalcularRuta = 1.0f;
                    }
                }
                else
                {
                    // ruta normal: no interrumpir
                    if (tiempoRecalcularRuta <= 0f) tiempoRecalcularRuta = 0.5f;
                }
            }
        }

        if (!deambularAntesDeAlarma || evacuando) return;
        if (!agente.isOnNavMesh) return;

        if (!agente.pathPending && agente.remainingDistance <= agente.stoppingDistance + 0.2f)
        {
            tiempoEspera -= Time.deltaTime;
            if (tiempoEspera <= 0f)
            {
                ElegirNuevoDestino();
            }
        }
    }

    void RevisarGuiaJugador()
    {
        if (agente == null || puntoEncuentro == null) return;

        Transform jugador = ObtenerJugador();
        if (jugador == null) return;

        // Si ya llegó al punto de encuentro, se queda ahí.
        float distPunto = Vector3.Distance(transform.position, puntoEncuentro.position);
        if (distPunto <= distanciaLlegadaPunto)
        {
            esperandoGuia = false;
            fueGuiada = true;
            llegoAlPuntoEncuentro = true;
            if (agente.isOnNavMesh)
            {
                agente.isStopped = true;
                agente.ResetPath();
            }
            Debug.Log(name + " llegó al punto de encuentro guiada por el jugador.");
            return;
        }

        float distancia = Vector3.Distance(transform.position, jugador.position);

        // Solo se mueve mientras el jugador está cerca (la guía). Si se aleja, se queda quieta.
        if (distancia <= distanciaGuia)
        {
            esperandoGuia = false;
            evacuando = true;
            if (agente.isOnNavMesh)
            {
                agente.isStopped = false;
                agente.SetDestination(jugador.position);
            }
        }
        else if (distancia > distanciaPerderGuia)
        {
            esperandoGuia = true;
            if (agente.isOnNavMesh)
            {
                agente.isStopped = true;
                agente.ResetPath();
            }
        }
        else
        {
            // Zona intermedia: si ya la estaban guiando, sigue un poco; si no, espera.
            if (!agente.isStopped && agente.hasPath)
            {
                if (agente.isOnNavMesh)
                    agente.SetDestination(jugador.position);
            }
            else
            {
                esperandoGuia = true;
            }
        }
    }

    void RevisarRescate()
    {
        if (agente == null || puntoEncuentro == null) return;

        Transform jugador = ObtenerJugador();
        if (jugador == null) return;

        float distancia = Vector3.Distance(transform.position, jugador.position);
        if (distancia <= distanciaInteraccion && InteraccionPresionada())
        {
            fueRescatada = true;
            estaHerida = false;
            esperandoGuia = false;
            fueGuiada = false;
            evacuando = true;
            requiereGuia = true; // tras ser rescatada, sigue al jugador hasta el punto de encuentro
            LevantarHerida();

            if (agente.isOnNavMesh)
            {
                agente.isStopped = false;
                agente.SetDestination(jugador.position);
            }

            Debug.Log(name + " fue ayudada por el jugador. Ahora lo sigue hasta el punto de encuentro.");
        }
    }

    bool InteraccionPresionada()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(teclaInteraccion);
#endif
    }

    Transform ObtenerJugador()
    {
        if (Camera.main != null) return Camera.main.transform;
        var go = GameObject.FindGameObjectWithTag("Player");
        return go != null ? go.transform : null;
    }

    void PonerHerida()
    {
        if (cuerpo == null) return;
        // Recostada en el suelo (visual). El NavMeshAgent queda en su posición.
        cuerpo.localRotation = Quaternion.Euler(90f, 0f, 0f);
        cuerpo.localPosition = new Vector3(0f, 0.25f, 0f);
    }

    void LevantarHerida()
    {
        if (cuerpo == null) return;
        cuerpo.localRotation = rotacionCuerpo;
        cuerpo.localPosition = positionCuerpo;
    }

    void MoverAPosicionHeridaFija()
    {
        Vector3 destino = posicionHeridaFija;

        // Alinear altura al NavMesh cercano para evitar flotar.
        if (NavMesh.SamplePosition(destino, out var hit, 2.0f, NavMesh.AllAreas))
            destino = hit.position;

        if (agente != null)
        {
            bool warped = false;
            if (agente.enabled)
                warped = agente.Warp(destino);
            if (!warped)
                transform.position = destino;
        }
        else
        {
            transform.position = destino;
        }
    }

    void ElegirNuevoDestino()
    {
        if (agente == null || !agente.isOnNavMesh) return;

        bool limitarXZ = usarLimitesXZ;
        float minX = limiteMinX, maxX = limiteMaxX, minZ = limiteMinZ, maxZ = limiteMaxZ;
        // Fallback de seguridad para planta baja: evita salir por puertas/exterior aunque no se configuren límites.
        if (!limitarXZ && origen.y < 2f)
        {
            limitarXZ = true;
            minX = -92f; maxX = 18f; minZ = -32f; maxZ = 18f;
        }

        for (int i = 0; i < 20; i++)
        {
            Vector2 random = Random.insideUnitCircle * radioDeambulacion;
            Vector3 candidato = origen + new Vector3(random.x, 0f, random.y);

            if (!NavMesh.SamplePosition(candidato, out var hit, 2.0f, NavMesh.AllAreas))
                continue;

            // Mantenerse en el mismo piso (no subir ni bajar por escaleras)
            if (hit.position.y < alturaMinimaPiso || hit.position.y > alturaMaximaPiso)
                continue;

            // Mantenerse dentro del área permitida del piso (evita salir por puertas/exterior)
            if (limitarXZ)
            {
                if (hit.position.x < minX || hit.position.x > maxX || hit.position.z < minZ || hit.position.z > maxZ)
                    continue;
            }

            NavMeshPath path = new NavMeshPath();
            if (!agente.CalculatePath(hit.position, path) || path.status != NavMeshPathStatus.PathComplete)
                continue;

            bool saleDePiso = false;
            for (int c = 0; c < path.corners.Length; c++)
            {
                Vector3 corner = path.corners[c];
                if (corner.y < alturaMinimaPiso || corner.y > alturaMaximaPiso)
                {
                    saleDePiso = true;
                    break;
                }
                if (limitarXZ && (corner.x < minX || corner.x > maxX || corner.z < minZ || corner.z > maxZ))
                {
                    saleDePiso = true;
                    break;
                }
            }
            if (saleDePiso) continue;

            agente.isStopped = false;
            agente.SetDestination(hit.position);
            tiempoEspera = Random.Range(esperaMin, esperaMax);
            return;
        }

        // Reintentar en el prÃ³ximo ciclo
        tiempoEspera = Random.Range(0.5f, 1.5f);
    }

    void ProcesarRutaTrasera()
    {
        if (waypoints == null || indiceWaypoint >= waypoints.Length || !agente.isOnNavMesh) return;

        Vector3 wp = waypoints[indiceWaypoint];
        float dist = Vector3.Distance(transform.position, wp);

        if (dist <= 3.0f)
        {
            indiceWaypoint++;
            retriesWaypoint = 0;
            if (indiceWaypoint >= waypoints.Length)
            {
                llegoAlPuntoEncuentro = true;
                agente.isStopped = true;
                agente.ResetPath();
                Debug.Log(name + " llegó al punto de encuentro por ruta trasera.");
                return;
            }
            IrAlWaypointActual();
            return;
        }

        tiempoEsperaWaypoint -= Time.deltaTime;
        bool rutaInvalida = agente.hasPath && agente.pathStatus != NavMeshPathStatus.PathComplete;
        bool sinRuta = !agente.hasPath && !agente.pathPending;
        bool atascado = !agente.pathPending && agente.remainingDistance > 3.5f && agente.velocity.sqrMagnitude < 0.01f;
        if ((rutaInvalida || sinRuta || atascado) && tiempoEsperaWaypoint <= 0f)
        {
            retriesWaypoint++;
            if (retriesWaypoint >= 4)
            {
                // No se puede alcanzar este waypoint: pasar al siguiente para no quedar congelado.
                indiceWaypoint++;
                retriesWaypoint = 0;
                if (indiceWaypoint >= waypoints.Length)
                {
                    llegoAlPuntoEncuentro = true;
                    agente.isStopped = true;
                    agente.ResetPath();
                    return;
                }
            }
            IrAlWaypointActual();
            tiempoEsperaWaypoint = 1.5f;
        }
        else if (agente.pathStatus == NavMeshPathStatus.PathComplete && agente.isStopped)
        {
            agente.isStopped = false;
        }
    }

    void AnimarCuerpo()
    {
        if (cuerpo == null || agente == null) return;

        float rapidez = agente.speed > 0.01f ? agente.velocity.magnitude / agente.speed : 0f;
        float rebote = Mathf.Abs(Mathf.Sin(Time.time * pasosPorSegundo * Mathf.PI)) * alturaRebote * rapidez;
        cuerpo.localPosition = positionCuerpo + Vector3.up * rebote;
    }
}

