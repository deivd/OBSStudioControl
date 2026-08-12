using System.Collections.Generic;

namespace OBSStudioControl.Settings
{
    public class OBSStudioControlSettings
    {
        public List<string> SceneSlots { get; set; }


        public OBSStudioControlSettings()
        {
            SceneSlots = new List<string>();

            Language = "en-US";
        }


        public void EnsureSceneSlotCount()
        {
            if (SceneSlots == null)
            {
                SceneSlots = new List<string>();
            }

            while (SceneSlots.Count < 8)
            {
                SceneSlots.Add("");
            }

            if (SceneSlots.Count > 8)
            {
                SceneSlots.RemoveRange(
                    8,
                    SceneSlots.Count - 8
                );
            }
        }


        public string GetScene(
            int slot)
        {
            if (slot < 1 ||
                slot > 8)
            {
                return "";
            }

            EnsureSceneSlotCount();

            return
                SceneSlots[slot - 1]
                ?? "";
        }


        public void SetScene(
            int slot,
            string sceneName)
        {
            if (slot < 1 ||
                slot > 8)
            {
                return;
            }

            EnsureSceneSlotCount();

            SceneSlots[slot - 1] =
                sceneName ?? "";
        }

        public string Language
        {
            get;
            set;
        }


    }
}
