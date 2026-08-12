using Newtonsoft.Json.Linq;

namespace OBSStudioControl.OBS.Responses
{
    public static class RecordingResponseHandler
    {
        public static RecordingStatusResponse ParseRecordingStatus(
            JToken responseData)
        {
            if (responseData == null)
                return null;

            return responseData.ToObject<RecordingStatusResponse>();
        }
    }
}