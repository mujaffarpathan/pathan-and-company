using DocumentFormat.OpenXml.Wordprocessing;
using System.Reflection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UksFinanceReact.Server.Classes;
using UksFinanceReact.Server.Data;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using RestSharp;
using static UksFinanceReact.Server.Controllers.finance.MonthlyCustomerController;

namespace UksFinanceReact.Server.Controllers.finance
{
    [Route("api/")]
    [ApiController]
    public class AutoMassageController(FinanceContext db) : ControllerBase
    {

        [HttpGet("monthly-auto-messages")]
        public async Task<IActionResult> SendMessagesToAllMonthlyCustomers()
        {
            // Fetch all customers
            var customers = db.TblMonthlyContacts.Where(x=>x.IsPrimaryContact==true)
                .Select(c => new { c.ContactId, c.MobileNo,c.CustomerId })
                .ToList();

            string msg = $"सन्माननीय महोदय,\n\n" +
             $"आपल्या GST प्रक्रियेसंदर्भात महत्त्वाची सूचना—कृपया लवकरात लवकर आमच्या कार्यालयात भेट द्या " +
             $"आणि अंतिम मुदतीपूर्वी आपला GST रिटर्न भरावा. विलंब टाळण्यासाठी कृपया त्वरित कारवाई करावी.\n\n" +
             $"धन्यवाद!\n\n" +
             $"✦ पठाण अँड कंपनी ✦\n" +
             $"(वाहीदखान एस. पठाण - B.Com, GDC & A)\n" +
             $"📞 मोबाइल: 9850070826 / 8329612750";

            int messageId = nextMessageId(); // Ensure thread-safe generation of IDs

                try
                {
                    foreach (var customer in customers)
                    {
                        // Handle multiple mobile numbers separated by commas
                        var mobileNumbers = customer.MobileNo?.Split(',').Select(m => m.Trim()).Where(m => !string.IsNullOrEmpty(m)) ?? new List<string>();

                        foreach (var mobileNo in mobileNumbers)
                        {
                            try
                            {
                                // Send SMS via WhatsApp API
                                var r = await new Commons().sendWhatsApp(mobileNo, msg);

                                if (r.IsError)
                                {
                                    // Log failed message
                                    db.TblMonthlyMassageLogs.Add(new TblMonthlyMassageLog
                                    {
                                        MessageId = messageId++,
                                        ContactId = customer.ContactId,
                                        MessageDate = DateTime.Now,
                                        MessageType = "Reminder",
                                        DeliveryStatus = "Failed",
                                        IsVisited = false,
                                        ApiMessageId=r.MessageId,
                                        CustomerId=customer.CustomerId,
                                    });
                                db.SaveChanges();
                            }
                                else
                                {
                                    // Check delivery status using the API
                                    var request = new RestRequest("wapp/api/report/bycampid", Method.Get);
                                    request.AddParameter("apikey", "cd7776565df3472c860809bd20b1153c");
                                    request.AddParameter("campid", r.MessageId);

                                    var response = await new RestClient("http://api.iconicsolution.co.in").ExecuteAsync(request);

                                    if (response.IsSuccessful)
                                    {
                                        var responseData = JsonConvert.DeserializeObject<List<ResponseModel>>(response.Content);

                                        if (responseData != null)
                                        {
                                            foreach (var item in responseData)
                                            {
                                                // Add message log based on the status
                                                db.TblMonthlyMassageLogs.Add(new TblMonthlyMassageLog
                                                {
                                                    MessageId = messageId++,
                                                    ContactId = customer.ContactId,
                                                    MessageDate = DateTime.Now,
                                                    MessageType = "Reminder",
                                                    DeliveryStatus = item.Status,
                                                    IsVisited = false,
                                                    ApiMessageId = r.MessageId,
                                                    CustomerId = customer.CustomerId,
                                                });
                                            db.SaveChanges();
                                        }
                                        }
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                // Log error for this mobile number
                                Console.WriteLine($"Error sending message to {mobileNo}: {ex.Message}");
                            }
                        }
                    }

                    // Commit transaction
                  
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error during message sending process: {ex.Message}");
                    return StatusCode(500, "An error occurred while sending messages.");
                }
            

            return Ok("Messages sent successfully.");
        }


        

        [HttpGet("quarterly-auto-messages")]
        public async Task<IActionResult> SendMessagesToAllQuarterlyCustomers()
        {
            var currentMonth = DateTime.Now.Month;

            if(currentMonth == 1 || currentMonth==4 || currentMonth==7 || currentMonth == 10)
            {

            // Fetch all customers
            var customers = db.TblQuarterlyContacts.Where(x => x.IsPrimaryContact == true)
                .Select(c => new { c.ContactId, c.MobileNo, c.CustomerId })
                .ToList();

            string msg = $"सन्माननीय महोदय,\n\n" +
             $"आपल्या GST प्रक्रियेसंदर्भात महत्त्वाची सूचना—कृपया लवकरात लवकर आमच्या कार्यालयात भेट द्या " +
             $"आणि अंतिम मुदतीपूर्वी आपला GST रिटर्न भरावा. विलंब टाळण्यासाठी कृपया त्वरित कारवाई करावी.\n\n" +
             $"धन्यवाद!\n\n" +
             $"✦ पठाण अँड कंपनी ✦\n" +
             $"(वाहीदखान एस. पठाण - B.Com, GDC & A)\n" +
             $"📞 मोबाइल: 9850070826 / 8329612750"; 

            int messageId = nextMessageIdQ(); // Ensure thread-safe generation of IDs

                try
                {
                    foreach (var customer in customers)
                    {
                        // Handle multiple mobile numbers separated by commas
                        var mobileNumbers = customer.MobileNo?.Split(',').Select(m => m.Trim()).Where(m => !string.IsNullOrEmpty(m)) ?? new List<string>();

                        foreach (var mobileNo in mobileNumbers)
                        {
                            try
                            {
                                // Send SMS via WhatsApp API
                                var r = await new Commons().sendWhatsApp(mobileNo, msg);

                                if (r.IsError)
                                {
                                    // Log failed message
                                    db.TblQuarterlyMassageLogs.Add(new TblQuarterlyMassageLog
                                    {
                                        MessageId = messageId++,
                                        ContactId = customer.ContactId,
                                        MessageDate = DateTime.Now,
                                        MessageType = "Reminder",
                                        DeliveryStatus = "Failed",
                                        IsVisited = false,
                                        ApiMessageId = r.MessageId,
                                        CustomerId = customer.CustomerId,
                                    });
                                    db.SaveChanges();
                                }
                                else
                                {
                                    // Check delivery status using the API
                                    var request = new RestRequest("wapp/api/report/bycampid", Method.Get);
                                    request.AddParameter("apikey", "cd7776565df3472c860809bd20b1153c");
                                    request.AddParameter("campid", r.MessageId);

                                    var response = await new RestClient("http://api.iconicsolution.co.in").ExecuteAsync(request);

                                    if (response.IsSuccessful)
                                    {
                                        var responseData = JsonConvert.DeserializeObject<List<ResponseModel>>(response.Content);

                                        if (responseData != null)
                                        {
                                            foreach (var item in responseData)
                                            {
                                                // Add message log based on the status
                                                db.TblQuarterlyMassageLogs.Add(new TblQuarterlyMassageLog
                                                {
                                                    MessageId = messageId++,
                                                    ContactId = customer.ContactId,
                                                    MessageDate = DateTime.Now,
                                                    MessageType = "Reminder",
                                                    DeliveryStatus = item.Status,
                                                    IsVisited = false,
                                                    ApiMessageId = r.MessageId,
                                                    CustomerId = customer.CustomerId,
                                                });
                                                db.SaveChanges();
                                            }
                                        }
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                // Log error for this mobile number
                                Console.WriteLine($"Error sending message to {mobileNo}: {ex.Message}");
                            }
                        }
                    }

                    // Commit transaction
                   
               ;
                    return Ok("Messages sent successfully.");
                    }
                catch (Exception ex)
                {
                   
                    Console.WriteLine($"Error during message sending process: {ex.Message}");
                    return StatusCode(500, "An error occurred while sending messages.");
                }
          

            

            }
            else
            {
                return Ok("this was not message month");
            }
        }


        [HttpGet("yearly-auto-messages")]
        public async Task<IActionResult> SendMessagesToAllYearlyCustomers()
        {
            // Fetch all customers
            var customers = db.TblYearlyContacts.Where(x => x.IsPrimaryContact == true)
                .Select(c => new { c.ContactId, c.MobileNo, c.CustomerId })
                .ToList();

            string msg = $"सन्माननीय महोदय,\n\n" +
             $"आपल्या Income Tax प्रक्रियेसंदर्भात महत्त्वाची सूचना—कृपया लवकरात लवकर आमच्या कार्यालयात भेट द्या " +
             $"आणि अंतिम मुदतीपूर्वी आपला GST रिटर्न भरावा. विलंब टाळण्यासाठी कृपया त्वरित कारवाई करावी.\n\n" +
             $"धन्यवाद!\n\n" +
             $"✦ पठाण अँड कंपनी ✦\n" +
             $"(वाहीदखान एस. पठाण - B.Com, GDC & A)\n" +
             $"📞 मोबाइल: 9850070826 / 8329612750";
            int messageId = nextMessageIdY(); // Ensure thread-safe generation of IDs

          
                try
                {
                    foreach (var customer in customers)
                    {
                        // Handle multiple mobile numbers separated by commas
                        var mobileNumbers = customer.MobileNo?.Split(',').Select(m => m.Trim()).Where(m => !string.IsNullOrEmpty(m)) ?? new List<string>();

                        foreach (var mobileNo in mobileNumbers)
                        {
                            try
                            {
                                // Send SMS via WhatsApp API
                                var r = await new Commons().sendWhatsApp(mobileNo, msg);

                                if (r.IsError)
                                {
                                    // Log failed message
                                    db.TblYearlyMassageLogs.Add(new TblYearlyMassageLog
                                    {
                                        MessageId = messageId++,
                                        ContactId = customer.ContactId,
                                        MessageDate = DateTime.Now,
                                        MessageType = "Reminder",
                                        DeliveryStatus = "Failed",
                                        IsVisited = false,
                                        ApiMessageId = r.MessageId,
                                        CustomerId = customer.CustomerId,
                                    });
                                // Commit transaction
                                db.SaveChanges();
                            }
                                else
                                {
                                    // Check delivery status using the API
                                    var request = new RestRequest("wapp/api/report/bycampid", Method.Get);
                                    request.AddParameter("apikey", "cd7776565df3472c860809bd20b1153c");
                                    request.AddParameter("campid", r.MessageId);

                                    var response = await new RestClient("http://api.iconicsolution.co.in").ExecuteAsync(request);

                                    if (response.IsSuccessful)
                                    {
                                        var responseData = JsonConvert.DeserializeObject<List<ResponseModel>>(response.Content);

                                        if (responseData != null)
                                        {
                                            foreach (var item in responseData)
                                            {
                                                // Add message log based on the status
                                                db.TblYearlyMassageLogs.Add(new TblYearlyMassageLog
                                                {
                                                    MessageId = messageId++,
                                                    ContactId = customer.ContactId,
                                                    MessageDate = DateTime.Now,
                                                    MessageType = "Reminder",
                                                    DeliveryStatus = item.Status,
                                                    IsVisited = false,
                                                    ApiMessageId = r.MessageId,
                                                    CustomerId = customer.CustomerId,
                                                });
                                            // Commit transaction
                                            db.SaveChanges();
                                        }
                                        }
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                // Log error for this mobile number
                                Console.WriteLine($"Error sending message to {mobileNo}: {ex.Message}");
                            }
                        }
                    }

                   
                   
                    return Ok("Messages sent successfully.");
                }
                catch (Exception ex)
                {
                    // Rollback on failure
                 
                    Console.WriteLine($"Error during message sending process: {ex.Message}");
                    return StatusCode(500, "An error occurred while sending messages.");
                }
            

            
        }


        int nextMessageId() { try { return db.TblMonthlyMassageLogs.Max(x => x.MessageId) + 1; } catch { return 1; } }
        int nextMessageIdQ() { try { return db.TblQuarterlyMassageLogs.Max(x => x.MessageId) + 1; } catch { return 1; } }
        int nextMessageIdY() { try { return db.TblYearlyMassageLogs.Max(x => x.MessageId) + 1; } catch { return 1; } }
    }
}

