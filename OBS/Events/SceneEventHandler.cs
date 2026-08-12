using Newtonsoft.Json.Linq;

namespace OBSStudioControl.OBS.Events
{
    public static class SceneEventHandler
    {
        public static CurrentProgramSceneChangedEvent ParseCurrentProgramSceneChanged(
            JToken eventData)
        {
            if (eventData == null)
                return null;

            return eventData.ToObject<CurrentProgramSceneChangedEvent>();
        }
    }
}