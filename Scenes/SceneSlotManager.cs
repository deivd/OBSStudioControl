using OBSStudioControl.Settings;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OBSStudioControl.Scenes
{
    public class SceneSlotManager
    {
        private readonly OBSStudioControlSettings settings;

        private readonly HashSet<string> availableScenes =
            new HashSet<string>(
                StringComparer.Ordinal
            );


        public event EventHandler SceneAvailabilityChanged;


        public SceneSlotManager(
            OBSStudioControlSettings settings)
        {
            this.settings = settings;

            this.settings.EnsureSceneSlotCount();
        }


        private bool sceneListLoaded;

        public bool SceneListLoaded
        {
            get
            {
                return sceneListLoaded;
            }
        }


        // =========================================================
        // SLOT CONFIGURATION
        // =========================================================

        public string GetScene(
            int slot)
        {
            return
                settings.GetScene(slot);
        }


        public void SetScene(
            int slot,
            string sceneName)
        {
            settings.SetScene(
                slot,
                sceneName
            );

            OnSceneAvailabilityChanged();
        }


        public void ClearScene(
            int slot)
        {
            settings.SetScene(
                slot,
                ""
            );

            OnSceneAvailabilityChanged();
        }


        public bool HasScene(
            int slot)
        {
            return
                !string.IsNullOrWhiteSpace(
                    settings.GetScene(slot)
                );
        }

        public bool TrySetScene(
            int slot,
            string sceneName)
        {
            if (slot < 1 ||
                slot > 8)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(
                sceneName))
            {
                return false;
            }

            if (IsSceneAssignedToOtherSlot(
                slot,
                sceneName))
            {
                return false;
            }

            settings.SetScene(
                slot,
                sceneName
            );

            OnSceneAvailabilityChanged();

            return true;
        }


        // =========================================================
        // AVAILABLE OBS SCENES
        // =========================================================

        public void UpdateAvailableScenes(
            IEnumerable<string> scenes)
        {
            availableScenes.Clear();

            if (scenes != null)
            {
                foreach (string sceneName in scenes)
                {
                    if (!string.IsNullOrWhiteSpace(sceneName))
                    {
                        availableScenes.Add(sceneName);
                    }
                }
            }

            sceneListLoaded = true;

            OnSceneAvailabilityChanged();
        }


        public bool IsSceneAvailable(
            int slot)
        {
            string sceneName =
                GetScene(slot);

            if (string.IsNullOrWhiteSpace(
                sceneName))
            {
                return false;
            }

            return
                availableScenes.Contains(
                    sceneName
                );
        }


        public bool IsSceneAvailable(
            string sceneName)
        {
            if (string.IsNullOrWhiteSpace(
                sceneName))
            {
                return false;
            }

            return
                availableScenes.Contains(
                    sceneName
                );
        }


        public IReadOnlyCollection<string>
            GetAvailableScenes()
        {
            return
                availableScenes
                    .OrderBy(
                        scene => scene
                    )
                    .ToList()
                    .AsReadOnly();
        }


        // =========================================================
        // EVENT
        // =========================================================

        private void OnSceneAvailabilityChanged()
        {
            SceneAvailabilityChanged?.Invoke(
                this,
                EventArgs.Empty
            );
        }

        public void ClearAvailableScenes()
        {
            availableScenes.Clear();

            sceneListLoaded = false;

            OnSceneAvailabilityChanged();
        }

        public int GetAssignedSlot(
            string sceneName)
        {
            if (string.IsNullOrWhiteSpace(
                sceneName))
            {
                return 0;
            }

            for (int slot = 1;
                 slot <= 8;
                 slot++)
            {
                string assignedScene =
                    settings.GetScene(slot);

                if (string.Equals(
                    assignedScene,
                    sceneName,
                    StringComparison.Ordinal))
                {
                    return slot;
                }
            }

            return 0;
        }


        public bool IsSceneAssignedToOtherSlot(
    int slot,
    string sceneName)
        {
            if (string.IsNullOrWhiteSpace(
                sceneName))
            {
                return false;
            }

            for (int currentSlot = 1;
                 currentSlot <= 8;
                 currentSlot++)
            {
                if (currentSlot == slot)
                {
                    continue;
                }

                string assignedScene =
                    settings.GetScene(
                        currentSlot
                    );

                if (string.Equals(
                    assignedScene,
                    sceneName,
                    StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }




    }
}