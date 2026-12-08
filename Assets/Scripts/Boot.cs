using UnityEngine;

public class Boot : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        var go = new GameObject("Boot");
        go.AddComponent<Boot>();
        Application.targetFrameRate = 60;
    }

    void OnGUI()
    {
        var s = new GUIStyle(GUI.skin.label) { fontSize = 48, alignment = TextAnchor.MiddleCenter };
        s.normal.textColor = Color.white;
        GUI.Label(new Rect(0, 0, Screen.width, Screen.height), "THE APOCALIPSE\nUnity funcionando", s);
    }
}
