using Newtonsoft.Json.Linq;

namespace OBSStudioControl.OBS.Responses
{
    public static class StatsResponseHandler
    {
        public static StatsResponse ParseStats(
            JToken responseData)
        {
            if (responseData == null)
                return null;

            return responseData.ToObject<StatsResponse>();
        }
    }
}