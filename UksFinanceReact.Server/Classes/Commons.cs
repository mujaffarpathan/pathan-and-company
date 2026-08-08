using Newtonsoft.Json.Linq;
using RestSharp;


namespace UksFinanceReact.Server.Classes
{
    public class WhatsAppMessageModel()
    {
        public bool IsError { get; set; }
        public string Message { get; set; }
        public string Status { get; set; }
        public string MessageId { get; set; }
    }
    public class Commons
    {
        public async Task<WhatsAppMessageModel> sendWhatsApp(string mobile,string msg) 
        {
           // return new WhatsAppMessageModel { IsError = false, Message = "message", MessageId = "json[requestid]".ToString(), Status = "status" };

            var request = new RestRequest("wapp/v2/api/send", Method.Get);
            var myParams = new {apikey = "cd7776565df3472c860809bd20b1153c",  mobile="91"+mobile,msg, };
            foreach (var property in myParams.GetType().GetProperties()) { request.AddParameter(property.Name.ToString(), property.GetValue(myParams).ToString()); }

            var response = await new RestClient("http://api.iconicsolution.co.in").ExecuteAsync(request);
            if (response.IsSuccessful)
            {
                var json = JObject.Parse(response.Content);

                if (json != null)
                {
                    string status = (json["status"] ?? "").ToString(), 
                        message = (json["errormsg"] ?? "").ToString();
                    int statuscode = Convert.ToInt32((json["statuscode"] ?? "0").ToString());

                    switch (status)
                    {//{"status":"success","msg":"submitted successfully","statuscode":200,"requestid":"vuDtXV1cQyXdI7","msgcount":1,"msgcost":1,"balance":0}
                        //msgcount = Convert.ToInt32((json["msgcount"] ?? "0").ToString())
                        case "success": return new WhatsAppMessageModel { IsError = false, Message = message, MessageId = json["requestid"].ToString(), Status = status }; break;
                        case "error": return new WhatsAppMessageModel { IsError = true, Message = message, Status = status }; break;
                        default: return new WhatsAppMessageModel { IsError = true, Message = "Message sending failed" }; break;
                    }
                }
                else return new WhatsAppMessageModel { IsError = true, Message = "Message not sent" };
            }
            else
            {
                return new WhatsAppMessageModel { IsError = true, Message = "Message not sent" };
                //return Ok(new { status = false, msg = $"Error: {response.StatusCode} - {response.Content}" });
            }
        }
    }
}
