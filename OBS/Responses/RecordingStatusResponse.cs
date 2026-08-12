namespace OBSStudioControl.OBS.Responses
{
    public class RecordingStatusResponse
    {
        public bool outputActive { get; set; }

        public bool outputPaused { get; set; }

        public string outputTimecode { get; set; }

        public long outputDuration { get; set; }

        public long outputBytes { get; set; }
    }
}