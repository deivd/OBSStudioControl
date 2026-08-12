namespace OBSStudioControl.UI.Dialogs
{
    public class ScenePickerItem
    {
        public string SceneName
        {
            get;
            set;
        }

        public bool IsAvailable
        {
            get;
            set;
        }

        public string StatusText
        {
            get;
            set;
        }

        public override string ToString()
        {
            return SceneName;
        }
    }
}