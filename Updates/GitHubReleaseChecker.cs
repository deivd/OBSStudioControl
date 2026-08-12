using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Threading.Tasks;

namespace OBSStudioControl.Updates
{
    public static class GitHubReleaseChecker
    {
        private const string LatestReleaseUrl =
            "https://api.github.com/repos/deivd/OBSStudioControl/releases/latest";

        public static async Task<UpdateCheckResult>
            CheckAsync()
        {
            Version currentVersion =
                Assembly.GetExecutingAssembly()
                    .GetName()
                    .Version;

#if DEBUG
            string testUpdateValue =
                Environment.GetEnvironmentVariable(
                    "OBSSTUDIOCONTROL_TEST_UPDATE_AVAILABLE",
                    EnvironmentVariableTarget.Process
                );

            if (string.IsNullOrEmpty(testUpdateValue))
            {
                testUpdateValue =
                    Environment.GetEnvironmentVariable(
                        "OBSSTUDIOCONTROL_TEST_UPDATE_AVAILABLE",
                        EnvironmentVariableTarget.User
                    );
            }

            bool testUpdateEnabled =
                string.Equals(
                    testUpdateValue,
                    "1",
                    StringComparison.Ordinal
                );

            if (testUpdateEnabled)
            {
                Version simulatedVersion =
                    new Version(
                        currentVersion.Major,
                        currentVersion.Minor,
                        Math.Max(currentVersion.Build, 0) + 1
                    );

                return new UpdateCheckResult
                {
                    CheckSucceeded = true,
                    UpdateAvailable = true,
                    CurrentVersion = currentVersion,
                    LatestVersion = simulatedVersion,
                    TagName = "v" + simulatedVersion,
                    ReleaseUrl =
                        "https://github.com/deivd/OBSStudioControl/releases",
                    ReleaseNotes =
                        "Simulated release notes for update UI testing.\n\n" +
                        "This result is available only in DEBUG builds."
                };
            }
#endif

            UpdateCheckResult result =
                new UpdateCheckResult
                {
                    CurrentVersion = currentVersion
                };

            try
            {
                using (HttpClient client =
                    new HttpClient())
                {
                    client.Timeout =
                        TimeSpan.FromSeconds(5);

                    client.DefaultRequestHeaders.UserAgent.ParseAdd(
                        "OBSStudioControl-SimHub-Plugin"
                    );

                    client.DefaultRequestHeaders.Accept.Add(
                        new MediaTypeWithQualityHeaderValue(
                            "application/vnd.github+json"
                        )
                    );

                    string json =
                        await client.GetStringAsync(
                            LatestReleaseUrl
                        ).ConfigureAwait(false);

                    GitHubRelease release =
                        JsonConvert.DeserializeObject<GitHubRelease>(
                            json
                        );

                    if (release == null ||
                        !TryParseTagVersion(
                            release.TagName,
                            out Version latestVersion
                        ))
                    {
                        return result;
                    }

                    result.CheckSucceeded = true;
                    result.LatestVersion = latestVersion;
                    result.TagName = release.TagName;
                    result.ReleaseUrl = release.HtmlUrl;
                    result.ReleaseNotes = release.Body ?? "";
                    result.UpdateAvailable =
                        latestVersion.CompareTo(
                            currentVersion
                        ) > 0;
                }
            }
            catch
            {
                // Update checks must never affect plugin startup.
            }

            return result;
        }


        private static bool TryParseTagVersion(
            string tagName,
            out Version version)
        {
            version = null;

            if (string.IsNullOrWhiteSpace(tagName))
            {
                return false;
            }

            string versionText =
                tagName.Trim();

            if (versionText.StartsWith(
                "v",
                StringComparison.OrdinalIgnoreCase))
            {
                versionText =
                    versionText.Substring(1);
            }

            int suffixIndex =
                versionText.IndexOf('-');

            if (suffixIndex >= 0)
            {
                versionText =
                    versionText.Substring(
                        0,
                        suffixIndex
                    );
            }

            return Version.TryParse(
                versionText,
                out version
            );
        }


        private class GitHubRelease
        {
            [JsonProperty("tag_name")]
            public string TagName { get; set; }

            [JsonProperty("html_url")]
            public string HtmlUrl { get; set; }

            [JsonProperty("body")]
            public string Body { get; set; }
        }
    }
}
