namespace OBSStudioControl.OBS.Requests
{
    public static class StreamRequests
    {
        public static string GetStreamStatus()
        {
            OBSRequest request =
                new OBSRequest("GetStreamStatus");

            return request.ToJson();
        }

        public static string StartStream()
        {
            OBSRequest request =
                new OBSRequest("StartStream");

            return request.ToJson();
        }

        public static string StopStream()
        {
            OBSRequest request =
                new OBSRequest("StopStream");

            return request.ToJson();
        }
    }
}