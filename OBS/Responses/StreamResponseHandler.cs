using Newtonsoft.Json.Linq;

namespace OBSStudioControl.OBS.Responses
{
    public static class StreamResponseHandler
    {
        public static StreamStatusResponse ParseStreamStatus(
            JToken responseData)
        {
            if (responseData == null)
                return null;

            return responseData.ToObject<StreamStatusResponse>();
        }
    }
}