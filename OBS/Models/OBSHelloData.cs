namespace OBSStudioControl.OBS.Models
{
    public class OBSHelloData
    {
        public string obsStudioVersion { get; set; }

        public string obsWebSocketVersion { get; set; }

        public int rpcVersion { get; set; }

        public OBSAuthentication authentication { get; set; }
    }
}