namespace OBSStudioControl.OBS.Events
{
    public static class RecordingStates
    {
        public const string Starting =
            "OBS_WEBSOCKET_OUTPUT_STARTING";

        public const string Started =
            "OBS_WEBSOCKET_OUTPUT_STARTED";

        public const string Paused =
            "OBS_WEBSOCKET_OUTPUT_PAUSED";

        public const string Resumed =
            "OBS_WEBSOCKET_OUTPUT_RESUMED";

        public const string Stopping =
            "OBS_WEBSOCKET_OUTPUT_STOPPING";

        public const string Stopped =
            "OBS_WEBSOCKET_OUTPUT_STOPPED";
    }
}