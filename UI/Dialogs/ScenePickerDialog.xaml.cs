using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using OBSStudioControl.Localization;

namespace OBSStudioControl.UI.Dialogs
{
    public partial class ScenePickerDialog : Window
    {
        public string SelectedScene
        {
            get;
            private set;
        }


        public ScenePickerDialog(
    IEnumerable<ScenePickerItem> scenes,
    string currentScene)
        {
            InitializeComponent();

            ApplyLocalization();

            var sceneList =
                scenes?
                    .OrderBy(
                        item =>
                            item.SceneName
                    )
                    .ToList()
                ?? new List<ScenePickerItem>();


            ScenesListBox.ItemsSource =
                sceneList;


            if (!string.IsNullOrWhiteSpace(
                currentScene))
            {
                var currentItem =
                    sceneList.FirstOrDefault(
                        item =>
                            item.SceneName ==
                            currentScene
                    );

                if (currentItem != null)
                {
                    ScenesListBox.SelectedItem =
                        currentItem;

                    ScenesListBox.ScrollIntoView(
                        currentItem
                    );
                }
            }
        }


        private void ApplyLocalization()
        {
            Title =
                LocalizationManager.Get(
                    "SelectScene"
                );

            TitleText.Text =
                LocalizationManager.Get(
                    "SelectScene"
                );

            DescriptionText.Text =
                LocalizationManager.Get(
                    "ChooseSceneForSlot"
                );

            ClearSlotButton.Content =
                LocalizationManager.Get(
                    "ClearSlot"
                );

            CancelButton.Content =
                LocalizationManager.Get(
                    "Cancel"
                );

            SelectButton.Content =
                LocalizationManager.Get(
                    "Select"
                );
        }


        private void Select_Click(
            object sender,
            RoutedEventArgs e)
        {
            ConfirmSelection();
        }


        private void Cancel_Click(
            object sender,
            RoutedEventArgs e)
        {
            DialogResult =
                false;
        }


        private void ScenesListBox_MouseDoubleClick(
            object sender,
            MouseButtonEventArgs e)
        {
            ConfirmSelection();
        }


        private void ConfirmSelection()
        {
            if (!(ScenesListBox.SelectedItem
                is ScenePickerItem item))
            {
                return;
            }

            if (!item.IsAvailable)
            {
                return;
            }

            SelectedScene =
                item.SceneName;

            DialogResult =
                true;
        }



        public bool ClearRequested
        {
            get;
            private set;
        }


        private void ClearSlot_Click(
            object sender,
            RoutedEventArgs e)
        {
            ClearRequested =
                true;

            SelectedScene =
                null;

            DialogResult =
                true;
        }


    }
}
