using OBSStudioControl.Diagnostics;
using OBSStudioControl.OBS;
using OBSStudioControl.Scenes;
using OBSStudioControl.Settings;
using OBSStudioControl.SimHub.Actions;
using OBSStudioControl.SimHub.Properties;
using OBSStudioControl.UI;
using OBSStudioControl.Updates;
using SimHub.Plugins;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;
using OBSStudioControl.Localization;


namespace OBSStudioControl
{
    [PluginName("OBS Studio Control")]
    [PluginDescription("OBS Studio control and monitoring for SimHub")]
    [PluginAuthor("Deivd Arantes")]


    public class Plugin :
        IPlugin,
        IWPFSettingsV2,
        ISettingPlugin
    {
        public PluginManager PluginManager { get; set; }

        public ImageSource PictureIcon =>
            this.ToIcon(
                Properties.Resources.PluginMenuIcon
            );

        public string LeftMenuTitle => null;

        public OBSClient OBSClient { get; private set; }

        public UpdateCheckResult UpdateCheckResult
        {
            get;
            private set;
        }

        public event EventHandler UpdateCheckCompleted;


        private SimHubPropertyHandler propertyHandler;
        private SimHubActionHandler actionHandler;



        public OBSStudioControlSettings Settings
        {
            get;
            private set;
        }

        public SceneSlotManager SceneSlotManager
        {
            get;
            private set;
        }


        public void Init(PluginManager pluginManager)
        {
            PluginManager = pluginManager;

            Settings =
                this.ReadCommonSettings(
                    "OBSStudioControl",
                    () =>
                        new OBSStudioControlSettings()
                );

            Settings.EnsureSceneSlotCount();

            LocalizationManager.SetLanguage(
                Settings.Language
            );

            SceneSlotManager =
                new SceneSlotManager(
                    Settings
                );


            OBSClient = new OBSClient();

            OBSClient.ConnectionChanged +=
                OBSClient_ConnectionChanged;

            OBSClient.SceneListReceived +=
                OBSClient_SceneListReceived;



            propertyHandler =
                new SimHubPropertyHandler(
                    pluginManager,
                    OBSClient,
                    GetType()
                );

            propertyHandler.Initialize();


            actionHandler =
                new SimHubActionHandler(
                    pluginManager,
                    OBSClient,
                    SceneSlotManager,
                    GetType()
                );

            actionHandler.Initialize();

            _ = CheckForUpdatesAsync();

            // TEMPORÁRIO - documentação da API do Simhub
            //ApiScanner.GenerateFullReport();
        }


        public void End(
            PluginManager pluginManager)
        {
            SaveSettings();

            actionHandler?.Dispose();

            propertyHandler?.Dispose();

            if (OBSClient != null)
            {
                OBSClient.ConnectionChanged -=
                    OBSClient_ConnectionChanged;

                OBSClient.SceneListReceived -=
                    OBSClient_SceneListReceived;

                OBSClient.Disconnect();
            }
        }


        public Control GetWPFSettingsControl(
            PluginManager pluginManager)
        {
            return new PluginSettings(this);
        }


        public void SaveSettings()
        {
            this.SaveCommonSettings(
                "OBSStudioControl",
                Settings
            );
        }


        private async Task CheckForUpdatesAsync()
        {
            try
            {
                UpdateCheckResult =
                    await GitHubReleaseChecker.CheckAsync()
                        .ConfigureAwait(false);

                UpdateCheckCompleted?.Invoke(
                    this,
                    EventArgs.Empty
                );
            }
            catch
            {
                // Update checks must never affect plugin startup.
            }
        }


        private void OBSClient_SceneListReceived(
            object sender,
            OBS.Responses.SceneListResponse sceneList)
        {
            if (sceneList?.scenes == null)
            {
                SceneSlotManager.UpdateAvailableScenes(
                    null
                );

                return;
            }

            SceneSlotManager.UpdateAvailableScenes(
                sceneList.scenes
                    .Where(
                        scene =>
                            scene != null
                            && !string.IsNullOrWhiteSpace(
                                scene.sceneName
                            )
                    )
                    .Select(
                        scene =>
                            scene.sceneName
                    )
            );
        }


        private void OBSClient_ConnectionChanged(
            object sender,
            System.EventArgs e)
        {
            if (!OBSClient.Connected)
            {
                SceneSlotManager.ClearAvailableScenes();
            }
        }




    }
}
