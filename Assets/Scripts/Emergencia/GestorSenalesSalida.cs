using UnityEngine;
using System.Collections.Generic;

public class GestorSenalesSalida : MonoBehaviour
{
    [SerializeField] GestorEmergencia gestorEmergencia;
    [SerializeField] bool apagarFocosEnEmergencia = true;

    SenalSalida[] senales;
    Fuego[] fuegos;
    Light[] lucesFocos;
    bool emergenciaAplicada;

    void Start()
    {
        senales = FindObjectsByType<SenalSalida>(FindObjectsSortMode.None);
        fuegos = FindObjectsByType<Fuego>(FindObjectsSortMode.None);
        CacheFocos();

        // Estado inicial: normal, focos encendidos
        foreach (var s in senales) s.SetEstado(SenalSalida.Estado.Normal);
        SetFocosEncendidos(true);
    }

    void Update()
    {
        if (gestorEmergencia == null)
        {
            // intentar encontrar
            gestorEmergencia = FindAnyObjectByType<GestorEmergencia>();
        }

        bool emergencia = gestorEmergencia != null && gestorEmergencia.Iniciada;

        if (emergencia && !emergenciaAplicada)
        {
            emergenciaAplicada = true;
            if (apagarFocosEnEmergencia) SetFocosEncendidos(false);
        }

        // Actualizar estado de cada señal
        bool salidaPrincipalBloqueada = SalidaPrincipalBloqueada();

        foreach (var s in senales)
        {
            if (s == null) continue;
            if (!emergencia)
            {
                s.SetEstado(SenalSalida.Estado.Normal);
                continue;
            }

            if (s.EsSalidaPrincipal && salidaPrincipalBloqueada)
                s.SetEstado(SenalSalida.Estado.Bloqueada);
            else
                s.SetEstado(SenalSalida.Estado.Emergencia);
        }

        // Si por alguna razón la emergencia no está activa, mantener focos encendidos
        if (!emergencia && emergenciaAplicada)
        {
            // no volver a encender automáticamente salvo reset; pero por seguridad
        }
    }

    bool SalidaPrincipalBloqueada()
    {
        if (fuegos == null) return false;
        foreach (var f in fuegos)
        {
            if (f == null) continue;
            if (f.EstaEncendido && f.BloqueaSalidaPrincipal) return true;
        }
        return false;
    }

    void CacheFocos()
    {
        var list = new List<Light>();
        var focosRoot = GameObject.Find("Focos");
        if (focosRoot != null)
        {
            var luces = focosRoot.GetComponentsInChildren<Light>(true);
            list.AddRange(luces);
        }
        else
        {
            // fallback: buscar por nombre
            var all = FindObjectsByType<Light>(FindObjectsSortMode.None);
            foreach (var l in all)
            {
                if (l == null) continue;
                if (l.transform.root != null && l.transform.root.name == "Focos") list.Add(l);
                else if (l.gameObject.name == "Luz" && l.transform.parent != null && l.transform.parent.name.StartsWith("Foco_")) list.Add(l);
            }
        }
        lucesFocos = list.ToArray();
        Debug.Log("[SenalesSalida] Focos cacheados: " + lucesFocos.Length);
    }

    void SetFocosEncendidos(bool encendidos)
    {
        if (lucesFocos == null) CacheFocos();
        foreach (var l in lucesFocos)
        {
            if (l == null) continue;
            l.enabled = encendidos;
        }
        Debug.Log("[SenalesSalida] Focos encendidos=" + encendidos + " count=" + (lucesFocos != null ? lucesFocos.Length : 0));
    }
}
