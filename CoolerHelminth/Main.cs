using BepInEx;
using RoR2;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine;
using UnityEngine.AddressableAssets;
using RoR2.ContentManagement;

namespace CoolerHelminth
{
  [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
  public class Main : BaseUnityPlugin
  {
    public const string PluginGUID = PluginAuthor + "." + PluginName;
    public const string PluginAuthor = "Nuxlar";
    public const string PluginName = "CoolerHelminth";
    public const string PluginVersion = "1.0.0";

    internal static Main Instance { get; private set; }
    public static string PluginDirectory { get; private set; }

    public void Awake()
    {
      Instance = this;

      Log.Init(Logger);
      LoadAssets();
      On.RoR2.SceneDirector.Start += Deredify;
    }

    private void Deredify(On.RoR2.SceneDirector.orig_Start orig, RoR2.SceneDirector self)
    {
      string sceneName = SceneManager.GetActiveScene().name;
      if (sceneName == "helminthroost")
      {
        GameObject camparticles = GameObject.Find("CAMERA PARTICLES: AshParticles");
        if (camparticles != null) { camparticles.SetActive(false); }
        GameObject ppObject = GameObject.Find("HOLDER: Lighting").transform.Find("Weather, Helminthroost").Find("PP + Amb").gameObject;
        if (ppObject != null)
        {

          SetAmbientLight ambientLight = ppObject.GetComponent<SetAmbientLight>();
          ambientLight.ambientIntensity = 0.35f; // Vanilla 0.3f
          ambientLight.ApplyLighting();
        }
      }
      orig(self);
    }

    private void LoadAssets()
    {
      AssetReferenceT<PostProcessProfile> ppRef = new AssetReferenceT<PostProcessProfile>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC2_helminthroost.ppSceneHelminth_asset);
      AssetAsyncReferenceManager<PostProcessProfile>.LoadAsset(ppRef).Completed += (x) =>
      {
        PostProcessProfile profile = x.Result;
        // Vanilla values for reference:
        // ambientgroundcolor 1.1137 0.8392 0.6196 1
        // fogcolorend 0.3208 0.1234 0.1044 1
        // fogcolormid 0.5176 0.3338 0.2706 0.4471
        // fogcolorstart 0.7453 0.3527 0.2988 0
        // fogintensity 0.588
        // fogone 0.601
        // fogpower 2.27
        // fogzero -0.48
        // skyboxstrength 0.092
        RampFog rf = profile.GetSetting<RampFog>();
        rf.fogColorEnd.value = new Color(0.25f, 0.2f, 0.18f, 1f);
        rf.fogColorMid.value = new Color(0.45f, 0.4f, 0.38f, 0.4471f);
        rf.fogColorStart.value = new Color(0.6f, 0.5f, 0.5f, 0.11f);

        rf.fogIntensity.value = 0.6f;
        rf.fogOne.value = 0.7f;
      };
    }

  }
}
