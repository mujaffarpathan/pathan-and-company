using System.Reflection.Metadata.Ecma335;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using RestSharp;
using UksFinanceReact.Server.Classes;
using UksFinanceReact.Server.Data;
using OfficeOpenXml;

namespace UksFinanceReact.Server.Controllers.finance
{
    [Route("api/")]
    [ApiController]
    public class MonthlyCustomerController(FinanceContext db) : ControllerBase
    {

        public class monthlycustomer
        {
            public int? Id { get; set; }
            public string partyName { get; set; }
            public string caseNo { get; set; }
            public string gstNo { get; set; }
            public List<string> mobileNo { get; set; } // Changed to List<string>
        }
        [HttpPost("add-monthly-customer")]
        public IActionResult SaveCustomer([FromBody] monthlycustomer m)
        {
            try
            {
                // Check if it's a new customer
                if (m.Id == null)
                {
                    // Create and save the customer
                    var newCustomer = new TblMonthlyCustomer
                    {
                        Id = nextMonthlyId(),
                        CaseNo = m.caseNo,
                        PartyName = m.partyName,
                        GstNo = m.gstNo,
                        IsActive = true,
                    };

                    db.TblMonthlyCustomers.Add(newCustomer);
                    db.SaveChanges();

                    // Save the mobile numbers to TblContacts
                    int id = nextMonthlyContact();
                    if (m.mobileNo != null && m.mobileNo.Count > 0)
                    {
                        foreach (var number in m.mobileNo)
                        {
                            db.TblMonthlyContacts.Add(new TblMonthlyContact
                            {
                                ContactId=id++,
                                CustomerId = newCustomer.Id,
                                MobileNo = number,
                                IsPrimaryContact=true,
                                CreatedAt=DateTime.Now
                                
                            });
                        }
                        db.SaveChanges();
                    }
                }
                else
                {
                    // Update existing customer
                    var existingCustomer = db.TblMonthlyCustomers.Single(x => x.Id == m.Id);
                    existingCustomer.CaseNo = m.caseNo;
                    existingCustomer.PartyName = m.partyName;
                    existingCustomer.GstNo = m.gstNo;
                    db.SaveChanges();

                    // Update the contacts
                    var existingContacts = db.TblMonthlyContacts.Where(x => x.CustomerId == m.Id).ToList();

                    // Remove old contacts
                    db.TblMonthlyContacts.RemoveRange(existingContacts);
                    int id = nextMonthlyContact();
                    // Add updated contacts
                    if (m.mobileNo != null && m.mobileNo.Count > 0)
                    {
                        foreach (var number in m.mobileNo)
                        {
                            db.TblMonthlyContacts.Add(new TblMonthlyContact
                            {
                                ContactId = id++,
                                CustomerId = m.Id,
                                MobileNo = number,
                                IsPrimaryContact = true,
                                CreatedAt = DateTime.Now
                            });
                        }
                        db.SaveChanges();
                    }
                }

                return Ok(new { e = false, msg = "Data saved successfully" });
            }
            catch (Exception ex)
            {
                return Ok(new { e = true, msg = "Error: " + ex.Message });
            }
        }


        int nextMonthlyId ()  { try { return db.TblMonthlyCustomers.Max(x => x.Id) + 1; } catch { return 1; } }
        int nextMonthlyContact ()  { try { return db.TblMonthlyContacts.Max(x => x.ContactId) + 1; } catch { return 1; } }

        [HttpGet("monthly-customer-list")]
        public object GetEnquiry()
        {
            var q = HttpContext.Request.Query;
            double size = Convert.ToDouble(q["size"].ToString()),
                page = Convert.ToDouble(q["page"].ToString());
            var v = db.TblMonthlyCustomers.Where(customer => customer.IsActive == true)
                     .GroupJoin(
                         db.TblMonthlyContacts, // Second table (contacts)
                         customer => customer.Id, // Primary key from TblMonthlyCustomers
                         contact => contact.CustomerId, // Foreign key from TblCustomerContacts
                         (customer, contacts) => new
                         {
                             id = customer.Id,
                             caseNo = customer.CaseNo,
                             partyName = customer.PartyName,
                             gstNo = customer.GstNo,
                             mobileNumbers = contacts.Select(c => c.MobileNo).ToList() // Get all mobile numbers for the customer
                         }
     )
     .ToList();

            double rows = v.Count();
            int lastPage = Convert.ToInt32(Math.Ceiling(rows / size));
            string from = q["from"], to = q["to"];
            //from date todate filter
           // if (from != null && to != null && from != "" && to != "") v = v.Where(x => x.Date2 != null && x.Date2.Value.Date >= DateTime.ParseExact(from, "dd/MM/yyyy", null) && x.Date2.Value.Date <= DateTime.ParseExact(to, "dd/MM/yyyy", null)).ToList();
            string agentId = q["agentId"];
            string areaId = q["areaId"];
            //from date todate filter
            //if (from != "" && to != "") v = v.Where(x => x.Date2 != null && x.Date2.Value.Date >= DateTime.ParseExact(from, "dd/MM/yyyy", null) && x.Date2.Value.Date <= DateTime.ParseExact(to, "dd/MM/yyyy", null)).ToList();
           // if (agentId != null && agentId != "0" && agentId != "") v = v.Where(x => x.agentId != null && x.agentId == Convert.ToInt32(agentId)).ToList();
           // if (areaId != null && areaId != "0" && areaId != "") v = v.Where(x => x.areaId != null && x.areaId == Convert.ToInt32(areaId)).ToList();

            //filter
            int c = q.Count / 3;
            for (int i = 0; i < c; i++)
            {
                string f = q["filter[" + i + "][field]"].ToString();
                if (!f.IsNullOrEmpty())
                {
                    string filterType = q["filter[" + i + "][type]"].ToString(),
                    filterValue = q["filter[" + i + "][value]"].ToString();
                    if (f == "caseNo")
                    {
                        v = v.Where(x => x.caseNo.Contains(filterValue, StringComparison.CurrentCultureIgnoreCase)).ToList();
                    }
                    else if (f == "partyName")
                    {
                        v = v.Where(x => x.partyName.Contains(filterValue, StringComparison.CurrentCultureIgnoreCase)).ToList();
                    }
                    lastPage = Convert.ToInt32(Math.Ceiling(v.Count() / size));
                }
            }

            //sort
            string sortField = q["sort[0][field]"].ToString();
            if (!sortField.IsNullOrEmpty())
            {
                string sortDir = q["sort[0][dir]"].ToString();
                //if (sortDir == "asc")
                //{
                //    v = [.. v.OrderBy(x => x.Name)];
                //}
                //else
                //{
                //    v = [.. v.OrderByDescending(x => x.Name)];
                //}
            }

            //select
            int skip = (Convert.ToInt32(page) - 1) * Convert.ToInt32(size);
            v = [.. v.Skip(skip).Take(Convert.ToInt32(size))];

            return new { last_page = lastPage, data = v };
        }

        //inactive customer
        [HttpGet("inactive-customer/{id}")]
        public IActionResult SaveInactive(int id)
        {
            try
            {
                var v = db.TblMonthlyCustomers.Where(x => x.Id == id).Single();
                v.IsActive = false;
                var c = db.TblMonthlyContacts.Where(x => x.CustomerId == id).ToList();
                foreach(var i in c)
                {
                    i.IsPrimaryContact = false;
                }
                db.SaveChanges();

                return Ok(new { e = false, msg = "Party is Inactive Successfully" });
            }
            catch (Exception ex) { return Ok(new { e = true, msg = "Error Occur" + ex.Message }); }
        }
        //active the customer customer
        [HttpGet("active-customer/{id}")]
        public IActionResult SaveActive(int id)
        {
            try
            {
                var v = db.TblMonthlyCustomers.Where(x => x.Id == id).Single();
                v.IsActive = true;
                var c = db.TblMonthlyContacts.Where(x => x.CustomerId == id).ToList();
                foreach (var i in c)
                {
                    i.IsPrimaryContact = true;
                }
                db.SaveChanges();

                return Ok(new { e = false, msg = "Party is Active Successfully" });
            }
            catch (Exception ex) { return Ok(new { e = true, msg = "Error Occur" + ex.Message }); }
        }
        //Inactive customer List
        [HttpGet("monthly-inactive-list")]
        public object GetInactiveEnquiry()
        {
            var q = HttpContext.Request.Query;
            double size = Convert.ToDouble(q["size"].ToString()),
                page = Convert.ToDouble(q["page"].ToString());
            var v = db.TblMonthlyCustomers
                    .Where(customer => customer.IsActive==false) // Filter customers where isActive is false
                    .GroupJoin(
                        db.TblMonthlyContacts, // Second table (contacts)
                        customer => customer.Id, // Primary key from TblMonthlyCustomers
                        contact => contact.CustomerId, // Foreign key from TblMonthlyContacts
                        (customer, contacts) => new
                        {
                            id = customer.Id,
                            caseNo = customer.CaseNo,
                            partyName = customer.PartyName,
                            gstNo = customer.GstNo,
                            mobileNumbers = contacts.Select(c => c.MobileNo).ToList() // Get all mobile numbers for the customer
                        }
                    )
                    .ToList();

            double rows = v.Count();
            int lastPage = Convert.ToInt32(Math.Ceiling(rows / size));
            string from = q["from"], to = q["to"];
            //from date todate filter
            // if (from != null && to != null && from != "" && to != "") v = v.Where(x => x.Date2 != null && x.Date2.Value.Date >= DateTime.ParseExact(from, "dd/MM/yyyy", null) && x.Date2.Value.Date <= DateTime.ParseExact(to, "dd/MM/yyyy", null)).ToList();
            string agentId = q["agentId"];
            string areaId = q["areaId"];
            //from date todate filter
            //if (from != "" && to != "") v = v.Where(x => x.Date2 != null && x.Date2.Value.Date >= DateTime.ParseExact(from, "dd/MM/yyyy", null) && x.Date2.Value.Date <= DateTime.ParseExact(to, "dd/MM/yyyy", null)).ToList();
            // if (agentId != null && agentId != "0" && agentId != "") v = v.Where(x => x.agentId != null && x.agentId == Convert.ToInt32(agentId)).ToList();
            // if (areaId != null && areaId != "0" && areaId != "") v = v.Where(x => x.areaId != null && x.areaId == Convert.ToInt32(areaId)).ToList();

            //filter
            int c = q.Count / 3;
            for (int i = 0; i < c; i++)
            {
                string f = q["filter[" + i + "][field]"].ToString();
                if (!f.IsNullOrEmpty())
                {
                    string filterType = q["filter[" + i + "][type]"].ToString(),
                    filterValue = q["filter[" + i + "][value]"].ToString();
                    if (f == "caseNo")
                    {
                        v = v.Where(x => x.caseNo.Contains(filterValue, StringComparison.CurrentCultureIgnoreCase)).ToList();
                    }
                    else if (f == "partyName")
                    {
                        v = v.Where(x => x.partyName.Contains(filterValue, StringComparison.CurrentCultureIgnoreCase)).ToList();
                    }
                    lastPage = Convert.ToInt32(Math.Ceiling(v.Count() / size));
                }
            }

            //sort
            string sortField = q["sort[0][field]"].ToString();
            if (!sortField.IsNullOrEmpty())
            {
                string sortDir = q["sort[0][dir]"].ToString();
                //if (sortDir == "asc")
                //{
                //    v = [.. v.OrderBy(x => x.Name)];
                //}
                //else
                //{
                //    v = [.. v.OrderByDescending(x => x.Name)];
                //}
            }

            //select
            int skip = (Convert.ToInt32(page) - 1) * Convert.ToInt32(size);
            v = [.. v.Skip(skip).Take(Convert.ToInt32(size))];

            return new { last_page = lastPage, data = v };
        }


        [HttpGet("customergetbyid/{id}")]
        public IActionResult CustomergetById(int id)
        {
            var customer = db.TblMonthlyCustomers
                .Where(x => x.Id == id)
                .Select(i => new
                {
                    i.Id,
                    i.CaseNo,
                    i.PartyName,
                    i.GstNo,
                    MobileNumbers = db.TblMonthlyContacts
                        .Where(c => c.CustomerId == i.Id)
                        .Select(c => c.MobileNo) // Keep numbers as an array
                        .ToList()
                })
                .SingleOrDefault();

            if (customer == null)
                return NotFound(new { message = "Customer not found" });

            return Ok(customer); // Returns JSON where MobileNumbers is an array
        }
        [HttpDelete("delete-customer/{id}")]
        public IActionResult DeleteplanList(int id)
        {
            // Remove all related contacts
            var contacts = db.TblMonthlyContacts.Where(x => x.CustomerId == id).ToList();
            db.TblMonthlyContacts.RemoveRange(contacts);

            // Remove the customer record
            var customer = db.TblMonthlyCustomers.Single(x => x.Id == id);
            db.TblMonthlyCustomers.Remove(customer);

            // Save changes to the database
            db.SaveChanges();


            return Ok(new { e = false, msg = "Customer deleted successfully...!" });
        }




        //message list delever or not delevered

        [HttpGet("message-delevery-list")]
        public object GetMessageEnquiry()
        {
            var q = HttpContext.Request.Query;
            double size = Convert.ToDouble(q["size"].ToString()),
                page = Convert.ToDouble(q["page"].ToString());
            var currentMonth = DateTime.Now.Month;
            var currentYear = DateTime.Now.Year;

            var v = (from log in db.TblMonthlyMassageLogs
                     join contact in db.TblMonthlyContacts
                     on log.ContactId equals contact.ContactId
                     join customer in db.TblMonthlyCustomers
                     on contact.CustomerId equals customer.Id
                     where log.IsVisited == false
                     select new
                     {
                         MessageId = log.MessageId,
                         ContactId = log.ContactId,
                         MobileNo = contact.MobileNo,
                         CustomerId = contact.CustomerId,
                         CaseNo = customer.CaseNo,
                         Name = customer.PartyName,
                         GstNo = customer.GstNo,
                         Date = log.MessageDate,
                         Status = log.DeliveryStatus
                     })
         .OrderByDescending(x => x.Date) // Specify the property explicitly
         .ToList();

            double rows = v.Count();
            int lastPage = Convert.ToInt32(Math.Ceiling(rows / size));
            string from = q["from"], to = q["to"];
            //from date todate filter
            if (from != null && to != null && from != "" && to != "") v = v.Where(x => x.Date != null && x.Date.Value.Date >= DateTime.ParseExact(from, "dd/MM/yyyy", null) && x.Date.Value.Date <= DateTime.ParseExact(to, "dd/MM/yyyy", null)).ToList();
            string agentId = q["agentId"];
            string areaId = q["areaId"];
            //from date todate filter
            //if (from != "" && to != "") v = v.Where(x => x.Date != null && x.Date.Value.Date >= DateTime.ParseExact(from, "dd/MM/yyyy", null) && x.Date.Value.Date <= DateTime.ParseExact(to, "dd/MM/yyyy", null)).ToList();
            // if (agentId != null && agentId != "0" && agentId != "") v = v.Where(x => x.agentId != null && x.agentId == Convert.ToInt32(agentId)).ToList();
            // if (areaId != null && areaId != "0" && areaId != "") v = v.Where(x => x.areaId != null && x.areaId == Convert.ToInt32(areaId)).ToList();

            //filter
            int c = q.Count / 3;
            for (int i = 0; i < c; i++)
            {
                string f = q["filter[" + i + "][field]"].ToString();
                if (!f.IsNullOrEmpty())
                {
                    string filterType = q["filter[" + i + "][type]"].ToString(),
                    filterValue = q["filter[" + i + "][value]"].ToString();
                    if (f == "caseNo")
                    {
                        v = v.Where(x => x.CaseNo.Contains(filterValue, StringComparison.CurrentCultureIgnoreCase)).ToList();
                    }
                    else if (f == "partyName")
                    {
                        v = v.Where(x => x.Name.Contains(filterValue, StringComparison.CurrentCultureIgnoreCase)).ToList();
                    }
                    lastPage = Convert.ToInt32(Math.Ceiling(v.Count() / size));
                }
            }

            //sort
            string sortField = q["sort[0][field]"].ToString();
            if (!sortField.IsNullOrEmpty())
            {
                string sortDir = q["sort[0][dir]"].ToString();
                //if (sortDir == "asc")
                //{
                //    v = [.. v.OrderBy(x => x.Name)];
                //}
                //else
                //{
                //    v = [.. v.OrderByDescending(x => x.Name)];
                //}
            }

            //select
            int skip = (Convert.ToInt32(page) - 1) * Convert.ToInt32(size);
            v = [.. v.Skip(skip).Take(Convert.ToInt32(size))];

            return new { last_page = lastPage, data = v };
        }


        //save visited
        [HttpGet("save-visited/{id}")]
        public IActionResult SaveVisitedData(int id)
        {
            try
            {
                var v = db.TblMonthlyMassageLogs.Where(x => x.MessageId == id).Single().CustomerId;
                var i=db.TblMonthlyMassageLogs.Where(x=>x.CustomerId==v).ToList();
                foreach (var x in i)
                {

                    x.VisitedDate = DateTime.Now;
                    x.IsVisited = true;
                    db.SaveChanges();
                }
                return Ok(new { e = false, msg = "Person is visited" });
            }
            catch(Exception e)
            {
                return Ok(new { e = true, msg = "error is occure: "+e.Message });
            }
        }

        //send Follow Up message
        [HttpGet("Send-followup-message/{messageId}")]
        public async Task<IActionResult> SendFolloupMessage(int messageId)
        {
            try
            {
                var messageData = db.TblMonthlyMassageLogs.Where(x => x.MessageId == messageId).Single();
                var contact = db.TblMonthlyContacts.Where(c => c.ContactId == messageData.ContactId).Select(x => new { x.MobileNo, x.ContactId }).Single();
                string msg = $"सन्माननीय महोदय,\n\n" +
             $"तुमच्या GST प्रक्रियेच्या संदर्भात आपणास यापूर्वी कळविले होते. अद्याप आपण आमच्या कार्यालयात भेट दिलेली नाही. " +
             $"कृपया अंतिम मुदतीपूर्वी लवकरात लवकर येऊन आपला GST रिटर्न भरा, अन्यथा उशिरामुळे आर्थिक दंड लागू होऊ शकतो.\n\n" +
             $"तुरंत कारवाई करावी ही विनंती!\n\n" +
             $"धन्यवाद!\n\n" +
             $"✦ पठाण अँड कंपनी ✦\n" +
             $"(वाहीदखान एस. पठाण - B.Com, GDC & A)\n" +
             $"📞 मोबाइल: 9850070826 / 8329612750";
                var r = await new Commons().sendWhatsApp(contact.MobileNo, msg);
                
                
               
                if (r.IsError)
                {
                    return Ok(new { e = true, msg = "error occure when message is send:" + r.Message });
                    
                }
                else
                {
                    messageData.ApiMessageId = r.MessageId;
                    var request = new RestRequest("wapp/api/report/bycampid", Method.Get);
                    var myParams = new { apikey = "cd7776565df3472c860809bd20b1153c", campid = r.MessageId };
                    foreach (var property in myParams.GetType().GetProperties()) { request.AddParameter(property.Name.ToString(), property.GetValue(myParams).ToString()); }
                    var response = await new RestClient("http://api.iconicsolution.co.in").ExecuteAsync(request);
                    // Deserialize the response
                    var responseData = JsonConvert.DeserializeObject<List<ResponseModel>>(response.Content);

                    if (responseData != null)
                    {
                        foreach (var item in responseData)
                        {
                            // Check if the status is NONWHATSAPP
                            if (item.Status == "NONWHATSAPP")
                            {
                                // Update the message status to "Failed" in the database
                                return Ok(new { e = false, msg = "The Number Is NoN whatsappp Number" });
                            }
                            else
                            {
                                var msgData = db.TblMonthlyMassageLogs.FirstOrDefault(m => m.MessageId == messageId);
                                if (msgData != null)
                                {
                                    msgData.MessageType = "Follow-Up";
                                    db.SaveChanges();
                                }
                            }
                        }
                    }
                   
                    return Ok(new { e = false, msg = "message send successfully" });
                }
            }
            catch(Exception ex)
            {
                return Ok(new { e = true, msg = "exception Occure" + ex.Message });
            }
        }
        public class ResponseModel
        {
            public string Date { get; set; }
            public string Msg { get; set; }
            public string CampName { get; set; }
            public string Mobile { get; set; }
            public string Status { get; set; }
        }
        // check message status
        [HttpGet("check-message-status")]
        public async Task<IActionResult> checkStatus()
        {
            try
            {
                var data = db.TblMonthlyMassageLogs.Where(x => x.DeliveryStatus == "PENDING").ToList();
                foreach (var item in data)
                {
                    var request = new RestRequest("wapp/api/report/bycampid", Method.Get);
                    var myParams = new { apikey = "cd7776565df3472c860809bd20b1153c", campid = item.ApiMessageId };
                    foreach (var property in myParams.GetType().GetProperties()) { request.AddParameter(property.Name.ToString(), property.GetValue(myParams).ToString()); }
                    var response = await new RestClient("http://api.iconicsolution.co.in").ExecuteAsync(request);
                    // Deserialize the response
                    var responseData = JsonConvert.DeserializeObject<List<ResponseModel>>(response.Content);
                    if (responseData != null)
                    {
                        foreach (var i in responseData)
                        {
                            // Check if the status is NONWHATSAPP
                            item.DeliveryStatus = i.Status;
                            db.SaveChanges();
                        }
                    }
                }

                return Ok(new {e=false,msg="updated"});
            }
            catch (Exception ex)
            {
                return Ok(new{e=true,msg= ex.Message});
            }
        }


        //visted List
        [HttpGet("visited-customer-list")]
        public object GetVisitedMessageEnquiry()
        {
            var q = HttpContext.Request.Query;
            double size = Convert.ToDouble(q["size"].ToString()),
                page = Convert.ToDouble(q["page"].ToString());
            var currentMonth = DateTime.Now.Month;
            var currentYear = DateTime.Now.Year;

            var v = (from log in db.TblMonthlyMassageLogs
                     join contact in db.TblMonthlyContacts
                     on log.ContactId equals contact.ContactId
                     join customer in db.TblMonthlyCustomers
                     on contact.CustomerId equals customer.Id
                     where log.IsVisited == true
                     select new
                     {
                         MessageId = log.MessageId,
                         ContactId = log.ContactId,
                         MobileNo = contact.MobileNo,
                         CustomerId = contact.CustomerId,
                         CaseNo = customer.CaseNo,
                         Name = customer.PartyName,
                         GstNo = customer.GstNo,
                         Status = log.DeliveryStatus,
                         VisitedDate= log.VisitedDate,
                         Date2= log.VisitedDate,
                     }).OrderByDescending(x=>x.Date2).ToList();

            double rows = v.Count();
            int lastPage = Convert.ToInt32(Math.Ceiling(rows / size));
            string from = q["from"], to = q["to"];
            //from date todate filter
             if (from != null && to != null && from != "" && to != "") v = v.Where(x => x.Date2 != null && x.Date2.Value.Date >= DateTime.ParseExact(from, "dd/MM/yyyy", null) && x.Date2.Value.Date <= DateTime.ParseExact(to, "dd/MM/yyyy", null)).ToList();
            string agentId = q["agentId"];
            string areaId = q["areaId"];
            //from date todate filter
            //if (from != "" && to != "") v = v.Where(x => x.Date2 != null && x.Date2.Value.Date >= DateTime.ParseExact(from, "dd/MM/yyyy", null) && x.Date2.Value.Date <= DateTime.ParseExact(to, "dd/MM/yyyy", null)).ToList();
            // if (agentId != null && agentId != "0" && agentId != "") v = v.Where(x => x.agentId != null && x.agentId == Convert.ToInt32(agentId)).ToList();
            // if (areaId != null && areaId != "0" && areaId != "") v = v.Where(x => x.areaId != null && x.areaId == Convert.ToInt32(areaId)).ToList();

            //filter
            int c = q.Count / 3;
            for (int i = 0; i < c; i++)
            {
                string f = q["filter[" + i + "][field]"].ToString();
                if (!f.IsNullOrEmpty())
                {
                    string filterType = q["filter[" + i + "][type]"].ToString(),
                    filterValue = q["filter[" + i + "][value]"].ToString();
                    if (f == "caseNo")
                    {
                        v = v.Where(x => x.CaseNo.Contains(filterValue, StringComparison.CurrentCultureIgnoreCase)).ToList();
                    }
                    else if (f == "partyName")
                    {
                        v = v.Where(x => x.Name.Contains(filterValue, StringComparison.CurrentCultureIgnoreCase)).ToList();
                    }
                    lastPage = Convert.ToInt32(Math.Ceiling(v.Count() / size));
                }
            }

            //sort
            string sortField = q["sort[0][field]"].ToString();
            if (!sortField.IsNullOrEmpty())
            {
                string sortDir = q["sort[0][dir]"].ToString();
                //if (sortDir == "asc")
                //{
                //    v = [.. v.OrderBy(x => x.Name)];
                //}
                //else
                //{
                //    v = [.. v.OrderByDescending(x => x.Name)];
                //}
            }

            //select
            int skip = (Convert.ToInt32(page) - 1) * Convert.ToInt32(size);
            v = [.. v.Skip(skip).Take(Convert.ToInt32(size))];

            return new { last_page = lastPage, data = v };
        }

        
        [HttpPost("upload-excel")]
        public async Task<IActionResult> UploadExcel(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { message = "No file uploaded!" });
            }

            // Ensure the file is an Excel file
            if (!file.FileName.EndsWith(".xlsx"))
            {
                return BadRequest(new { message = "Invalid file type! Please upload an Excel file (.xlsx)." });
            }

            try
            {
                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);
                    using (var package = new ExcelPackage(stream))
                    {
                        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                        var worksheet = package.Workbook.Worksheets[0]; // Get the first sheet
                        if (worksheet == null)
                        {
                            return BadRequest(new { message = "Invalid Excel file! No worksheet found." });
                        }

                        int rowCount = worksheet.Dimension?.Rows ?? 0; // Get row count
                        int colCount = worksheet.Dimension?.Columns ?? 0; // Get column count

                        // Check if the expected columns exist
                        if (colCount < 4)
                        {
                            return BadRequest(new { message = "Invalid Excel format! Expected columns: CaseNo, PartyName, GstNo, MobileNumbers." });
                        }

                        List<TblMonthlyCustomer> customers = new List<TblMonthlyCustomer>();
                        List<TblMonthlyContact> contacts = new List<TblMonthlyContact>();
                        int CustomerId = nextMonthlyId();
                        int ContactId = nextMonthlyContact();
                        for (int row = 2; row <= rowCount; row++) // Skip header row
                        {
                            var caseNo = worksheet.Cells[row, 1].Text.Trim();
                            var partyName = worksheet.Cells[row, 2].Text.Trim();
                            var gstNo = worksheet.Cells[row, 3].Text.Trim();
                           // var isActiveText = worksheet.Cells[row, 4].Text.Trim();
                            var mobileNumbers = worksheet.Cells[row, 4].Text.Trim(); // Comma-separated

                            // Validate required fields
                            if (string.IsNullOrEmpty(caseNo) || string.IsNullOrEmpty(partyName))
                            {
                                return BadRequest(new { message = $"Error in row {row}: CaseNo and PartyName are required!" });
                            }

                            // Convert isActive to boolean
                            //bool isActive = isActiveText.ToLower() == "true";

                            // Check if the customer already exists
                            var existingCustomer = db.TblMonthlyCustomers.FirstOrDefault(c => c.CaseNo == caseNo);
                            if (existingCustomer != null)
                            {
                                return BadRequest(new { message = $"Error: Customer with CaseNo {caseNo} already exists!" });
                            }

                            // Insert Customer
                            var newCustomer = new TblMonthlyCustomer
                            {
                                Id= CustomerId++,
                                CaseNo = caseNo,
                                PartyName = partyName,
                                GstNo = gstNo,
                                IsActive = true
                            };

                            db.TblMonthlyCustomers.Add(newCustomer);
                            await db.SaveChangesAsync(); // Save to get CustomerId

                            // Insert Mobile Numbers
                            if (!string.IsNullOrEmpty(mobileNumbers))
                            {
                                var numbers = mobileNumbers.Split(',').Select(n => n.Trim()).Distinct(); // Remove duplicates
                                foreach (var num in numbers)
                                {
                                    contacts.Add(new TblMonthlyContact
                                    {
                                        ContactId= ContactId++,
                                        CustomerId = newCustomer.Id,
                                        MobileNo = num,
                                        IsPrimaryContact = false,
                                        CreatedAt = DateTime.Now
                                    });
                                }
                            }
                        }

                        // Add contacts to database
                        if (contacts.Count > 0)
                        {
                            db.TblMonthlyContacts.AddRange(contacts);
                            await db.SaveChangesAsync();
                        }
                    }
                }

                return Ok(new { message = "Customers and contacts added successfully!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error processing file", error = ex.Message });
            }
        }


    }

}
