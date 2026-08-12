namespace OBSStudioControl.OBS.Models
{
    public class OBSAuthentication
    {
        public string challenge { get; set; }

        public string salt { get; set; }
    }
}