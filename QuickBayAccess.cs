using BepInEx;

namespace QuickBayAccess;

// TODO - adjust the plugin guid as needed
[BepInAutoPlugin(id: "io.github.failssafe.quickbayaccess")]
public partial class QuickBayAccessPlugin : BaseUnityPlugin
{
    private void Awake()
    {
        // Put your initialization logic here
        Logger.LogInfo($"Plugin QuickBayAccess (v0.1) has loaded!");
    }
}
