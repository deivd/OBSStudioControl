namespace OBSStudioControl.OBS.Responses
{
    public class StreamStatusResponse
    {
        public bool outputActive { get; set; }

        public bool outputReconnecting { get; set; }

        public string outputTimecode { get; set; }

        public long outputDuration { get; set; }

        public long outputCongestion { get; set; }

        public long outputBytes { get; set; }

        public long outputSkippedFrames { get; set; }

        public long outputTotalFrames { get; set; }
    }
}