namespace OBSStudioControl.OBS.Events
{
    public class StreamStateChangedEvent
    {
        public string outputState { get; set; }

        public bool outputActive { get; set; }
    }
}