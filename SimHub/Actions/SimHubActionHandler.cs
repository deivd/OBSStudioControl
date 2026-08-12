using OBSStudioControl.OBS;
using OBSStudioControl.OBS.Events;
using OBSStudioControl.OBS.Responses;
using SimHub.Plugins;
using System;
using OBSStudioControl.Scenes;

namespace OBSStudioControl.SimHub.Actions
{
    public class SimHubActionHandler : IDisposable
    {
        private readonly PluginManager pluginManager;
        private readonly OBSClient obsClient;
        private readonly Type pluginType;
        private readonly SceneSlotManager sceneSlotManager;

        private bool recordingActive;
        private bool recordingPaused;
        private bool streamingActive;
        private string currentProgramScene;


        public SimHubActionHandler(
            PluginManager pluginManager,
            OBSClient obsClient,
            SceneSlotManager sceneSlotManager,
            Type pluginType)
        {
            this.pluginManager = pluginManager;
            this.obsClient = obsClient;
            this.sceneSlotManager = sceneSlotManager;
            this.pluginType = pluginType;
        }


        public void Initialize()
        {
            RegisterActions();
            SubscribeEvents();
        }


        // =========================================================
        // ACTION REGISTRATION
        // =========================================================

        private void RegisterActions()
        {
            pluginManager.AddAction(
                ActionNames.RecordingToggle,
                pluginType,
                RecordingToggle
            );

            pluginManager.AddAction(
                ActionNames.RecordingPauseResume,
                pluginType,
                RecordingPauseResume
            );

            pluginManager.AddAction(
                ActionNames.StreamingToggle,
                pluginType,
                StreamingToggle
            );

            pluginManager.AddAction(
                ActionNames.Scene1,
                pluginType,
                Scene1
            );

            pluginManager.AddAction(
                ActionNames.Scene2,
                pluginType,
                Scene2
            );

            pluginManager.AddAction(
                ActionNames.Scene3,
                pluginType,
                Scene3
            );

            pluginManager.AddAction(
                ActionNames.Scene4,
                pluginType,
                Scene4
            );

            pluginManager.AddAction(
                ActionNames.Scene5,
                pluginType,
                Scene5
            );

            pluginManager.AddAction(
                ActionNames.Scene6,
                pluginType,
                Scene6
            );

            pluginManager.AddAction(
                ActionNames.Scene7,
                pluginType,
                Scene7
            );

            pluginManager.AddAction(
                ActionNames.Scene8,
                pluginType,
                Scene8
            );

            pluginManager.AddAction(
                ActionNames.ScenePrevious,
                pluginType,
                ScenePrevious
            );

            pluginManager.AddAction(
                ActionNames.SceneNext,
                pluginType,
                SceneNext
            );

        }


        // =========================================================
        // RECORDING ACTIONS
        // =========================================================

        private void RecordingToggle(
            PluginManager manager,
            string actionName)
        {
            if (!obsClient.Connected)
            {
                return;
            }

            if (recordingActive)
            {
                obsClient.StopRecord();
            }
            else
            {
                obsClient.StartRecord();
            }
        }


        private void RecordingPauseResume(
            PluginManager manager,
            string actionName)
        {
            if (!obsClient.Connected)
            {
                return;
            }

            if (!recordingActive)
            {
                return;
            }

            if (recordingPaused)
            {
                obsClient.ResumeRecord();
            }
            else
            {
                obsClient.PauseRecord();
            }
        }


        // =========================================================
        // STREAMING ACTION
        // =========================================================

        private void StreamingToggle(
            PluginManager manager,
            string actionName)
        {
            if (!obsClient.Connected)
            {
                return;
            }

            if (streamingActive)
            {
                obsClient.StopStream();
            }
            else
            {
                obsClient.StartStream();
            }
        }


        // =========================================================
        // OBS EVENTS
        // =========================================================

        private void SubscribeEvents()
        {
            obsClient.ConnectionChanged +=
                OBSClient_ConnectionChanged;

            obsClient.RecordingStatusReceived +=
                OBSClient_RecordingStatusReceived;

            obsClient.RecordingStateChanged +=
                OBSClient_RecordingStateChanged;

            obsClient.StreamStatusReceived +=
                OBSClient_StreamStatusReceived;

            obsClient.StreamStateChanged +=
                OBSClient_StreamStateChanged;

            obsClient.CurrentProgramSceneChanged +=
                OBSClient_CurrentProgramSceneChanged;

            obsClient.SceneListReceived +=
                OBSClient_SceneListReceived;
        }


        // =========================================================
        // CONNECTION
        // =========================================================

        private void OBSClient_ConnectionChanged(
            object sender,
            EventArgs e)
        {
            if (obsClient.Connected)
            {
                obsClient.GetRecordStatus();
                obsClient.GetStreamStatus();
            }
            else
            {
                recordingActive = false;
                recordingPaused = false;
                streamingActive = false;
            }
        }


        // =========================================================
        // RECORDING STATE
        // =========================================================

        private void OBSClient_RecordingStatusReceived(
            object sender,
            RecordingStatusResponse recordingStatus)
        {
            recordingActive =
                recordingStatus.outputActive;

            recordingPaused =
                recordingStatus.outputPaused;
        }


        private void OBSClient_RecordingStateChanged(
            object sender,
            RecordingStateChangedEvent recordingEvent)
        {
            switch (recordingEvent.outputState)
            {
                case RecordingStates.Starting:
                    recordingActive = true;
                    recordingPaused = false;
                    break;


                case RecordingStates.Started:
                    recordingActive = true;
                    recordingPaused = false;
                    break;


                case RecordingStates.Paused:
                    recordingActive = true;
                    recordingPaused = true;
                    break;


                case RecordingStates.Resumed:
                    recordingActive = true;
                    recordingPaused = false;
                    break;


                case RecordingStates.Stopping:
                    recordingActive = false;
                    recordingPaused = false;
                    break;


                case RecordingStates.Stopped:
                    recordingActive = false;
                    recordingPaused = false;
                    break;
            }
        }


        // =========================================================
        // STREAMING STATE
        // =========================================================

        private void OBSClient_StreamStatusReceived(
            object sender,
            StreamStatusResponse streamStatus)
        {
            streamingActive =
                streamStatus.outputActive;
        }


        private void OBSClient_StreamStateChanged(
            object sender,
            string outputState)
        {
            switch (outputState)
            {
                case StreamStates.Starting:
                    streamingActive = false;
                    break;


                case StreamStates.Started:
                case StreamStates.Reconnected:
                    streamingActive = true;
                    break;


                case StreamStates.Reconnecting:
                    streamingActive = true;
                    break;


                case StreamStates.Stopping:
                case StreamStates.Stopped:
                    streamingActive = false;
                    break;
            }
        }


        // =========================================================
        // DISPOSE
        // =========================================================

        public void Dispose()
        {
            obsClient.ConnectionChanged -=
                OBSClient_ConnectionChanged;

            obsClient.RecordingStatusReceived -=
                OBSClient_RecordingStatusReceived;

            obsClient.RecordingStateChanged -=
                OBSClient_RecordingStateChanged;

            obsClient.StreamStatusReceived -=
                OBSClient_StreamStatusReceived;

            obsClient.StreamStateChanged -=
                OBSClient_StreamStateChanged;

            obsClient.CurrentProgramSceneChanged -=
                OBSClient_CurrentProgramSceneChanged;

            obsClient.SceneListReceived -=
                OBSClient_SceneListReceived;
        }




        private void Scene1(
            PluginManager manager,
            string actionName)
        {
            ExecuteSceneSlot(1);
        }

        private void Scene2(
            PluginManager manager,
            string actionName)
        {
            ExecuteSceneSlot(2);
        }

        private void Scene3(
            PluginManager manager,
            string actionName)
        {
            ExecuteSceneSlot(3);
        }

        private void Scene4(
            PluginManager manager,
            string actionName)
        {
            ExecuteSceneSlot(4);
        }

        private void Scene5(
            PluginManager manager,
            string actionName)
        {
            ExecuteSceneSlot(5);
        }

        private void Scene6(
            PluginManager manager,
            string actionName)
        {
            ExecuteSceneSlot(6);
        }

        private void Scene7(
            PluginManager manager,
            string actionName)
        {
            ExecuteSceneSlot(7);
        }

        private void Scene8(
            PluginManager manager,
            string actionName)
        {
            ExecuteSceneSlot(8);
        }


        private void ExecuteSceneSlot(
            int slot)
        {
            if (!obsClient.Connected)
            {
                return;
            }

            if (!sceneSlotManager.SceneListLoaded)
            {
                return;
            }

            if (!sceneSlotManager.HasScene(slot))
            {
                return;
            }

            if (!sceneSlotManager.IsSceneAvailable(slot))
            {
                return;
            }

            string sceneName =
                sceneSlotManager.GetScene(
                    slot
                );

            if (string.IsNullOrWhiteSpace(
                sceneName))
            {
                return;
            }

            obsClient.SetCurrentProgramScene(
                sceneName
            );
        }


        private void ScenePrevious(
            PluginManager manager,
            string actionName)
        {
            ExecuteRelativeScene(
                -1
            );
        }


        private void SceneNext(
            PluginManager manager,
            string actionName)
        {
            ExecuteRelativeScene(
                1
            );
        }


        private void OBSClient_CurrentProgramSceneChanged(
            object sender,
            string sceneName)
        {
            currentProgramScene =
                sceneName;
        }

        private void OBSClient_SceneListReceived(
            object sender,
            SceneListResponse sceneList)
        {
            currentProgramScene =
                sceneList?.currentProgramSceneName;
        }


        private void ExecuteRelativeScene(
    int direction)
        {
            if (!obsClient.Connected)
            {
                return;
            }

            if (!sceneSlotManager.SceneListLoaded)
            {
                return;
            }


            // Procura o slot correspondente
            // à cena atualmente ativa.

            int currentSlot =
                0;

            for (int slot = 1;
                 slot <= 8;
                 slot++)
            {
                string sceneName =
                    sceneSlotManager.GetScene(
                        slot
                    );

                if (string.Equals(
                    sceneName,
                    currentProgramScene,
                    StringComparison.Ordinal))
                {
                    currentSlot =
                        slot;

                    break;
                }
            }


            // Se a cena atual não pertence aos slots,
            // começa antes/depois da lista dependendo
            // da direção.

            if (currentSlot == 0)
            {
                currentSlot =
                    direction > 0
                        ? 0
                        : 9;
            }


            // Procura o próximo slot válido.
            // Máximo de 8 tentativas evita loop infinito.

            for (int attempt = 0;
                 attempt < 8;
                 attempt++)
            {
                currentSlot +=
                    direction;


                if (currentSlot > 8)
                {
                    currentSlot =
                        1;
                }
                else if (currentSlot < 1)
                {
                    currentSlot =
                        8;
                }


                if (!sceneSlotManager.HasScene(
                    currentSlot))
                {
                    continue;
                }


                if (!sceneSlotManager.IsSceneAvailable(
                    currentSlot))
                {
                    continue;
                }


                string sceneName =
                    sceneSlotManager.GetScene(
                        currentSlot
                    );


                if (string.IsNullOrWhiteSpace(
                    sceneName))
                {
                    continue;
                }


                obsClient.SetCurrentProgramScene(
                    sceneName
                );

                return;
            }
        }




    }
}