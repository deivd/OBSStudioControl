using OBSStudioControl.Localization;
using OBSStudioControl.Updates;
using System.Diagnostics;
using System.Windows;

namespace OBSStudioControl.UI.Dialogs
{
    public partial class UpdateDialog : Window
    {
        private readonly UpdateCheckResult updateResult;

        public UpdateDialog(
            UpdateCheckResult updateResult)
        {
            InitializeComponent();

            this.updateResult = updateResult;

            ApplyLocalization();

            CurrentVersionText.Text =
                FormatVersion(
                    updateResult.CurrentVersion
                );

            NewVersionText.Text =
                string.IsNullOrWhiteSpace(
                    updateResult.TagName
                )
                ? FormatVersion(
                    updateResult.LatestVersion
                )
                : updateResult.TagName;

            ReleaseNotesTextBox.Text =
                string.IsNullOrWhiteSpace(
                    updateResult.ReleaseNotes
                )
                ? LocalizationManager.Get(
                    "NoReleaseNotes"
                )
                : updateResult.ReleaseNotes;
        }


        private void ApplyLocalization()
        {
            Title =
                LocalizationManager.Get(
                    "UpdateDialogTitle"
                );

            TitleText.Text =
                LocalizationManager.Get(
                    "UpdateDialogTitle"
                );

            CurrentVersionLabelText.Text =
                LocalizationManager.Get(
                    "CurrentVersion"
                );

            NewVersionLabelText.Text =
                LocalizationManager.Get(
                    "NewVersion"
                );

            ReleaseNotesLabelText.Text =
                LocalizationManager.Get(
                    "ReleaseNotes"
                );

            OpenReleaseButton.Content =
                LocalizationManager.Get(
                    "OpenGitHubRelease"
                );

            CloseButton.Content =
                LocalizationManager.Get(
                    "Close"
                );
        }


        private void OpenRelease_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(
                updateResult.ReleaseUrl))
            {
                return;
            }

            try
            {
                Process.Start(
                    new ProcessStartInfo(
                        updateResult.ReleaseUrl
                    )
                    {
                        UseShellExecute = true
                    }
                );
            }
            catch
            {
                // Opening a browser must not affect the plugin.
            }
        }


        private void Close_Click(
            object sender,
            RoutedEventArgs e)
        {
            Close();
        }


        private static string FormatVersion(
            System.Version version)
        {
            if (version == null)
            {
                return "--";
            }

            return
                $"v{version.Major}.{version.Minor}.{version.Build}";
        }
    }
}
