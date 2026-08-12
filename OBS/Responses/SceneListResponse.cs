using System.Collections.Generic;

namespace OBSStudioControl.OBS.Responses
{
    public class SceneListResponse
    {
        public string currentProgramSceneName { get; set; }

        public string currentPreviewSceneName { get; set; }

        public List<SceneInfo> scenes { get; set; }
    }


    public class SceneInfo
    {
        public string sceneName { get; set; }

        public int sceneIndex { get; set; }
    }
}