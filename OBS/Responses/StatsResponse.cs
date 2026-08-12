namespace OBSStudioControl.OBS.Responses
{
    public class StatsResponse
    {
        public double cpuUsage { get; set; }

        public double memoryUsage { get; set; }

        public double availableDiskSpace { get; set; }

        public double activeFps { get; set; }

        public double averageFrameRenderTime { get; set; }

        public long renderSkippedFrames { get; set; }

        public long renderTotalFrames { get; set; }

        public long outputSkippedFrames { get; set; }

        public long outputTotalFrames { get; set; }

        public int webSocketSessionIncomingMessages { get; set; }

        public int webSocketSessionOutgoingMessages { get; set; }
    }
}