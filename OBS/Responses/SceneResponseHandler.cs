using System;
using Newtonsoft.Json.Linq;

namespace OBSStudioControl.OBS.Responses
{
    public static class SceneResponseHandler
    {
        public static SceneListResponse ParseSceneList(
            JToken responseData)
        {
            if (responseData == null)
                return null;

            return responseData.ToObject<SceneListResponse>();
        }


        public static void LogSceneList(
            SceneListResponse sceneList,
            Action<string> log)
        {
            if (sceneList == null || log == null)
                return;

            log(
                "Cena atual: " +
                sceneList.currentProgramSceneName
            );

            log("Cenas encontradas:");

            if (sceneList.scenes == null)
                return;

            foreach (var scene in sceneList.scenes)
            {
                log(
                    $" - [{scene.sceneIndex}] {scene.sceneName}"
                );
            }
        }
    }
}