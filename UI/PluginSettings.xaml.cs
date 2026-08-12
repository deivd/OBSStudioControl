using OBSStudioControl;
using OBSStudioControl.Localization;
using OBSStudioControl.OBS.Events;
using OBSStudioControl.UI.Dialogs;
using OBSStudioControl.Updates;
using SimHub.Plugins;
using System;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace OBSStudioControl.UI
{
    public partial class PluginSettings : UserControl
    {
        private readonly Plugin plugin;
        private readonly Version pluginVersion;
        private bool languageInitializing;

        private string connectionStatusLocalizationKey =
            "Disconnected";

        private string connectButtonLocalizationKey =
            "ConnectOBS";

        private string streamingStatusLocalizationKey =
            "Unknown";

        private string streamButtonLocalizationKey =
            "StartStream";

        private string recordingStatusLocalizationKey =
            "Unknown";

        private string recordingButtonLocalizationKey =
            "StartRecording";

        private string pauseResumeRecordingButtonLocalizationKey =
            "PauseRecording";

        private GridLength lastLogPanelHeight =
            new GridLength(220);

        public PluginSettings(Plugin plugin)
        {
            InitializeComponent();

            this.plugin = plugin;

            plugin.UpdateCheckCompleted +=
                Plugin_UpdateCheckCompleted;

            pluginVersion =
                Assembly.GetExecutingAssembly()
                    .GetName()
                    .Version;

            languageInitializing = true;

            LocalizationManager.LanguageChanged +=
                LocalizationManager_LanguageChanged;

            foreach (ComboBoxItem item in LanguageComboBox.Items)
            {
                if (item.Tag?.ToString() ==
                    plugin.Settings.Language)
                {
                    LanguageComboBox.SelectedItem =
                        item;

                    break;
                }
            }

            if (LanguageComboBox.SelectedItem == null)
            {
                LanguageComboBox.SelectedIndex = 0;
            }

            languageInitializing = false;

            ApplyLocalization();

            LanguageComboBox.SelectionChanged +=
                LanguageComboBox_SelectionChanged;            


            plugin.SceneSlotManager.SceneAvailabilityChanged +=
                SceneSlotManager_SceneAvailabilityChanged;

            UpdateAllSceneSlotTexts();



            ShowLogCheckBox.Checked += ShowLogCheckBox_Checked;
            ShowLogCheckBox.Unchecked += ShowLogCheckBox_Unchecked;

            plugin.OBSClient.LogReceived += OBSLogReceived;
            plugin.OBSClient.SceneListReceived += OBSSceneListReceived;
            plugin.OBSClient.CurrentProgramSceneChanged += OBSCurrentProgramSceneChanged;
            plugin.OBSClient.StreamStatusReceived += OBSStreamStatusReceived;
            plugin.OBSClient.StreamStateChanged += OBSStreamStateChanged;
            plugin.OBSClient.StatsReceived += OBSStatsReceived;
            plugin.OBSClient.ConnectionChanged += OBSConnectionChanged;
            plugin.OBSClient.RecordingStatusReceived += OBSRecordingStatusReceived;
            plugin.OBSClient.RecordingStateChanged += OBSRecordingStateChanged;



        }

        private void LanguageComboBox_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (languageInitializing)
            {
                return;
            }

            if (!(LanguageComboBox.SelectedItem
                is ComboBoxItem selectedItem))
            {
                return;
            }

            string language =
                selectedItem.Tag?.ToString();

            if (string.IsNullOrWhiteSpace(language))
            {
                return;
            }

            plugin.Settings.Language =
                language;

            plugin.SaveSettings();

            LocalizationManager.SetLanguage(
                language
            );
        }

        private void LocalizationManager_LanguageChanged(
    object sender,
    EventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                ApplyLocalization();
            });
        }


        private void ApplyLocalization()
        {
            string versionNumber =
                $"{pluginVersion.Major}.{pluginVersion.Minor}.{pluginVersion.Build}";

            HeaderProductNameText.Text =
                LocalizationManager.Get(
                    "PluginName"
                );

            HeaderSubtitleText.Text =
                LocalizationManager.Get(
                    "ProductSubtitle"
                );

            HeaderVersionText.Text =
                $"v{versionNumber}";

            ControlTab.Header =
                LocalizationManager.Get(
                    "Control"
                );

            MonitoringTab.Header =
                LocalizationManager.Get(
                    "Monitoring"
                );

            OptionsTab.Header =
                LocalizationManager.Get(
                    "Options"
                );

            AboutTab.Header =
                LocalizationManager.Get(
                    "About"
                );

            OBSConnectionTitleText.Text =
                LocalizationManager.Get(
                    "OBSConnection"
                );

            AddressLabelText.Text =
                LocalizationManager.Get(
                    "Address"
                );

            PortLabelText.Text =
                LocalizationManager.Get(
                    "Port"
                );

            PasswordLabelText.Text =
                LocalizationManager.Get(
                    "Password"
                );

            ConnectionStatusLabelText.Text =
                LocalizationManager.Get(
                    "Status"
                );

            ScenesTitleText.Text =
                LocalizationManager.Get(
                    "Scenes"
                );

            ChangeSceneButton.Content =
                LocalizationManager.Get(
                    "ChangeScene"
                );

            StreamingTitleText.Text =
                LocalizationManager.Get(
                    "StreamingSection"
                );

            StreamingStatusLabelText.Text =
                LocalizationManager.Get(
                    "Status"
                );

            StreamingTimeLabelText.Text =
                LocalizationManager.Get(
                    "Time"
                );

            DroppedFramesLabelText.Text =
                LocalizationManager.Get(
                    "DroppedFrames"
                );

            RecordingTitleText.Text =
                LocalizationManager.Get(
                    "RecordingSection"
                );

            RecordingStatusLabelText.Text =
                LocalizationManager.Get(
                    "Status"
                );

            RecordingTimeLabelText.Text =
                LocalizationManager.Get(
                    "Time"
                );

            OutputFileLabelText.Text =
                LocalizationManager.Get(
                    "OutputFile"
                );

            SetConnectionStatusText(
                connectionStatusLocalizationKey
            );

            SetConnectButtonText(
                connectButtonLocalizationKey
            );

            SetStreamingStatusText(
                streamingStatusLocalizationKey
            );

            SetStreamButtonText(
                streamButtonLocalizationKey
            );

            SetRecordingStatusText(
                recordingStatusLocalizationKey
            );

            SetRecordingButtonText(
                recordingButtonLocalizationKey
            );

            SetPauseResumeRecordingButtonText(
                pauseResumeRecordingButtonLocalizationKey
            );

            PerformanceMonitoringTitleText.Text =
                LocalizationManager.Get(
                    "PerformanceMonitoring"
                );

            EnableMonitoringCheckBox.Content =
                LocalizationManager.Get(
                    "EnableMonitoring"
                );

            UpdateIntervalLabelText.Text =
                LocalizationManager.Get(
                    "UpdateInterval"
                );

            OBSPerformanceTitleText.Text =
                LocalizationManager.Get(
                    "OBSPerformance"
                );

            CpuUsageLabelText.Text =
                LocalizationManager.Get(
                    "CPUUsage"
                );

            MemoryUsageLabelText.Text =
                LocalizationManager.Get(
                    "MemoryUsage"
                );

            AvailableDiskSpaceLabelText.Text =
                LocalizationManager.Get(
                    "AvailableDiskSpace"
                );

            ActiveFpsLabelText.Text =
                LocalizationManager.Get(
                    "ActiveFPS"
                );

            RenderTimeLabelText.Text =
                LocalizationManager.Get(
                    "AverageFrameRenderTime"
                );

            RenderFramesLabelText.Text =
                LocalizationManager.Get(
                    "RenderedFrames"
                );

            RenderSkippedFramesLabelText.Text =
                LocalizationManager.Get(
                    "RenderSkippedFrames"
                );

            OutputFramesLabelText.Text =
                LocalizationManager.Get(
                    "OutputFrames"
                );

            OutputSkippedFramesLabelText.Text =
                LocalizationManager.Get(
                    "OutputSkippedFrames"
                );

            if (EnableMonitoringCheckBox.IsChecked != true)
            {
                ResetMonitoringValues();
            }

            GeneralTitleText.Text =
                LocalizationManager.Get(
                    "General"
                );

            LanguageLabelText.Text =
                LocalizationManager.Get(
                    "Language"
                );

            EnglishLanguageItem.Content =
                LocalizationManager.Get(
                    "EnglishLanguage"
                );

            PortugueseLanguageItem.Content =
                LocalizationManager.Get(
                    "PortugueseBrazil"
                );

            SpanishLanguageItem.Content =
                LocalizationManager.Get(
                    "SpanishLanguage"
                );

            OBSControlsTitleText.Text =
                LocalizationManager.Get(
                    "OBSControls"
                );

            SceneControlsTitleText.Text =
                LocalizationManager.Get(
                    "SceneControls"
                );

            ApplySceneSlotLocalization();

            ApplyControlsEditorLocalization(
                this
            );

            AboutProductNameText.Text =
                LocalizationManager.Get(
                    "PluginName"
                );

            VersionText.Text =
                LocalizationManager.Get(
                    "VersionFormat",
                    versionNumber
                );

            AboutTitleText.Text =
                LocalizationManager.Get(
                    "About"
                );

            IntegrationDescriptionText.Text =
                LocalizationManager.Get(
                    "IntegrationDescription"
                );

            Version1FeaturesTitleText.Text =
                LocalizationManager.Get(
                    "Version1Features"
                );

            Version1FeaturesDescriptionText.Text =
                LocalizationManager.Get(
                    "Version1FeaturesDescription"
                );

            ShowLogCheckBox.Content =
                LocalizationManager.Get(
                    "ShowLog"
                );

            ClearLogButton.Content =
                LocalizationManager.Get(
                    "ClearLog"
                );

            LogTitleText.Text =
                LocalizationManager.Get(
                    "OBSLog"
                );

            UpdateAllSceneSlotTexts();

            UpdateUpdateUI();
        }


        private void Plugin_UpdateCheckCompleted(
            object sender,
            EventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                UpdateUpdateUI();
            });
        }


        private void UpdateUpdateUI()
        {
            UpdateCheckResult result =
                plugin.UpdateCheckResult;

            HeaderUpdateLinkText.Visibility =
                Visibility.Collapsed;

            AboutUpdateLinkText.Visibility =
                Visibility.Collapsed;

            AboutUpdateStatusText.Visibility =
                Visibility.Visible;

            if (result == null)
            {
                AboutUpdateStatusText.Text =
                    LocalizationManager.Get(
                        "CheckingForUpdates"
                    );

                return;
            }

            if (!result.CheckSucceeded)
            {
                AboutUpdateStatusText.Text =
                    LocalizationManager.Get(
                        "UpdateCheckUnavailable"
                    );

                return;
            }

            if (!result.UpdateAvailable)
            {
                AboutUpdateStatusText.Text =
                    LocalizationManager.Get(
                        "UpToDate"
                    );

                return;
            }

            string latestVersion =
                string.IsNullOrWhiteSpace(
                    result.TagName
                )
                ? FormatVersion(
                    result.LatestVersion
                )
                : result.TagName;

            HeaderUpdateVersionRun.Text =
                LocalizationManager.Get(
                    "UpdateAvailableHeaderFormat",
                    latestVersion
                );

            AboutUpdateVersionRun.Text =
                LocalizationManager.Get(
                    "UpdateAvailableAboutFormat",
                    latestVersion
                );

            HeaderUpdateLinkText.Visibility =
                Visibility.Visible;

            AboutUpdateStatusText.Visibility =
                Visibility.Collapsed;

            AboutUpdateLinkText.Visibility =
                Visibility.Visible;
        }


        private void UpdateLink_Click(
            object sender,
            RoutedEventArgs e)
        {
            UpdateCheckResult result =
                plugin.UpdateCheckResult;

            if (result == null ||
                !result.UpdateAvailable)
            {
                return;
            }

            UpdateDialog dialog =
                new UpdateDialog(
                    result
                );

            dialog.Owner =
                Window.GetWindow(this);

            dialog.ShowDialog();
        }


        private static string FormatVersion(
            Version version)
        {
            if (version == null)
            {
                return "--";
            }

            return
                $"v{version.Major}.{version.Minor}.{version.Build}";
        }


        private void ApplySceneSlotLocalization()
        {
            Scene1LabelText.Text =
                LocalizationManager.Get(
                    "SceneSlot",
                    1
                );

            Scene2LabelText.Text =
                LocalizationManager.Get(
                    "SceneSlot",
                    2
                );

            Scene3LabelText.Text =
                LocalizationManager.Get(
                    "SceneSlot",
                    3
                );

            Scene4LabelText.Text =
                LocalizationManager.Get(
                    "SceneSlot",
                    4
                );

            Scene5LabelText.Text =
                LocalizationManager.Get(
                    "SceneSlot",
                    5
                );

            Scene6LabelText.Text =
                LocalizationManager.Get(
                    "SceneSlot",
                    6
                );

            Scene7LabelText.Text =
                LocalizationManager.Get(
                    "SceneSlot",
                    7
                );

            Scene8LabelText.Text =
                LocalizationManager.Get(
                    "SceneSlot",
                    8
                );

        }


        private void ApplyControlsEditorLocalization(
            DependencyObject parent)
        {
            foreach (object childObject
                in LogicalTreeHelper.GetChildren(parent))
            {
                if (!(childObject
                    is DependencyObject child))
                {
                    continue;
                }

                PropertyInfo actionNameProperty =
                    child.GetType().GetProperty(
                        "ActionName"
                    );

                PropertyInfo friendlyNameProperty =
                    child.GetType().GetProperty(
                        "FriendlyName"
                    );

                if (actionNameProperty != null &&
                    friendlyNameProperty != null &&
                    friendlyNameProperty.CanWrite)
                {
                    string actionName =
                        actionNameProperty.GetValue(
                            child
                        ) as string;

                    string friendlyName =
                        GetLocalizedActionName(
                            actionName
                        );

                    if (!string.IsNullOrEmpty(
                        friendlyName))
                    {
                        friendlyNameProperty.SetValue(
                            child,
                            friendlyName
                        );
                    }
                }

                ApplyControlsEditorLocalization(
                    child
                );
            }
        }


        private string GetLocalizedActionName(
            string actionName)
        {
            switch (actionName)
            {
                case "Plugin.OBSStudioControl.Recording.Toggle":
                    return LocalizationManager.Get(
                        "RecordingToggle"
                    );

                case "Plugin.OBSStudioControl.Recording.PauseResume":
                    return LocalizationManager.Get(
                        "PauseResumeRecording"
                    );

                case "Plugin.OBSStudioControl.Streaming.Toggle":
                    return LocalizationManager.Get(
                        "StreamingToggle"
                    );

                case "Plugin.OBSStudioControl.Scene.Previous":
                    return LocalizationManager.Get(
                        "PreviousScene"
                    );

                case "Plugin.OBSStudioControl.Scene.Next":
                    return LocalizationManager.Get(
                        "NextScene"
                    );
            }

            return null;
        }


        private void SetConnectionStatusText(
            string localizationKey)
        {
            connectionStatusLocalizationKey =
                localizationKey;

            StatusText.Text =
                LocalizationManager.Get(
                    localizationKey
                );
        }


        private void SetConnectButtonText(
            string localizationKey)
        {
            connectButtonLocalizationKey =
                localizationKey;

            ConnectButton.Content =
                LocalizationManager.Get(
                    localizationKey
                );
        }


        private void SetStreamingStatusText(
            string localizationKey)
        {
            streamingStatusLocalizationKey =
                localizationKey;

            StreamingStatusText.Text =
                LocalizationManager.Get(
                    localizationKey
                );
        }


        private void SetStreamButtonText(
            string localizationKey)
        {
            streamButtonLocalizationKey =
                localizationKey;

            StreamButton.Content =
                LocalizationManager.Get(
                    localizationKey
                );
        }


        private void SetRecordingStatusText(
            string localizationKey)
        {
            recordingStatusLocalizationKey =
                localizationKey;

            RecordingStatusText.Text =
                LocalizationManager.Get(
                    localizationKey
                );
        }


        private void SetRecordingButtonText(
            string localizationKey)
        {
            recordingButtonLocalizationKey =
                localizationKey;

            RecordingButton.Content =
                LocalizationManager.Get(
                    localizationKey
                );
        }


        private void SetPauseResumeRecordingButtonText(
            string localizationKey)
        {
            pauseResumeRecordingButtonLocalizationKey =
                localizationKey;

            PauseResumeRecordingButton.Content =
                LocalizationManager.Get(
                    localizationKey
                );
        }

        private void Connect_Click(
            object sender,
            System.Windows.RoutedEventArgs e)
        {
            if (plugin.OBSClient.Connected)
            {
                plugin.OBSClient.Disconnect();
                return;
            }

            if (!int.TryParse(
                PortTextBox.Text,
                out int port))
            {
                SetConnectionStatusText(
                    "InvalidPort"
                );

                return;
            }

            plugin.OBSClient.Connect(
                HostTextBox.Text,
                port,
                PasswordBox.Password
            );
        }


        private void ChangeScene_Click(
            object sender,
            System.Windows.RoutedEventArgs e)
        {
            if (ScenesComboBox.SelectedItem == null)
                return;

            string sceneName =
                ScenesComboBox.SelectedItem.ToString();

            plugin.OBSClient.SetCurrentProgramScene(
                sceneName
            );
        }


        private void StreamButton_Click(
            object sender,
            System.Windows.RoutedEventArgs e)
        {
            if (streamButtonLocalizationKey == "StopStream")
            {
                plugin.OBSClient.StopStream();
            }
            else
            {
                plugin.OBSClient.StartStream();
            }
        }



        private void OBSLogReceived(object sender, string message)
        {
            Dispatcher.Invoke(() =>
            {
                LogTextBox.AppendText(
                    message + "\r\n"
                );

                LogTextBox.ScrollToEnd();
            });
        }


        private void OBSSceneListReceived(
            object sender,
            OBS.Responses.SceneListResponse sceneList)
        {
            Dispatcher.Invoke(() =>
            {
                ScenesComboBox.Items.Clear();

                if (sceneList?.scenes == null)
                    return;

                foreach (var scene in sceneList.scenes)
                {
                    ScenesComboBox.Items.Add(
                        scene.sceneName
                    );
                }

                ScenesComboBox.IsEnabled =
                    ScenesComboBox.Items.Count > 0;

                ChangeSceneButton.IsEnabled =
                    ScenesComboBox.Items.Count > 0;

                if (!string.IsNullOrEmpty(
                    sceneList.currentProgramSceneName))
                {
                    ScenesComboBox.SelectedItem =
                        sceneList.currentProgramSceneName;
                }
            });
        }


        private void OBSCurrentProgramSceneChanged(
            object sender,
            string sceneName)
        {
            Dispatcher.Invoke(() =>
            {
                if (string.IsNullOrEmpty(sceneName))
                    return;

                ScenesComboBox.SelectedItem = sceneName;
            });
        }


        private void OBSStreamStatusReceived(
            object sender,
            OBS.Responses.StreamStatusResponse streamStatus)
        {
            Dispatcher.Invoke(() =>
            {
                if (streamStatus.outputReconnecting)
                {
                    SetStreamingStatusText(
                        "Reconnecting"
                    );

                    SetStreamButtonText(
                        "Reconnecting"
                    );

                    StreamButton.IsEnabled =
                        false;
                }
                else if (streamStatus.outputActive)
                {
                    SetStreamingStatusText(
                        "Streaming"
                    );

                    SetStreamButtonText(
                        "StopStream"
                    );

                    StreamButton.IsEnabled =
                        true;
                }
                else
                {
                    SetStreamingStatusText(
                        "Stopped"
                    );

                    SetStreamButtonText(
                        "StartStream"
                    );

                    StreamButton.IsEnabled =
                        plugin.OBSClient.Connected;
                }

                SetStatusColor(
                    StreamingStatusText,
                    streamingStatusLocalizationKey
                );

                StreamingTimeText.Text =
                    streamStatus.outputTimecode;

                StreamingFramesText.Text =
                    streamStatus.outputSkippedFrames.ToString();
            });
        }


        private void OBSStreamStateChanged(
            object sender,
            string outputState)
        {
            Dispatcher.Invoke(() =>
            {
                switch (outputState)
                {
                    case StreamStates.Starting:
                        SetStreamingStatusText(
                            "Starting"
                        );

                        SetStreamButtonText(
                            "Starting"
                        );

                        StreamButton.IsEnabled =
                            false;
                        break;


                    case StreamStates.Started:
                        SetStreamingStatusText(
                            "Streaming"
                        );

                        SetStreamButtonText(
                            "StopStream"
                        );

                        StreamButton.IsEnabled =
                            true;
                        break;


                    case StreamStates.Stopping:
                        SetStreamingStatusText(
                            "Stopping"
                        );

                        SetStreamButtonText(
                            "Stopping"
                        );

                        StreamButton.IsEnabled =
                            false;
                        break;


                    case StreamStates.Stopped:
                        SetStreamingStatusText(
                            "Stopped"
                        );

                        SetStreamButtonText(
                            "StartStream"
                        );

                        StreamButton.IsEnabled =
                            plugin.OBSClient.Connected;
                        break;


                    case StreamStates.Reconnecting:
                        SetStreamingStatusText(
                            "Reconnecting"
                        );

                        SetStreamButtonText(
                            "Reconnecting"
                        );

                        StreamButton.IsEnabled =
                            false;
                        break;


                    case StreamStates.Reconnected:
                        SetStreamingStatusText(
                            "Streaming"
                        );

                        SetStreamButtonText(
                            "StopStream"
                        );

                        StreamButton.IsEnabled =
                            true;
                        break;
                }

                SetStatusColor(
                    StreamingStatusText,
                    streamingStatusLocalizationKey
                );
            });
        }


        private int GetSelectedMonitoringInterval()
        {
            if (MonitoringIntervalComboBox.SelectedItem
                is ComboBoxItem item &&
                int.TryParse(item.Tag?.ToString(), out int interval))
            {
                return interval;
            }

            return 1000;
        }

        private void EnableMonitoringCheckBox_Checked(
            object sender,
            System.Windows.RoutedEventArgs e)
        {
            MonitoringIntervalComboBox.IsEnabled = true;

            int interval =
                GetSelectedMonitoringInterval();

            plugin.OBSClient.EnableStatsMonitoring(
                interval
            );
        }


        private void EnableMonitoringCheckBox_Unchecked(
            object sender,
            System.Windows.RoutedEventArgs e)
        {
            plugin.OBSClient.DisableStatsMonitoring();

            MonitoringIntervalComboBox.IsEnabled = false;

            ResetMonitoringValues();
        }


        private void ResetMonitoringValues()
        {
            CpuUsageText.Text =
                LocalizationManager.Get(
                    "MetricUnavailable",
                    LocalizationManager.Get(
                        "CPUUsage"
                    )
                );

            MemoryUsageText.Text =
                LocalizationManager.Get(
                    "MetricUnavailable",
                    LocalizationManager.Get(
                        "MemoryUsage"
                    )
                );

            AvailableDiskSpaceText.Text =
                LocalizationManager.Get(
                    "MetricUnavailable",
                    LocalizationManager.Get(
                        "AvailableDiskSpace"
                    )
                );

            ActiveFpsText.Text =
                LocalizationManager.Get(
                    "MetricUnavailable",
                    LocalizationManager.Get(
                        "ActiveFPS"
                    )
                );

            RenderTimeText.Text =
                LocalizationManager.Get(
                    "MetricUnavailable",
                    LocalizationManager.Get(
                        "AverageFrameRenderTime"
                    )
                );

            RenderFramesText.Text =
                LocalizationManager.Get(
                    "MetricUnavailable",
                    LocalizationManager.Get(
                        "RenderedFrames"
                    )
                );

            RenderSkippedFramesText.Text =
                LocalizationManager.Get(
                    "MetricUnavailable",
                    LocalizationManager.Get(
                        "RenderSkippedFrames"
                    )
                );

            OutputFramesText.Text =
                LocalizationManager.Get(
                    "MetricUnavailable",
                    LocalizationManager.Get(
                        "OutputFrames"
                    )
                );

            OutputSkippedFramesText.Text =
                LocalizationManager.Get(
                    "MetricUnavailable",
                    LocalizationManager.Get(
                        "OutputSkippedFrames"
                    )
                );
        }


        private void MonitoringIntervalComboBox_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (EnableMonitoringCheckBox.IsChecked != true)
                return;

            int interval =
                GetSelectedMonitoringInterval();

            plugin.OBSClient.EnableStatsMonitoring(
                interval
            );
        }



        private void OBSStatsReceived(
            object sender,
            OBS.Responses.StatsResponse stats)
        {
            Dispatcher.Invoke(() =>
            {
                CpuUsageText.Text =
                    $"{stats.cpuUsage:F2} %";

                MemoryUsageText.Text =
                    $"{stats.memoryUsage:F2} MB";

                AvailableDiskSpaceText.Text =
                    $"{stats.availableDiskSpace:F2} MB";

                ActiveFpsText.Text =
                    $"{stats.activeFps:F2}";

                RenderTimeText.Text =
                    $"{stats.averageFrameRenderTime:F2} ms";

                RenderFramesText.Text =
                    $"{stats.renderTotalFrames}";

                RenderSkippedFramesText.Text =
                    $"{stats.renderSkippedFrames}";

                OutputFramesText.Text =
                    $"{stats.outputTotalFrames}";

                OutputSkippedFramesText.Text =
                    $"{stats.outputSkippedFrames}";
            });
        }

        private void UpdateConnectionUI()
        {
            bool connected =
                plugin.OBSClient.Connected;

            SetConnectionStatusText(
                connected
                ? "Connected"
                : "Disconnected"
            );

            SetStatusColor(
                StatusText,
                connectionStatusLocalizationKey
            );

            SetConnectButtonText(
                connected
                ? "DisconnectOBS"
                : "ConnectOBS"
            );

            HostTextBox.IsEnabled =
                !connected;

            PortTextBox.IsEnabled =
                !connected;

            PasswordBox.IsEnabled =
                !connected;

            ScenesComboBox.IsEnabled =
                connected;

            ChangeSceneButton.IsEnabled =
                connected &&
                ScenesComboBox.Items.Count > 0;

            if (!connected)
            {
                // Scene
                ScenesComboBox.SelectedItem = null;


                // Streaming
                SetStreamButtonText(
                    "StartStream"
                );

                StreamButton.IsEnabled =
                    false;

                SetStreamingStatusText(
                    "Unknown"
                );

                StreamingTimeText.Text =
                    "00:00:00";

                StreamingFramesText.Text =
                    "0";


                // Recording
                SetRecordingButtonText(
                    "StartRecording"
                );

                RecordingButton.IsEnabled =
                    false;

                SetPauseResumeRecordingButtonText(
                    "PauseRecording"
                );

                PauseResumeRecordingButton.IsEnabled =
                    false;

                SetRecordingStatusText(
                    "Unknown"
                );

                RecordingTimeText.Text =
                    "00:00:00";

                RecordingFileText.Text =
                    "--";
            }
        }


        private void OBSConnectionChanged(
            object sender,
            EventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                UpdateConnectionUI();
            });
        }


        private void OBSRecordingStatusReceived(
            object sender,
            OBS.Responses.RecordingStatusResponse recordingStatus)
        {
            Dispatcher.Invoke(() =>
            {
                if (recordingStatus.outputPaused)
                {
                    SetRecordingStatusText(
                        "Paused"
                    );
                }
                else
                {
                    SetRecordingStatusText(
                        recordingStatus.outputActive
                        ? "Recording"
                        : "Stopped"
                    );
                }

                SetStatusColor(
                    RecordingStatusText,
                    recordingStatusLocalizationKey
                );

                RecordingTimeText.Text =
                    recordingStatus.outputTimecode;


                if (recordingStatus.outputActive)
                {
                    SetRecordingButtonText(
                        "StopRecording"
                    );

                    RecordingButton.IsEnabled =
                        true;
                }
                else
                {
                    SetRecordingButtonText(
                        "StartRecording"
                    );

                    RecordingButton.IsEnabled =
                        true;
                }

                if (recordingStatus.outputActive)
                {
                    PauseResumeRecordingButton.IsEnabled =
                        true;

                    SetPauseResumeRecordingButtonText(
                        recordingStatus.outputPaused
                        ? "ResumeRecording"
                        : "PauseRecording"
                    );
                }
                else
                {
                    PauseResumeRecordingButton.IsEnabled =
                        false;

                    SetPauseResumeRecordingButtonText(
                        "PauseRecording"
                    );
                }
            });
        }


        private void OBSRecordingStateChanged(
            object sender,
            OBS.Events.RecordingStateChangedEvent recordingEvent)
        {
            Dispatcher.Invoke(() =>
            {
                switch (recordingEvent.outputState)
                {
                    case OBS.Events.RecordingStates.Starting:
                        SetRecordingStatusText(
                            "Starting"
                        );

                        SetRecordingButtonText(
                            "Starting"
                        );

                        RecordingButton.IsEnabled =
                            false;

                        PauseResumeRecordingButton.IsEnabled =
                            false;
                        break;


                    case OBS.Events.RecordingStates.Started:
                        SetRecordingStatusText(
                            "Recording"
                        );

                        SetRecordingButtonText(
                            "StopRecording"
                        );

                        RecordingButton.IsEnabled =
                            true;

                        SetPauseResumeRecordingButtonText(
                            "PauseRecording"
                        );

                        PauseResumeRecordingButton.IsEnabled =
                            true;
                        break;


                    case OBS.Events.RecordingStates.Paused:
                        SetRecordingStatusText(
                            "Paused"
                        );

                        SetRecordingButtonText(
                            "StopRecording"
                        );

                        RecordingButton.IsEnabled =
                            true;

                        SetPauseResumeRecordingButtonText(
                            "ResumeRecording"
                        );

                        PauseResumeRecordingButton.IsEnabled =
                            true;
                        break;


                    case OBS.Events.RecordingStates.Resumed:
                        SetRecordingStatusText(
                            "Recording"
                        );

                        SetRecordingButtonText(
                            "StopRecording"
                        );

                        RecordingButton.IsEnabled =
                            true;

                        SetPauseResumeRecordingButtonText(
                            "PauseRecording"
                        );

                        PauseResumeRecordingButton.IsEnabled =
                            true;
                        break;


                    case OBS.Events.RecordingStates.Stopping:
                        SetRecordingStatusText(
                            "Stopping"
                        );

                        SetRecordingButtonText(
                            "Stopping"
                        );

                        RecordingButton.IsEnabled =
                            false;

                        PauseResumeRecordingButton.IsEnabled =
                            false;
                        break;


                    case OBS.Events.RecordingStates.Stopped:
                        SetRecordingStatusText(
                            "Stopped"
                        );

                        SetRecordingButtonText(
                            "StartRecording"
                        );

                        RecordingButton.IsEnabled =
                            true;

                        SetPauseResumeRecordingButtonText(
                            "PauseRecording"
                        );

                        PauseResumeRecordingButton.IsEnabled =
                            false;
                        break;
                }

                SetStatusColor(
                    RecordingStatusText,
                    recordingStatusLocalizationKey
                );

                if (!string.IsNullOrEmpty(
                    recordingEvent.outputPath))
                {
                    RecordingFileText.Text =
                        recordingEvent.outputPath;
                }
            });
        }


        private void RecordingButton_Click(
            object sender,
            System.Windows.RoutedEventArgs e)
        {
            if (recordingButtonLocalizationKey == "StopRecording")
            {
                plugin.OBSClient.StopRecord();
            }
            else
            {
                plugin.OBSClient.StartRecord();
            }

        }

        private void PauseResumeRecordingButton_Click(
            object sender,
            System.Windows.RoutedEventArgs e)
        {
            if (pauseResumeRecordingButtonLocalizationKey == "ResumeRecording")
            {
                plugin.OBSClient.ResumeRecord();
            }
            else
            {
                plugin.OBSClient.PauseRecord();
            }
        }

        private void ShowLogCheckBox_Checked(
            object sender,
            RoutedEventArgs e)
        {
            LogTitleText.Visibility =
                Visibility.Visible;

            LogContainer.Visibility =
                Visibility.Visible;

            LogGridSplitter.Visibility =
                Visibility.Visible;

            LogPanelRow.Height =
                lastLogPanelHeight;

            ClearLogButton.IsEnabled =
                true;
        }


        private void ShowLogCheckBox_Unchecked(
            object sender,
            RoutedEventArgs e)
        {
            if (LogPanelRow.Height.Value > 60)
            {
                lastLogPanelHeight =
                    LogPanelRow.Height;
            }

            LogTitleText.Visibility =
                Visibility.Collapsed;

            LogContainer.Visibility =
                Visibility.Collapsed;

            LogGridSplitter.Visibility =
                Visibility.Collapsed;

            LogPanelRow.Height =
                new GridLength(45);

            ClearLogButton.IsEnabled =
                false;
        }

        private void ClearLogButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            LogTextBox.Clear();
        }


        private void SetStatusColor(
            TextBlock textBlock,
            string state)
        {
            switch (state)
            {
                case "Connected":
                case "Streaming":
                case "Recording":
                    textBlock.Foreground =
                        System.Windows.Media.Brushes.LimeGreen;
                    break;

                case "Starting":
                case "Stopping":
                case "Reconnecting":
                case "Paused":
                    textBlock.Foreground =
                        System.Windows.Media.Brushes.Goldenrod;
                    break;

                case "Disconnected":
                case "Stopped":
                case "Unknown":
                default:
                    textBlock.Foreground =
                        System.Windows.Media.Brushes.Gray;
                    break;
            }
        }


        private void SceneName_MouseLeftButtonDown(
            object sender,
            MouseButtonEventArgs e)
        {
            if (e.ClickCount != 2)
            {
                return;
            }

            if (!plugin.OBSClient.Connected ||
                !plugin.SceneSlotManager.SceneListLoaded)
            {
                MessageBox.Show(
                    LocalizationManager.Get(
                        "SceneListUnavailableMessage"
                    ),
                    LocalizationManager.Get(
                        "PluginName"
                    ),
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                );

                return;
            }


            if (!(sender is TextBlock sceneText))
            {
                return;
            }

            if (!int.TryParse(
                sceneText.Tag?.ToString(),
                out int slot))
            {
                return;
            }


            var scenes =
                plugin.SceneSlotManager
                    .GetAvailableScenes()
                    .Select(sceneName =>
                {
                    int assignedSlot =
                        plugin.SceneSlotManager
                            .GetAssignedSlot(
                                sceneName
                            );

                    bool available =
                        assignedSlot == 0 ||
                        assignedSlot == slot;

                    return new ScenePickerItem
                    {
                        SceneName =
                            sceneName,

                        IsAvailable =
                            available,

                        StatusText =
                            !available
                            ? LocalizationManager.Get(
                                "AssignedToScene",
                                assignedSlot
                            )
                            : ""
                    };
                })
                .ToList();


            string currentScene =
                plugin.SceneSlotManager.GetScene(
                    slot
                );


            ScenePickerDialog dialog =
                new ScenePickerDialog(
                    scenes,
                    currentScene
                );

            dialog.Owner =
                Window.GetWindow(this);


            bool? result =
                dialog.ShowDialog();


            if (result == true)
            {
                if (dialog.ClearRequested)
                {
                    plugin.SceneSlotManager.ClearScene(
                        slot
                    );

                    plugin.SaveSettings();

                    UpdateSceneSlotText(
                        slot,
                        sceneText
                    );

                    return;
                }


                bool assigned =
                    plugin.SceneSlotManager.TrySetScene(
                        slot,
                        dialog.SelectedScene
                    );


                if (!assigned)
                {
                    MessageBox.Show(
                        LocalizationManager.Get(
                            "SceneAlreadyAssignedMessage"
                        ),
                        LocalizationManager.Get(
                            "PluginName"
                        ),
                        MessageBoxButton.OK,
                        MessageBoxImage.Information
                    );

                    return;
                }


                plugin.SaveSettings();

                UpdateSceneSlotText(
                    slot,
                    sceneText
                );
            }
        }


        private void UpdateSceneSlotText(
            int slot,
            TextBlock textBlock)
        {
            string sceneName =
                plugin.SceneSlotManager.GetScene(
                    slot
                );


            // =========================================================
            // NO SCENE CONFIGURED
            // =========================================================

            if (string.IsNullOrWhiteSpace(
                sceneName))
            {
                textBlock.Text =
                    LocalizationManager.Get(
                        "DoubleClickSelectScene"
                    );

                textBlock.ToolTip =
                    LocalizationManager.Get(
                        "DoubleClickSelectScene"
                    );

                textBlock.Opacity =
                    0.60;

                textBlock.FontStyle =
                    FontStyles.Italic;

                return;
            }


            // =========================================================
            // SCENE LIST NOT LOADED YET
            // =========================================================

            if (!plugin.SceneSlotManager.SceneListLoaded)
            {
                textBlock.Text =
                    sceneName;

                textBlock.ToolTip =
                    LocalizationManager.Get(
                        "DoubleClickChangeScene"
                    );

                textBlock.Opacity =
                    1.0;

                textBlock.FontStyle =
                    FontStyles.Normal;

                return;
            }


            // =========================================================
            // SCENE NOT AVAILABLE
            // =========================================================

            if (!plugin.SceneSlotManager
                .IsSceneAvailable(slot))
            {
                textBlock.Text =
                    LocalizationManager.Get(
                        "SceneUnavailableFormat",
                        sceneName
                    );

                textBlock.ToolTip =
                    LocalizationManager.Get(
                        "SceneNotFoundTooltip"
                    );

                textBlock.Opacity =
                    0.65;

                textBlock.FontStyle =
                    FontStyles.Normal;

                return;
            }


            // =========================================================
            // VALID SCENE
            // =========================================================

            textBlock.Text =
                sceneName;

            textBlock.ToolTip =
                LocalizationManager.Get(
                    "DoubleClickChangeScene"
                );

            textBlock.Opacity =
                1.0;

            textBlock.FontStyle =
                FontStyles.Normal;
        }



        private void SceneSlotManager_SceneAvailabilityChanged(
            object sender,
            EventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                UpdateAllSceneSlotTexts();
            });
        }


        private void UpdateAllSceneSlotTexts()
        {
            UpdateSceneSlotText(
                1,
                Scene1NameText
            );

            UpdateSceneSlotText(
                2,
                Scene2NameText
            );

            UpdateSceneSlotText(
                3,
                Scene3NameText
            );

            UpdateSceneSlotText(
                4,
                Scene4NameText
            );

            UpdateSceneSlotText(
                5,
                Scene5NameText
            );

            UpdateSceneSlotText(
                6,
                Scene6NameText
            );

            UpdateSceneSlotText(
                7,
                Scene7NameText
            );

            UpdateSceneSlotText(
                8,
                Scene8NameText
            );
        }

       
    }
}
