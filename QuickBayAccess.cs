using BepInEx;

namespace SSTemplate;

// TODO - adjust the plugin guid as needed
[BepInAutoPlugin(id: "io.github.failssafe.sstemplate")]
public partial class SSTemplatePlugin : BaseUnityPlugin
{
    private void Awake()
    {
        // Put your initialization logic here
        Logger.LogInfo($"Plugin {Name} ({Id}) has loaded!");
    }
}
