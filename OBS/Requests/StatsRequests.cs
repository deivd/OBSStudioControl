namespace OBSStudioControl.OBS.Requests
{
    public static class StatsRequests
    {
        public static string GetStats()
        {
            OBSRequest request =
                new OBSRequest("GetStats");

            return request.ToJson();
        }
    }
}