using System;
using Newtonsoft.Json;

namespace OBSStudioControl.OBS.Requests
{
    public class OBSRequest
    {
        public int op { get; set; } = 6;

        public OBSRequestData d { get; set; }


        public OBSRequest(string requestType)
        {
            d = new OBSRequestData
            {
                requestType = requestType,
                requestId = Guid.NewGuid().ToString()
            };
        }


        public string ToJson()
        {
            return JsonConvert.SerializeObject(this);
        }
    }


    public class OBSRequestData
    {
        public string requestType { get; set; }

        public string requestId { get; set; }
    }
}