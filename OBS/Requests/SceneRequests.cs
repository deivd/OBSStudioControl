using System;

namespace OBSStudioControl.OBS.Requests
{
    public static class SceneRequests
    {
        public static string GetSceneList()
        {
            OBSRequest request =
                new OBSRequest("GetSceneList");

            return request.ToJson();
        }

        public static string SetCurrentProgramScene(string sceneName)
        {
            var request = new
            {
                op = 6,
                d = new
                {
                    requestType = "SetCurrentProgramScene",
                    requestId = Guid.NewGuid().ToString(),
                    requestData = new
                    {
                        sceneName = sceneName
                    }
                }
            };

            return Newtonsoft.Json.JsonConvert.SerializeObject(request);
        }
    }
}