using Newtonsoft.Json.Linq;

namespace OBSStudioControl.OBS.Responses
{
    public static class OBSResponseRouter
    {
        public static SceneListResponse HandleSceneList(
            JToken responseData)
        {
            return SceneResponseHandler.ParseSceneList(
                responseData
            );
        }
    }
}