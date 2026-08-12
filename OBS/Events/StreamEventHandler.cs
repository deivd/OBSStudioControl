using Newtonsoft.Json.Linq;

namespace OBSStudioControl.OBS.Events
{
    public static class StreamEventHandler
    {
        public static StreamStateChangedEvent ParseStreamStateChanged(
            JToken eventData)
        {
            if (eventData == null)
                return null;

            return eventData.ToObject<StreamStateChangedEvent>();
        }
    }
}