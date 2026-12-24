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
    private void OnRoomReload(Scene room, LoadSceneMode mode)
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
}
