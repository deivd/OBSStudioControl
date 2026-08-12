using Newtonsoft.Json.Linq;

namespace OBSStudioControl.OBS.Events
{
    public static class RecordingEventHandler
    {
        public static RecordingStateChangedEvent ParseRecordingStateChanged(
            JToken eventData)
        {
            if (eventData == null)
                return null;

            return eventData.ToObject<RecordingStateChangedEvent>();
        }
    }
}