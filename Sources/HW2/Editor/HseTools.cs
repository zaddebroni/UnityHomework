using UnityEditor;
using UnityEngine;

public class HseToolsWindow : EditorWindow
{
    public GameObject proto;
    public int count;
    public float gap;

    [MenuItem("HSE/Hse Tool")]
    public static void Perform()
    {
        CreateWindow<HseToolsWindow>();
    }

    public void OnGUI()
    {
        count = EditorGUILayout.IntField("Count", count);
        gap = EditorGUILayout.FloatField("Gap", gap);
        proto = (GameObject)EditorGUILayout.ObjectField("Proto", proto, typeof(GameObject), true);
        
        if (GUILayout.Button("Create"))
        {
            for (int i = 0; i < count; ++i)
            {
                for (int j = 0; j < count; ++j)
                {
                    var p = Vector3.forward * gap * i + Vector3.right * gap * j;
                    // GameObject.Instantiate(proto, p, Quaternion.identity);    
                    var instance = (GameObject)PrefabUtility.InstantiatePrefab(proto);
                    instance.transform.position = p;
                }
                
            }
        }
    }
}
