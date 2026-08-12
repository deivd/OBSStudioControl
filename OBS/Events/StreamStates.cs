namespace OBSStudioControl.OBS.Events
{
    public static class StreamStates
    {
        public const string Starting =
            "OBS_WEBSOCKET_OUTPUT_STARTING";

        public const string Started =
            "OBS_WEBSOCKET_OUTPUT_STARTED";

        public const string Stopping =
            "OBS_WEBSOCKET_OUTPUT_STOPPING";

        public const string Stopped =
            "OBS_WEBSOCKET_OUTPUT_STOPPED";

        public const string Reconnecting =
            "OBS_WEBSOCKET_OUTPUT_RECONNECTING";

        public const string Reconnected =
            "OBS_WEBSOCKET_OUTPUT_RECONNECTED";
    }
}