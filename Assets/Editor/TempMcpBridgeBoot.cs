using UnityEditor;
using UnityEngine;
using MCPForUnity.Editor;
[InitializeOnLoad]
public static class TempMcpBridgeBoot {
    static TempMcpBridgeBoot() {
        EditorApplication.delayCall += () => {
            try { McpCiBoot.StartStdioForCi(); Debug.Log("[TempMcpBridgeBoot] started"); }
            catch (System.Exception e) { Debug.LogError("[TempMcpBridgeBoot] " + e); }
        };
    }
}
