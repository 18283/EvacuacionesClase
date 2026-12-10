using UnityEditor;
using UnityEngine;

public static class ActualizarPersona8SeguirJugador
{
    [MenuItem("Herramientas/Actualizar Persona 8 Seguir Jugador")]
    public static void Run()
    {
        var go = GameObject.Find("Persona_8");
        if (go == null) { Debug.LogError("[Persona8Guia] No se encontró Persona_8"); return; }
        var comp = go.GetComponent<PersonaEvacuando>();
        if (comp == null) { Debug.LogError("[Persona8Guia] Persona_8 no tiene PersonaEvacuando"); return; }

        var so = new SerializedObject(comp);
        so.FindProperty("requiereGuia").boolValue = true;
        so.FindProperty("distanciaGuia").floatValue = 4.0f;
        so.FindProperty("distanciaPerderGuia").floatValue = 7.0f;
        so.FindProperty("distanciaLlegadaPunto").floatValue = 2.5f;
        so.FindProperty("deambularAntesDeAlarma").boolValue = true;
        so.ApplyModifiedProperties();
        EditorUtility.SetDirty(comp);
        Debug.Log("[Persona8Guia] Persona_8 actualizada: sigue al jugador solo cuando está cerca y se detiene si se aleja.");
    }
}
