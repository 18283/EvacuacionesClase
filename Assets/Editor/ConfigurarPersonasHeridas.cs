using UnityEditor;
using UnityEngine;

public static class ConfigurarPersonasHeridas
{
    [MenuItem("Herramientas/Configurar Personas Heridas")]
    public static void Run()
    {
        // Posiciones fijas en pasillo (no dentro de aulas): frente/parte trasera del piso.
        Configurar("Persona_11", new Vector3(-94.9f, 8.9f, 3.0f));   // Piso 2 (Pasillo_P2)
        Configurar("Persona_21", new Vector3(-94.9f, 13.4f, 3.0f));  // Piso 3 (Pasillo_P3)
        Configurar("Persona_31", new Vector3(-94.9f, 17.9f, 3.0f));  // Piso 4 (Pasillo_P4)
        Debug.Log("[Heridas] Listo. Personas heridas configuradas en posiciones fijas.");
    }

    static void Configurar(string nombre, Vector3 posicionFija)
    {
        var go = GameObject.Find(nombre);
        if (go == null) { Debug.LogWarning("[Heridas] No encontrada: " + nombre); return; }
        var comp = go.GetComponent<PersonaEvacuando>();
        if (comp == null) { Debug.LogWarning("[Heridas] Sin PersonaEvacuando: " + nombre); return; }

        var so = new SerializedObject(comp);
        so.FindProperty("heridaTrasAlarma").boolValue = true;
        so.FindProperty("requiereGuia").boolValue = false; // se activa al rescatar con E
        so.FindProperty("distanciaInteraccion").floatValue = 2.5f;
        so.FindProperty("distanciaGuia").floatValue = 4.0f;
        so.FindProperty("distanciaPerderGuia").floatValue = 7.0f;
        so.FindProperty("distanciaLlegadaPunto").floatValue = 2.5f;
        so.FindProperty("usarPosicionFijaAlHerirse").boolValue = true;
        so.FindProperty("posicionHeridaFija").vector3Value = posicionFija;
        so.ApplyModifiedProperties();
        EditorUtility.SetDirty(comp);
        Debug.Log("[Heridas] Configurada " + nombre + " como herida fija en " + posicionFija);
    }
}
