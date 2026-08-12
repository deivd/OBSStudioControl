namespace OBSStudioControl.OBS.Requests
{
    public static class RecordingRequests
    {
        public static string GetRecordStatus()
        {
            OBSRequest request =
                new OBSRequest("GetRecordStatus");

            return request.ToJson();
        }

        public static string StartRecord()
        {
            OBSRequest request =
                new OBSRequest("StartRecord");

            return request.ToJson();
        }

        public static string StopRecord()
        {
            OBSRequest request =
                new OBSRequest("StopRecord");

            return request.ToJson();
        }

        public static string PauseRecord()
        {
            OBSRequest request =
                new OBSRequest("PauseRecord");

            return request.ToJson();
        }

        public static string ResumeRecord()
        {
            OBSRequest request =
                new OBSRequest("ResumeRecord");

            return request.ToJson();
        }



    }

}