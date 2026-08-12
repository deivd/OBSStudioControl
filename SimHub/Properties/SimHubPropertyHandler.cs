using OBSStudioControl.OBS;
using OBSStudioControl.OBS.Events;
using OBSStudioControl.OBS.Responses;
using SimHub.Plugins;
using System;

namespace OBSStudioControl.SimHub.Properties
{
    public class SimHubPropertyHandler : IDisposable
    {
        private readonly PluginManager pluginManager;
        private readonly OBSClient obsClient;
        private readonly Type pluginType;


        public SimHubPropertyHandler(
            PluginManager pluginManager,
            OBSClient obsClient,
            Type pluginType)
        {
            this.pluginManager = pluginManager;
            this.obsClient = obsClient;
            this.pluginType = pluginType;
        }


        public void Initialize()
        {
            RegisterProperties();
            SetInitialValues();
            SubscribeEvents();
        }


        // =========================================================
        // PROPERTY REGISTRATION
        // =========================================================

        private void RegisterProperties()
        {
            // Connection

            AddProperty(
                PropertyNames.ConnectionConnected,
                typeof(bool),
                "Indicates whether OBS Studio is connected"
            );


            // Scene

            AddProperty(
                PropertyNames.SceneCurrent,
                typeof(string),
                "Current OBS program scene"
            );


            // Streaming

            AddProperty(
                PropertyNames.StreamingActive,
                typeof(bool),
                "Indicates whether streaming is active"
            );

            AddProperty(
                PropertyNames.StreamingReconnecting,
                typeof(bool),
                "Indicates whether OBS is reconnecting the stream"
            );

            AddProperty(
                PropertyNames.StreamingStatus,
                typeof(string),
                "Current streaming state"
            );

            AddProperty(
                PropertyNames.StreamingTime,
                typeof(string),
                "Current streaming timecode"
            );

            AddProperty(
                PropertyNames.StreamingDroppedFrames,
                typeof(long),
                "Dropped streaming frames"
            );


            // Recording

            AddProperty(
                PropertyNames.RecordingActive,
                typeof(bool),
                "Indicates whether recording is active"
            );

            AddProperty(
                PropertyNames.RecordingPaused,
                typeof(bool),
                "Indicates whether recording is paused"
            );

            AddProperty(
                PropertyNames.RecordingStatus,
                typeof(string),
                "Current recording state"
            );

            AddProperty(
                PropertyNames.RecordingTime,
                typeof(string),
                "Current recording timecode"
            );

            AddProperty(
                PropertyNames.RecordingFilePath,
                typeof(string),
                "Current or last recording output file"
            );


            // Stats

            AddProperty(
                PropertyNames.StatsCpuUsage,
                typeof(double),
                "OBS CPU usage percentage"
            );

            AddProperty(
                PropertyNames.StatsMemoryUsage,
                typeof(double),
                "OBS memory usage in MB"
            );

            AddProperty(
                PropertyNames.StatsAvailableDiskSpace,
                typeof(double),
                "Available recording disk space in MB"
            );

            AddProperty(
                PropertyNames.StatsActiveFps,
                typeof(double),
                "Current OBS active FPS"
            );

            AddProperty(
                PropertyNames.StatsAverageFrameRenderTime,
                typeof(double),
                "Average OBS frame render time in milliseconds"
            );

            AddProperty(
                PropertyNames.StatsRenderTotalFrames,
                typeof(long),
                "Total rendered frames"
            );

            AddProperty(
                PropertyNames.StatsRenderSkippedFrames,
                typeof(long),
                "Frames skipped due to rendering lag"
            );

            AddProperty(
                PropertyNames.StatsOutputTotalFrames,
                typeof(long),
                "Total output frames"
            );

            AddProperty(
                PropertyNames.StatsOutputSkippedFrames,
                typeof(long),
                "Frames skipped due to encoding lag"
            );
        }


        private void AddProperty(
            string name,
            Type propertyType,
            string description)
        {
            pluginManager.AddProperty(
                name,
                pluginType,
                propertyType,
                description
            );
        }


        // =========================================================
        // INITIAL VALUES
        // =========================================================

        private void SetInitialValues()
        {
            Set(
                PropertyNames.ConnectionConnected,
                obsClient.Connected
            );

            ResetOBSValues();
        }


        // =========================================================
        // EVENT SUBSCRIPTIONS
        // =========================================================

        private void SubscribeEvents()
        {
            obsClient.ConnectionChanged +=
                OBSClient_ConnectionChanged;

            obsClient.SceneListReceived +=
                OBSClient_SceneListReceived;

            obsClient.CurrentProgramSceneChanged +=
                OBSClient_CurrentProgramSceneChanged;

            obsClient.StreamStatusReceived +=
                OBSClient_StreamStatusReceived;

            obsClient.StreamStateChanged +=
                OBSClient_StreamStateChanged;

            obsClient.RecordingStatusReceived +=
                OBSClient_RecordingStatusReceived;

            obsClient.RecordingStateChanged +=
                OBSClient_RecordingStateChanged;

            obsClient.StatsReceived +=
                OBSClient_StatsReceived;
        }


        // =========================================================
        // CONNECTION
        // =========================================================

        private void OBSClient_ConnectionChanged(
            object sender,
            EventArgs e)
        {
            Set(
                PropertyNames.ConnectionConnected,
                obsClient.Connected
            );

            if (!obsClient.Connected)
            {
                ResetOBSValues();
            }
        }


        // =========================================================
        // SCENE
        // =========================================================

        private void OBSClient_SceneListReceived(
            object sender,
            SceneListResponse sceneList)
        {
            Set(
                PropertyNames.SceneCurrent,
                sceneList.currentProgramSceneName ?? ""
            );
        }


        private void OBSClient_CurrentProgramSceneChanged(
            object sender,
            string sceneName)
        {
            Set(
                PropertyNames.SceneCurrent,
                sceneName ?? ""
            );
        }


        // =========================================================
        // STREAMING
        // =========================================================

        private void OBSClient_StreamStatusReceived(
            object sender,
            StreamStatusResponse streamStatus)
        {
            Set(
                PropertyNames.StreamingActive,
                streamStatus.outputActive
            );

            Set(
                PropertyNames.StreamingReconnecting,
                streamStatus.outputReconnecting
            );

            Set(
                PropertyNames.StreamingStatus,
                GetStreamingStatus(
                    streamStatus.outputActive,
                    streamStatus.outputReconnecting
                )
            );

            Set(
                PropertyNames.StreamingTime,
                streamStatus.outputTimecode ?? ""
            );

            Set(
                PropertyNames.StreamingDroppedFrames,
                Convert.ToInt64(
                    streamStatus.outputSkippedFrames
                )
            );
        }


        private void OBSClient_StreamStateChanged(
            object sender,
            string outputState)
        {
            Set(
                PropertyNames.StreamingStatus,
                GetStreamingStatus(outputState)
            );

            switch (outputState)
            {
                case StreamStates.Starting:
                    Set(
                        PropertyNames.StreamingActive,
                        false
                    );

                    Set(
                        PropertyNames.StreamingReconnecting,
                        false
                    );
                    break;


                case StreamStates.Started:
                case StreamStates.Reconnected:
                    Set(
                        PropertyNames.StreamingActive,
                        true
                    );

                    Set(
                        PropertyNames.StreamingReconnecting,
                        false
                    );
                    break;


                case StreamStates.Reconnecting:
                    Set(
                        PropertyNames.StreamingReconnecting,
                        true
                    );
                    break;


                case StreamStates.Stopping:
                case StreamStates.Stopped:
                    Set(
                        PropertyNames.StreamingActive,
                        false
                    );

                    Set(
                        PropertyNames.StreamingReconnecting,
                        false
                    );
                    break;
            }
        }


        // =========================================================
        // RECORDING
        // =========================================================

        private void OBSClient_RecordingStatusReceived(
            object sender,
            RecordingStatusResponse recordingStatus)
        {
            Set(
                PropertyNames.RecordingActive,
                recordingStatus.outputActive
            );

            Set(
                PropertyNames.RecordingPaused,
                recordingStatus.outputPaused
            );

            Set(
                PropertyNames.RecordingStatus,
                GetRecordingStatus(
                    recordingStatus.outputActive,
                    recordingStatus.outputPaused
                )
            );

            Set(
                PropertyNames.RecordingTime,
                recordingStatus.outputTimecode ?? ""
            );
        }


        private void OBSClient_RecordingStateChanged(
            object sender,
            RecordingStateChangedEvent recordingEvent)
        {
            Set(
                PropertyNames.RecordingStatus,
                GetRecordingStatus(
                    recordingEvent.outputState
                )
            );

            switch (recordingEvent.outputState)
            {
                case RecordingStates.Starting:
                    Set(
                        PropertyNames.RecordingActive,
                        false
                    );

                    Set(
                        PropertyNames.RecordingPaused,
                        false
                    );
                    break;


                case RecordingStates.Started:
                case RecordingStates.Resumed:
                    Set(
                        PropertyNames.RecordingActive,
                        true
                    );

                    Set(
                        PropertyNames.RecordingPaused,
                        false
                    );
                    break;


                case RecordingStates.Paused:
                    Set(
                        PropertyNames.RecordingActive,
                        true
                    );

                    Set(
                        PropertyNames.RecordingPaused,
                        true
                    );
                    break;


                case RecordingStates.Stopping:
                case RecordingStates.Stopped:
                    Set(
                        PropertyNames.RecordingActive,
                        false
                    );

                    Set(
                        PropertyNames.RecordingPaused,
                        false
                    );
                    break;
            }

            if (!string.IsNullOrEmpty(
                recordingEvent.outputPath))
            {
                Set(
                    PropertyNames.RecordingFilePath,
                    recordingEvent.outputPath
                );
            }
        }


        // =========================================================
        // STATS
        // =========================================================

        private void OBSClient_StatsReceived(
            object sender,
            StatsResponse stats)
        {
            Set(
                PropertyNames.StatsCpuUsage,
                Convert.ToDouble(stats.cpuUsage)
            );

            Set(
                PropertyNames.StatsMemoryUsage,
                Convert.ToDouble(stats.memoryUsage)
            );

            Set(
                PropertyNames.StatsAvailableDiskSpace,
                Convert.ToDouble(stats.availableDiskSpace)
            );

            Set(
                PropertyNames.StatsActiveFps,
                Convert.ToDouble(stats.activeFps)
            );

            Set(
                PropertyNames.StatsAverageFrameRenderTime,
                Convert.ToDouble(
                    stats.averageFrameRenderTime
                )
            );

            Set(
                PropertyNames.StatsRenderTotalFrames,
                Convert.ToInt64(
                    stats.renderTotalFrames
                )
            );

            Set(
                PropertyNames.StatsRenderSkippedFrames,
                Convert.ToInt64(
                    stats.renderSkippedFrames
                )
            );

            Set(
                PropertyNames.StatsOutputTotalFrames,
                Convert.ToInt64(
                    stats.outputTotalFrames
                )
            );

            Set(
                PropertyNames.StatsOutputSkippedFrames,
                Convert.ToInt64(
                    stats.outputSkippedFrames
                )
            );
        }


        // =========================================================
        // STATUS HELPERS
        // =========================================================

        private string GetStreamingStatus(
            bool active,
            bool reconnecting)
        {
            if (reconnecting)
            {
                return "Reconnecting";
            }

            return active
                ? "Streaming"
                : "Stopped";
        }


        private string GetStreamingStatus(
            string outputState)
        {
            switch (outputState)
            {
                case StreamStates.Starting:
                    return "Starting";

                case StreamStates.Started:
                    return "Streaming";

                case StreamStates.Stopping:
                    return "Stopping";

                case StreamStates.Stopped:
                    return "Stopped";

                case StreamStates.Reconnecting:
                    return "Reconnecting";

                case StreamStates.Reconnected:
                    return "Streaming";

                default:
                    return "Unknown";
            }
        }


        private string GetRecordingStatus(
            bool active,
            bool paused)
        {
            if (paused)
            {
                return "Paused";
            }

            return active
                ? "Recording"
                : "Stopped";
        }


        private string GetRecordingStatus(
            string outputState)
        {
            switch (outputState)
            {
                case RecordingStates.Starting:
                    return "Starting";

                case RecordingStates.Started:
                    return "Recording";

                case RecordingStates.Paused:
                    return "Paused";

                case RecordingStates.Resumed:
                    return "Recording";

                case RecordingStates.Stopping:
                    return "Stopping";

                case RecordingStates.Stopped:
                    return "Stopped";

                default:
                    return "Unknown";
            }
        }


        // =========================================================
        // RESET
        // =========================================================

        private void ResetOBSValues()
        {
            Set(
                PropertyNames.SceneCurrent,
                ""
            );


            // Streaming

            Set(
                PropertyNames.StreamingActive,
                false
            );

            Set(
                PropertyNames.StreamingReconnecting,
                false
            );

            Set(
                PropertyNames.StreamingStatus,
                "Unknown"
            );

            Set(
                PropertyNames.StreamingTime,
                "00:00:00"
            );

            Set(
                PropertyNames.StreamingDroppedFrames,
                0L
            );


            // Recording

            Set(
                PropertyNames.RecordingActive,
                false
            );

            Set(
                PropertyNames.RecordingPaused,
                false
            );

            Set(
                PropertyNames.RecordingStatus,
                "Unknown"
            );

            Set(
                PropertyNames.RecordingTime,
                "00:00:00"
            );

            Set(
                PropertyNames.RecordingFilePath,
                ""
            );


            // Stats

            Set(
                PropertyNames.StatsCpuUsage,
                0.0
            );

            Set(
                PropertyNames.StatsMemoryUsage,
                0.0
            );

            Set(
                PropertyNames.StatsAvailableDiskSpace,
                0.0
            );

            Set(
                PropertyNames.StatsActiveFps,
                0.0
            );

            Set(
                PropertyNames.StatsAverageFrameRenderTime,
                0.0
            );

            Set(
                PropertyNames.StatsRenderTotalFrames,
                0L
            );

            Set(
                PropertyNames.StatsRenderSkippedFrames,
                0L
            );

            Set(
                PropertyNames.StatsOutputTotalFrames,
                0L
            );

            Set(
                PropertyNames.StatsOutputSkippedFrames,
                0L
            );
        }


        // =========================================================
        // PROPERTY UPDATE
        // =========================================================

        private void Set(
            string propertyName,
            object value)
        {
            pluginManager.SetPropertyValue(
                propertyName,
                pluginType,
                value
            );
        }


        // =========================================================
        // DISPOSE
        // =========================================================

        public void Dispose()
        {
            obsClient.ConnectionChanged -=
                OBSClient_ConnectionChanged;

            obsClient.SceneListReceived -=
                OBSClient_SceneListReceived;

            obsClient.CurrentProgramSceneChanged -=
                OBSClient_CurrentProgramSceneChanged;

            obsClient.StreamStatusReceived -=
                OBSClient_StreamStatusReceived;

            obsClient.StreamStateChanged -=
                OBSClient_StreamStateChanged;

            obsClient.RecordingStatusReceived -=
                OBSClient_RecordingStatusReceived;

            obsClient.RecordingStateChanged -=
                OBSClient_RecordingStateChanged;

            obsClient.StatsReceived -=
                OBSClient_StatsReceived;
        }
    }
}