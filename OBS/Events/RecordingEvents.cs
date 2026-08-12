namespace OBSStudioControl.OBS.Events
{
    public class RecordingStateChangedEvent
    {
        public bool outputActive { get; set; }

        public string outputState { get; set; }

        public string outputPath { get; set; }
    }
}