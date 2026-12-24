using BepInEx;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace QuickBayAccess;

// TODO - adjust the plugin guid as needed
[BepInAutoPlugin(id: "io.github.failssafe.quickbayaccess")]
public partial class QuickBayAccessPlugin : BaseUnityPlugin
{
    private void Awake()
    {
        // Put your initialization logic here
        Logger.LogInfo($"Plugin {Name} ({Id}) has loaded!");
    }
    private void OnRoomLoaded(Scene room, LoadSceneMode mode)
    {
        if (room.name == "Shadow_23")
        {
            RemoveObject(room, "bay_one_way_blocker");
        }
        else if (room.name == "Bay_04")
        {
            RemoveObject(room, "One Way Wall");
        }
    }
    private void RemoveObject(Scene room, string targetName)
    {
        int removed = 0;
        foreach (GameObject root in room.GetRootGameObjects())
        {
            foreach (Transform item in root.GetComponentsInChildren<Transform>(true))
            {
                if (item.name == targetName)
                {
                    Destroy(item.gameObject);
                    removed++;
                }
            }
        }
        Logger.LogInfo($"{room.name}: removed {removed} '{targetName}'");
    }
}
