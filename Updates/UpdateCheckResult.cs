using System;

namespace OBSStudioControl.Updates
{
    public class UpdateCheckResult
    {
        public bool CheckSucceeded { get; set; }

        public bool UpdateAvailable { get; set; }

        public Version CurrentVersion { get; set; }

        public Version LatestVersion { get; set; }

        public string TagName { get; set; }

        public string ReleaseUrl { get; set; }

        public string ReleaseNotes { get; set; }
    }
}
