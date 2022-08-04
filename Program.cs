using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Quartz;
using Quartz.Impl;
using Quartz.Impl.Triggers;
using Quartz.Logging;
using UPS_Tracking.DataContext;
using UPS_Tracking.IDataContext;
using UPS_Tracking.Model;
using System.Linq;
using System.Net.Mail;
using System.Net;

namespace UPS_Tracking
{
    public class Program
    {
        [DllImport("Kernel32")]
        private static extern bool SetConsoleCtrlHandler(SetConsoleCtrlEventHandler handler, bool add);


        private delegate bool SetConsoleCtrlEventHandler(CtrlType sig);

        private enum CtrlType
        {
            CTRL_C_EVENT = 0,
            CTRL_BREAK_EVENT = 1,
            CTRL_CLOSE_EVENT = 2,
            CTRL_LOGOFF_EVENT = 5,
            CTRL_SHUTDOWN_EVENT = 6
        }
        private static bool Handler(CtrlType signal)
        {
            switch (signal)
            {
                case CtrlType.CTRL_BREAK_EVENT:
                    sendAlertMessage("Data Sync App BREAK", "03162574896");
                    sendAlertMessage("Data Sync App BREAK", "03454998740");
                    return false;
                case CtrlType.CTRL_C_EVENT:
                    sendAlertMessage("Data Sync App CLOSE", "03162574896");
                    sendAlertMessage("Data Sync App CLOSE", "03454998740");
                    return false;
                case CtrlType.CTRL_LOGOFF_EVENT:
                    sendAlertMessage("Data Sync App LOGOFF", "03162574896");
                    sendAlertMessage("Data Sync App LOGOFF", "03454998740");
                    return false;
                case CtrlType.CTRL_SHUTDOWN_EVENT:
                    sendAlertMessage("Data Sync App SHUTDOWN", "03162574896");
                    sendAlertMessage("Data Sync App SHUTDOWN", "03454998740");
                    return false;
                case CtrlType.CTRL_CLOSE_EVENT:
                    sendAlertMessage("Data Sync App CLOSE", "03162574896");
                    sendAlertMessage("Data Sync App CLOSE", "03454998740");
                    return false;
                default:
                    return false;
            }
        }

        public static bool sendAlertMessage(string msg , string contactNo)
        {
            var allowSMS = ConfigurationManager.AppSettings.Get("SendSMSAlert");
            if (allowSMS == "true")
            {
                var client = new HttpClient();

                client.DefaultRequestHeaders.Accept.Clear();
                SmsLogModel smsModel = new SmsLogModel();
                smsModel.Host = "its";
                smsModel.UserName = "process_alert";
                smsModel.Password = "09393";
                smsModel.Message = msg;
                smsModel.MobileNo = contactNo;

                var json = JsonConvert.SerializeObject(smsModel);
                var data = new StringContent(json, Encoding.UTF8, "application/json");

                var rs = client.PostAsync("http://172.16.0.10/leop/api/sms/sendsms", data);
                return rs.Result.IsSuccessStatusCode;
            }
            else
            {
                return true;
            }

        }

        private static async Task Main(string[] args)
        {

          //  Register the handler For SMS Alert

            SetConsoleCtrlHandler(Handler, true);


            LogProvider.SetCurrentLogProvider(new ConsoleLogProvider());

            // Grab the Scheduler instance from the Factory
            StdSchedulerFactory factory = new StdSchedulerFactory();
            IScheduler scheduler = await factory.GetScheduler();

            // and start it off
            await scheduler.Start();

            // define the job and tie it to our HelloJob class
            IJobDetail job1 = JobBuilder.Create<HelloJob>()
                .WithIdentity("job1")
                .Build();

            // Trigger the job to run now, and then repeat every 10 seconds
            ITrigger trigger1 = TriggerBuilder.Create()
                .WithIdentity("trigger1")
                .StartNow()
                .WithSchedule(CronScheduleBuilder.DailyAtHourAndMinute(22, 0))
                .Build();

            IJobDetail job3 = JobBuilder.Create<HelloJob>()
                .WithIdentity("job3")
                .Build();
            ITrigger trigger3 = TriggerBuilder.Create()
                .WithIdentity("trigger3")
                .StartNow()
                .WithSchedule(CronScheduleBuilder.DailyAtHourAndMinute(7, 0))
                .Build();

            IJobDetail job4 = JobBuilder.Create<HelloJob>()
                .WithIdentity("job4")
                .Build();
            ITrigger trigger4 = TriggerBuilder.Create()
                .WithIdentity("trigger4")
                .StartNow()
                .WithSchedule(CronScheduleBuilder.DailyAtHourAndMinute(16, 0))
                .Build();

            IJobDetail job2 = JobBuilder.Create<EShipUpdateDestinations>().WithIdentity("Job2").Build();
            ITrigger trigger2 = TriggerBuilder.Create()
                .WithIdentity("trigger2")
                .StartNow()
                .WithSimpleSchedule(x => x.WithIntervalInMinutes(10).RepeatForever())
                .Build();


            IJobDetail pmsjob = JobBuilder.Create<PMSRegularPickups>()
                .WithIdentity("pmsjob")
                .Build();
            ITrigger pmsTrigger = TriggerBuilder.Create()
                .WithIdentity("pmsTrigger")
                .StartNow()
                // .WithSchedule(CronScheduleBuilder.DailyAtHourAndMinute(11,41))
                .WithSimpleSchedule(x => x.WithIntervalInMinutes(20).RepeatForever())
                .Build();

            IJobDetail pmsClientsjob = JobBuilder.Create<PMSClientsUpdate>()
                .WithIdentity("pmsClientsjob")
                .Build();
            ITrigger pmsClientsTrigger = TriggerBuilder.Create()
                .WithIdentity("pmsClientsTrigger")
                .StartNow()
                .WithSimpleSchedule(x => x.WithIntervalInMinutes(15).RepeatForever())
                .Build();


            IJobDetail eshipSeqjob = JobBuilder.Create<EShipCourierSequence>()
                .WithIdentity("eshipSeqjob")
                .Build();
            ITrigger eshipSeqTrigger = TriggerBuilder.Create()
                .WithIdentity("eshipSeqTrigger")
                .StartNow()
                .WithSimpleSchedule(x => x.WithIntervalInMinutes(10).RepeatForever())
                .Build();


            IJobDetail synclientsjob = JobBuilder.Create<ClientsSyncFinance>()
                .WithIdentity("synclientsjob")
                .Build();
            ITrigger synclientsTrigger = TriggerBuilder.Create()
                .WithIdentity("synclientsTrigger")
                .StartNow()
                .WithSimpleSchedule(x => x.WithIntervalInMinutes(180).RepeatForever())
                .Build();

            IJobDetail replicationStatusJob = JobBuilder.Create<ReplicationStatusReport>()
             .WithIdentity("replicationStatusJob")
             .Build();
            ITrigger replicationStatusTrigger = TriggerBuilder.Create()
                .WithIdentity("replicationStatusTrigger")
                .StartNow()
                .WithSimpleSchedule(x => x.WithIntervalInMinutes(5).RepeatForever())
                .Build();

            IJobDetail eshipEmailJob = JobBuilder.Create<EShipEmail>()
             .WithIdentity("eshipEmailJob")
             .Build();
            ITrigger eshipEmailTrigger = TriggerBuilder.Create()
                .WithIdentity("eshipEmailTrigger")
                .StartNow()
                .WithSimpleSchedule(x => x.WithIntervalInMinutes(15).RepeatForever())
                .Build();


            IJobDetail eshipBillingEmailJob = JobBuilder.Create<EShipSecondAlertEmail>()
             .WithIdentity("eshipBillingEmailJob")
             .Build();
            ITrigger eshipBillingEmailTrigger = TriggerBuilder.Create()
                .WithIdentity("eshipBillingEmailTrigger")
                .StartNow()
               // .WithSchedule(CronScheduleBuilder.DailyAtHourAndMinute(16, 00))
               .WithSimpleSchedule(x => x.WithIntervalInMinutes(5).RepeatForever())
                .Build();


            //Tell quartz to schedule the job using our trigger
            // UPS
            //await scheduler.ScheduleJob(job1, trigger1);
            //await scheduler.ScheduleJob(job3, trigger3);
            //await scheduler.ScheduleJob(job4, trigger4);



            //await scheduler.ScheduleJob(job2, trigger2);
            //await scheduler.ScheduleJob(pmsClientsjob, pmsClientsTrigger);
            //await scheduler.ScheduleJob(pmsjob, pmsTrigger);

            ////  await scheduler.ScheduleJob(eshipSeqjob, eshipSeqTrigger);  not used

            //await scheduler.ScheduleJob(synclientsjob, synclientsTrigger);

            //await scheduler.ScheduleJob(replicationStatusJob, replicationStatusTrigger);

            //await scheduler.ScheduleJob(eshipEmailJob, eshipEmailTrigger);

            await scheduler.ScheduleJob(eshipBillingEmailJob, eshipBillingEmailTrigger);

            Console.ReadKey();
        }

        // simple log provider to get something to the console
        private class ConsoleLogProvider : ILogProvider
        {
            public Logger GetLogger(string name)
            {
                return (level, func, exception, parameters) =>
                {
                    if (level >= LogLevel.Info && func != null)
                    {
                        Console.WriteLine("[" + DateTime.Now.ToLongTimeString() + "] [" + level + "] " + func(), parameters);
                    }
                    return true;
                };
            }

            public IDisposable OpenNestedContext(string message)
            {
                throw new NotImplementedException();
            }

            public IDisposable OpenMappedContext(string key, object value, bool destructure = false)
            {
                throw new NotImplementedException();
            }
            
        }
    }
    public class EShipUpdateDestinations : IJob
    {
        private static void LogMessageToFile(string msg, string filename = "LogUpdateDestinations.txt")
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, filename);

            System.IO.StreamWriter sw = System.IO.File.AppendText(path);


            try
            {
                string logLine = System.String.Format(
                    "{0:G}: {1}.", System.DateTime.Now, msg);
                sw.WriteLine(logLine);
            }
            finally
            {
                sw.Close();
            }
        }

        public async Task Execute(IJobExecutionContext context)
        {
            try
            {
                //await Console.Out.WriteLineAsync("Job from UPS Update Destination  Started!");
                //EShipUpdateBookingDestination eShip = new EShipUpdateBookingDestination();
                //var rs = await eShip.getCNWithDestination();

                //if (rs.Count > 0)
                //{
                //    foreach (var item in rs)
                //    {
                //        var update = eShip.updateDestinationOnBooking(item);
                //    }
                //}

                //LogMessageToFile("EShip Booking and Destination Execute Success " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));

                //await Console.Out.WriteLineAsync("EShip Booking and Destination Execute Success " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));


                #region Booking_plus_destination
                EShipUpdateBookingDestination eShip = new EShipUpdateBookingDestination();

                var eshipbooking = await eShip.GetEShipBooking();

                if (eshipbooking.Count > 0 && eshipbooking != null)
                {
                    var res = await eShip.Add_BankBooking(eshipbooking);
                    if (res)
                    {
                        
                        var rs = await eShip.getCNWithDestination();

                        if (rs.Count > 0)
                        {
                            foreach (var item in rs)
                            {
                                var update = eShip.updateDestinationOnBooking(item);
                            }
                        }

                        var flags = await eShip.update_eship_transFlag(eshipbooking);

                        LogMessageToFile(flags + "/" + eshipbooking.Count + " EShip Booking and Destination Execute Success " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));

                        await Console.Out.WriteLineAsync(flags + "/" + eshipbooking.Count + " EShip Booking and Destination Execute Success " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                    }
                    else
                    {
                        var flags = await eShip.update_eship_transFlag(eshipbooking);

                        LogMessageToFile("No Record Update for EShip booking at " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));

                        await Console.Out.WriteLineAsync("No Record Update for EShip booking at " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                    }

                }
                else
                {
                    LogMessageToFile("No Record Found for EShip booking at " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));

                    await Console.Out.WriteLineAsync("No Record Found for EShip booking at " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                }

                #endregion

            }
            catch (Exception ex)
            {
                Program.sendAlertMessage("EShip Booking and Destination Execute Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), "03162574896");

                Program.sendAlertMessage("EShip Booking and Destination Execute Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), "03454998740");

                Program.sendAlertMessage("EShip Booking and Destination Execute Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), "03183743628");

                LogMessageToFile("EShip Booking and Destination Execute Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                await Console.Out.WriteLineAsync("EShip Booking and Destination Execute  Ended!");
            }
        }
    }

    public class HelloJob : IJob
    {
        private static void LogMessageToFile(string msg, string filename = "LogUPSTracking.txt")
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, filename);

            System.IO.StreamWriter sw = System.IO.File.AppendText(path);


            try
            {
                string logLine = System.String.Format(
                    "{0:G}: {1}.", System.DateTime.Now, msg);
                sw.WriteLine(logLine);
            }
            finally
            {
                sw.Close();
            }
        }
        //public async Task Execute(IJobExecutionContext context)
        //{
        //    try
        //    {
        //        var URL = "https://onlinetools.ups.com/track/v1/details/";
        //        UPSTracking ups = new UPSTracking();
        //        await Console.Out.WriteLineAsync("Job from UPS Started!");
        //        var rs = await ups.getUPSAgentAWB();
        //        if (rs.Count >= 0)
        //        {
        //            foreach (var item in rs)
        //            {
        //                HttpClient client = new HttpClient();
        //                client.BaseAddress = new Uri(URL + item.AgentHAW_No);
        //                client.DefaultRequestHeaders.Accept.Add(
        //                new MediaTypeWithQualityHeaderValue("application/json"));
        //                client.DefaultRequestHeaders.Add("AccessLicenseNumber", "9D9E1291C82DB952");
        //                HttpResponseMessage response = client.GetAsync("").Result;
        //                if (response.IsSuccessStatusCode)
        //                {
        //                    var dataObjects = response.Content.ReadAsStringAsync();
        //                    var rsresponse = JsonConvert.DeserializeObject<UPSTrackingModel>(dataObjects.Result.ToString());
        //                    var rsinsert = await ups.setUPSTracking(item, rsresponse);
        //                }
        //            }
        //            LogMessageToFile("UPS Tracking Execute Success " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
        //            await Console.Out.WriteLineAsync("Job from UPS Ended!");

        //        }
        //    }
        //    catch(Exception ex)
        //    {
        //        LogMessageToFile("UPS Tracking Execute Error : "+ ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
        //        await Console.Out.WriteLineAsync("Job from UPS Ended!");
        //    }
           
            
        //}

        public async Task Execute(IJobExecutionContext context)
        {
            try
            {

                var URL = "https://onlinetools.ups.com/rest/Track";
                UPSTracking ups = new UPSTracking();
                await Console.Out.WriteLineAsync("Job from UPS Started!");
                var rs = await ups.getUPSAgentAWB();
                if (rs.Count >= 0)
                {
                    foreach (var item in rs)
                    {
                        try
                        {
                            UPSTrackingRequestModel request = new UPSTrackingRequestModel()
                            {
                                UPSSecurity = new UPSSecurity
                                {
                                    UsernameToken = new UsernameToken
                                    {
                                        Username = "89W383API",
                                        Password = "Password@123"
                                    },
                                    ServiceAccessToken = new ServiceAccessToken
                                    {
                                        AccessLicenseNumber = "9D9E1291C82DB952"
                                    }
                                },
                                TrackRequest = new TrackRequest
                                {
                                    Request = new Request
                                    {
                                        RequestOption = "1",
                                        TransactionReference = new TransactionReference
                                        {
                                            CustomerContext = "Test"
                                        }
                                    },
                                    InquiryNumber = item.AgentHAW_No
                                }

                            };
                            string json = JsonConvert.SerializeObject(request);
                            StringContent data = new StringContent(json, Encoding.UTF8, "application/json");
                            HttpClient client = new HttpClient();
                            client.BaseAddress = new Uri(URL);
                            client.DefaultRequestHeaders.Accept.Add(
                            new MediaTypeWithQualityHeaderValue("application/json"));
                            HttpResponseMessage response = client.PostAsync(URL, data).Result;
                            if (response.IsSuccessStatusCode)
                            {
                                var dataObjects = response.Content.ReadAsStringAsync();
                                var rsresponse = JsonConvert.DeserializeObject<UPSTrackingResponseModel>(dataObjects.Result.ToString());
                                var rsinsert = await ups.setUPSTrack(item, rsresponse);
                            }

                        }
                        catch (Exception ex)
                        {
                            LogMessageToFile("UPS Tracking Execute Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                            await Console.Out.WriteLineAsync("Error in UPS AWB# "+item.AgentHAW_No + " - " + ex.Message.ToString());
                        }
                    }
                }
                LogMessageToFile("UPS Tracking Execute Success " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                await Console.Out.WriteLineAsync("Job from UPS Ended!");
            }
            catch (Exception ex)
            {
                Program.sendAlertMessage("UPS Tracking Execute Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), "03162574896");

                Program.sendAlertMessage("UPS Tracking Execute Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), "03454998740");

                Program.sendAlertMessage("UPS Tracking Execute Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), "03183743628");

                LogMessageToFile("UPS Tracking Execute Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                await Console.Out.WriteLineAsync("Job from UPS Ended!");
            }
        }
    }

    public class PMSRegularPickups : IJob
    {
        private static void LogMessageToFile(string msg, string filename = "PMSRegularPickups.txt")
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, filename);

            System.IO.StreamWriter sw = System.IO.File.AppendText(path);


            try
            {
                string logLine = System.String.Format(
                    "{0:G}: {1}.", System.DateTime.Now, msg);
                sw.WriteLine(logLine);
            }
            finally
            {
                sw.Close();
            }
        }

        public async Task Execute(IJobExecutionContext context)
        {
            try
            {
                PickupRepo pick = new PickupRepo();
                //  var rs = await pick.CreateRegularPickups();
                var day = DateTime.Now.DayOfWeek.ToString();

                var flag = await pick.getProcessHistory(DateTime.Now.ToString("yyyy-MM-dd"));

                if(flag == 0)
                {
                     var calendarList = await pick.getTodaysCalendar(day);
                     // var calendarList = new List<CallPickupModel>();

                    if (calendarList != null && calendarList.Count > 0)
                    {
                        foreach (var item in calendarList)
                        {
                            try
                            {
                                item.current_status = string.IsNullOrWhiteSpace(item.courier_id) ? 6 : 2;

                                var rs = await pick.CreateRegularPickups(item);
                                if (rs)
                                {
                                    LogMessageToFile("Successfully Created Pickup of Calendar ID : " + item.calendar_id + " , Day : " + day + " , Client ID : " + item.ClientId + " , ClientName : " + item.ClientName);
                                    await Console.Out.WriteLineAsync("Successfully Created Pickup of Calendar ID : " + item.calendar_id + " , Day : " + day + " , Client ID : " + item.ClientId + " , ClientName : " + item.ClientName);
                                }
                                else
                                {
                                    LogMessageToFile("No Data for Pickup of Calendar ID : " + item.calendar_id + " , Day : " + day + " , Client ID : " + item.ClientId + " , ClientName : " + item.ClientName);
                                    await Console.Out.WriteLineAsync("No Data for Pickup of Calendar ID : " + item.calendar_id + " , Day : " + day + " , Client ID : " + item.ClientId + " , ClientName : " + item.ClientName);
                                }
                            }
                            catch (Exception ex)
                            {
                                LogMessageToFile("Error in Calendar ID : " + item.calendar_id + " , Day : " + day + " , Client ID : " + item.ClientId + " , ClientName : " + item.ClientName);
                                await Console.Out.WriteLineAsync("Error in Calendar ID : " + item.calendar_id + " , Day : " + day + " , Client ID : " + item.ClientId + " , ClientName : " + item.ClientName);
                            }
                        }

                    }

                    await pick.updateProcessHistory("PMS", "RegPickups", DateTime.Now.ToString("yyyy-MM-dd"));

                    await Console.Out.WriteLineAsync("PMS Process Completed !!!");
                }
                else
                {
                    await Console.Out.WriteLineAsync("PMS Already Processed !!!");
                }
                
            }
            catch (Exception ex)
            {
                Program.sendAlertMessage("PMS Regular Pickup Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), "03162574896");

                Program.sendAlertMessage("PMS Regular Pickup Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), "03454998740");

                Program.sendAlertMessage("PMS Regular Pickup Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), "03183743628");

                LogMessageToFile("PMS Regular Pickup Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                await Console.Out.WriteLineAsync("PMS Regular Pickup Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
            }
        }
    }


    public class PMSClientsUpdate : IJob
    {
        private static void LogMessageToFile(string msg, string filename = "PMSRegularPickups.txt")
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, filename);

            System.IO.StreamWriter sw = System.IO.File.AppendText(path);


            try
            {
                string logLine = System.String.Format(
                    "{0:G}: {1}.", System.DateTime.Now, msg);
                sw.WriteLine(logLine);
            }
            finally
            {
                sw.Close();
            }
        }

        public async Task Execute(IJobExecutionContext context)
        {
            try
            {
                PickupRepo pick = new PickupRepo();
                var inactive_clients = await pick.getInActiveClients();
                var rows = await pick.updatePMSClientStatus(inactive_clients);
                if (rows > 0)
                {
                    LogMessageToFile("PMS clients successfully updated");
                    await Console.Out.WriteLineAsync("PMS clients successfully updated");
                }
                else
                {
                    LogMessageToFile("PMS clients already updated");
                    await Console.Out.WriteLineAsync("PMS clients already updated");
                }

            }
            catch (Exception ex)
            {
                Program.sendAlertMessage("PMS clients Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), "03162574896");

                Program.sendAlertMessage("PMS clients Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), "03454998740");

                Program.sendAlertMessage("PMS clients Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), "03183743628");

                LogMessageToFile("PMS clients Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                await Console.Out.WriteLineAsync("PMS clients Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
            }
        }
    }
    public class EShipCourierSequence : IJob
    {
        private static void LogMessageToFile(string msg, string filename = "EShipCourierSequence.txt")
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, filename);

            System.IO.StreamWriter sw = System.IO.File.AppendText(path);


            try
            {
                string logLine = System.String.Format(
                    "{0:G}: {1}.", System.DateTime.Now, msg);
                sw.WriteLine(logLine);
            }
            finally
            {
                sw.Close();
            }
        }

        public async Task Execute(IJobExecutionContext context)
        {
            try
            {
                EShipUpdateBookingDestination eShip = new EShipUpdateBookingDestination();
                var couriers = await eShip.GetEShipCouriers();
                foreach (var item in couriers) 
                {
                    try
                    {

                        var rs = await eShip.SyncEShipCourierSequence(item);
                        LogMessageToFile(rs + " rows updated of Courier No : " + item.cour_code + " at " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                        await Console.Out.WriteLineAsync(rs + " rows updated of Courier No : " + item.cour_code + " at " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                        
                    }
                    catch (Exception ex)
                    {
                        LogMessageToFile("Error in sequence of Courier No : " + item.cour_code + " at " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                        await Console.Out.WriteLineAsync("Error in sequence of Courier No : " + item.cour_code + " at " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                    }
                }

            }
            catch (Exception ex)
            {
                Program.sendAlertMessage("EShip Sequence Update Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), "03162574896");

                Program.sendAlertMessage("EShip Sequence Update Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), "03454998740");

                Program.sendAlertMessage("EShip Sequence Update Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), "03183743628");

                LogMessageToFile("EShip Sequence Update Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                await Console.Out.WriteLineAsync("EShip Sequence Update Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
            }
        }
    }


    public class ClientsSyncFinance : IJob
    {
        private static void LogMessageToFile(string msg, string filename = "ClientsSyncInFinance.txt")
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, filename);

            System.IO.StreamWriter sw = System.IO.File.AppendText(path);


            try
            {
                string logLine = System.String.Format(
                    "{0:G}: {1}.", System.DateTime.Now, msg);
                sw.WriteLine(logLine);
            }
            finally
            {
                sw.Close();
            }
        }

        public async Task Execute(IJobExecutionContext context)
        {
            try
            {
                UPSTracking repo = new UPSTracking();
                var cList = await repo.getClientsFromBilling();

                var rs = await repo.SyncNewClientsInFinance(cList);

                if (rs > 0)
                {
                    LogMessageToFile(rs + " new clients synced in Finance at " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                    await Console.Out.WriteLineAsync(rs + " new clients synced in Finance at " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));

                }
                else 
                {
                    LogMessageToFile("No clients to sync at " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                    await Console.Out.WriteLineAsync("No clients to sync at " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                }

            }
            catch (Exception ex)
            {
                Program.sendAlertMessage("ClientsSyncInFinance Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), "03162574896");

                Program.sendAlertMessage("ClientsSyncInFinance Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), "03454998740");

                Program.sendAlertMessage("ClientsSyncInFinance Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), "03183743628");

                LogMessageToFile("ClientsSyncInFinance Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                await Console.Out.WriteLineAsync("ClientsSyncInFinance Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
            }
        }
    }


    public class ReplicationStatusReport : IJob
    {
        private static void LogMessageToFile(string msg, string filename = "ReplicationStatusReport.txt")
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, filename);

            System.IO.StreamWriter sw = System.IO.File.AppendText(path);

            
            try
            {
                string logLine = System.String.Format(
                    "{0:G}: {1}.", System.DateTime.Now, msg);
                sw.WriteLine(logLine);

                
            }
            finally
            {
                sw.Close();
            }
        }

        public async Task Execute(IJobExecutionContext context)
        {
            try
            {

                ReplicationStatusRepo repo = new ReplicationStatusRepo();
                List<ReplicationTableModel> list = new List<ReplicationTableModel>();
                string[] servers = { "Mis", "MisOld" , "LeopardConnectionCentral" };

                var tables = await repo.getTables();

                foreach (var t in tables)
                {
                    var centralRecords = await repo.getCurrentTableRecords(t.table_id, "LeopardConnectionCentral");

                    foreach (var s in servers)
                    {
                        
                        var model = new ReplicationTableModel()
                        {
                            table_id = t.table_id,
                            table_code = t.table_code,
                            server_name = s == "LeopardConnectionCentral" ? "Central_Server" : s == "Mis" ? "MIS_Unix" : "MIS_Windows",
                            total_records = s == "LeopardConnectionCentral" ? centralRecords : await repo.getCurrentTableRecords(t.table_id,s),
                            difference = centralRecords

                        };

                        model.difference = model.difference - model.total_records;
                        model.color = model.difference == 0 ? "Green" : model.difference < 1000 ? "Blue" : "Red";

                        list.Add(model);
                    }
                }

                var rowsAffected = await repo.saveStatus(list);

                if (rowsAffected > 0)
                {
                    LogMessageToFile("Replication Status Updated at " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                    await Console.Out.WriteLineAsync("Replication Status Updated at " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));

                }
                else
                {
                    LogMessageToFile("Unable to update Replication Status at " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                    await Console.Out.WriteLineAsync("Unable to update Replication Status at " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                }
            }
            catch (Exception ex)
            {
                Program.sendAlertMessage("ReplicationStatusReport Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), "03162574896");

                Program.sendAlertMessage("ReplicationStatusReport Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), "03454998740");

                Program.sendAlertMessage("ReplicationStatusReport Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), "03228989654");

                Program.sendAlertMessage("ReplicationStatusReport Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), "03183743628");

                LogMessageToFile("ReplicationStatusReport Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                await Console.Out.WriteLineAsync("ReplicationStatusReport Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
            }
        }
    }

    public class EShipEmail : IJob
    {
        private static void LogMessageToFile(string msg, string filename = "EShipEmail.txt")
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, filename);

            System.IO.StreamWriter sw = System.IO.File.AppendText(path);


            try
            {
                string logLine = System.String.Format(
                    "{0:G}: {1}.", System.DateTime.Now, msg);
                sw.WriteLine(logLine);


            }
            finally
            {
                sw.Close();
            }
        }

        public async Task Execute(IJobExecutionContext context)
        {
            try
            {
                EShipUpdateBookingDestination eShip = new EShipUpdateBookingDestination();

                var unsentData = await eShip.getDataForEmails();

                // BILLING PROFILE USED FROM NOW - 20-April-2022
                //   var shipperEmails = await eShip.getShipperEmails();

                if (unsentData != null && unsentData.Any())
                {
                    foreach (var item in unsentData.GroupBy(x => new { x.Client_Id, x.Station_Id }))
                    {
                        // BILLING PROFILE USED FROM NOW - 20-April-2022
                       // var toEmailList = shipperEmails.Where(x => x.client_id == Convert.ToInt32(item.Key.Client_Id) && x.station_id == Convert.ToInt32(item.Key.Station_Id)).ToList();

                        if (true)
                        {
                            try
                            {
                                // BILLING PROFILE USED FROM NOW - 20-April-2022
                                //foreach (var cn in item)
                                //{

                                //    cn.Client_Id = toEmailList.FirstOrDefault().client_id.ToString();
                                //    cn.Shipper_Name = toEmailList.FirstOrDefault().shipper_name;
                                //    cn.Email = toEmailList.FirstOrDefault().email;

                                //}

                                var t = SendEShipEmails(item.OrderBy(x=>x.Cn_Number).ToList(),"","");
                                t.Wait();
                                if (t.IsCompleted && !t.IsFaulted && !t.IsCanceled)
                                {
                                    await eShip.markEmailSent(item.ToList());
                                    LogMessageToFile("EShip email successfully sent to client : " + item.Key.Client_Id + " and station : " + item.Key.Station_Id + " at " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                                    await Console.Out.WriteLineAsync("EShip email successfully sent to client : " + item.Key.Client_Id + " and station : " + item.Key.Station_Id + " at " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                                }
                                else
                                {
                                    await eShip.markEmailSent(item.ToList());

                                    await SendEShipEmails(item.OrderBy(x => x.Cn_Number).ToList(), $@"<b>UNABLE TO SENT EMAIL TO BELOW CUSTOMER</b><br><br>", "EShip Email Failed : " + item.FirstOrDefault().Email);

                                    item.FirstOrDefault().Remarks = "UNABLE TO SENT EMAIL TO BELOW CUSTOMER";
                                    await eShip.logFailureEmails(item.FirstOrDefault());

                                    LogMessageToFile("EShip email unsuccessful of client : " + item.Key.Client_Id + " and station : " + item.Key.Station_Id + " at " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                                    await Console.Out.WriteLineAsync("EShip email unsuccessful of client : " + item.Key.Client_Id + " and station : " + item.Key.Station_Id + " at " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                                }
                            }
                            catch(Exception ex)
                            {
                                await eShip.markEmailSent(item.ToList());
                                
                                await SendEShipEmails(item.OrderBy(x => x.Cn_Number).ToList(), $@"<b>" + ex.InnerException.Message + $@"</b><br><br>", "EShip Email Failed : "+ item.FirstOrDefault().Email);

                                item.FirstOrDefault().Remarks = ex.InnerException.Message;
                                await eShip.logFailureEmails(item.FirstOrDefault());

                                LogMessageToFile("EShip email error : "+ex.InnerException.Message+" of client : " + item.Key.Client_Id + " and station : " + item.Key.Station_Id + " at " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                                await Console.Out.WriteLineAsync("EShip email error : " + ex.InnerException.Message + " of client : " + item.Key.Client_Id + " and station : " + item.Key.Station_Id + " at " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                            }

                        }
                        else
                        {
                            LogMessageToFile("Email not set of client : " + item.Key.Client_Id + " and station : " + item.Key.Station_Id + " at " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                          //  await Console.Out.WriteLineAsync("Email not set of client : " + item.Key.Client_Id + " and station : " + item.Key.Station_Id + " at " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                        }


                    }
                }
                else
                {
                  //  LogMessageToFile("No unsent email found at " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                  //  await Console.Out.WriteLineAsync("No unsent email found at " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                }
                
            }
            catch (Exception ex)
            {
                //Program.sendAlertMessage("EShip Emails Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), "03162574896");

                //Program.sendAlertMessage("EShip Emails Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), "03454998740");

                //Program.sendAlertMessage("EShip Emails Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), "03183743628");

                LogMessageToFile("EShip Emails Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                await Console.Out.WriteLineAsync("EShip Emails Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
            }
        }

        public async Task SendEShipEmails(List<BankBooking> model , string errormsg , string errorsubject)
        {
            DateTime bookingdate = Convert.ToDateTime(model.FirstOrDefault().Booking_Date);
            var rows = "";
            var EmailToSent = "";

            var counter = 1;
            foreach (var i in model)
            {
                EmailToSent = i.Email;
                rows += $@"
                <tr>
                <td>{counter}</td>
                <td>{i.Cn_Number}</td>
                <td>{i.Origin}</td>
                <td>{i.Destination}</td>
                <td>{bookingdate.ToString("dd-MM-yyyy")}</td>
                <td>{i.Shipment}</td>
                <td>{i.Pcs}</td>
                <td>{i.Customer_Name}</td>
                <td>{i.Reference_No}</td>
                </tr>";

                counter++;
            }


            var header = errormsg +  $@"Dear Customer <b>" + model.FirstOrDefault().Client_Id + @" - " + model.FirstOrDefault().Shipper_Name + @"</b> !<br>
Please find attached receipt(s). of consignments booked on " + bookingdate.ToString("ddMMM") + "'" + bookingdate.ToString("yyyy") + @" by our staff ("+model.FirstOrDefault().Cour_Id+@") and summary below for your record.
In case of any query please consult your sale person or you can call at 021-111-300-786.";


            var html = $@"{header}
                                <br><br>
                                <table border='1'>
                                    <thead>
                                        <tr>
                                            <th>S.No</th>
                                            <th>CN</th>
                                            <th>Origin</th>
                                            <th>Destination</th>                                          
                                            <th>Booking Date</th>
                                            <th>Service</th>
                                            <th>Pcs</th>
                                            <th>Consignee</th>
                                            <th>Ref #</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        {rows}
                                    </tbody>
                                </table>
                                <br>
                                <br>
                                <p><b>Disclaimer:</b> Information being sent you is for your ready reference only and may differ from our final invoice due to necessary maintenance of this activity.</p>";

            var subject = "Eshipbooking Detail Summary: Acc_no : " + model.FirstOrDefault().Client_Id + " BookingDate : " + bookingdate.ToString("dd-MM-yyyy");


            bool EnableDemoEmail = Convert.ToBoolean(ConfigurationManager.AppSettings["EnableDemoEmail"]);

            if (EnableDemoEmail)
            {
                 await SendEmail("saad.nayyer@leopardscourier.com", html, subject, ccemails: "sqa@leopardscourier.com,umer.ahmed@leopardscourier.com");
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(errorsubject))
                {
                    await SendEmail("asif@leopardscourier.com,mailreceiving.khi@leopardscourier.com", html, errorsubject, bccmails: "sqa@leopardscourier.com,umer.ahmed@leopardscourier.com");
                }
                else
                {
                    await SendEmail(EmailToSent, html, subject, bccmails: "umer.ahmed@leopardscourier.com,asif@leopardscourier.com,mailreceiving.khi@leopardscourier.com,sqa@leopardscourier.com");
                }

            }
        }

        public async Task SendEmail(string emailAddress, string html, string subject = null, AlternateView alternateViewHtml = null, Attachment file = null, string bccmails = null, string ccemails = null)
        {
            MailMessage mail = new MailMessage();
            mail.To.Add(emailAddress);
            mail.From = new MailAddress(ConfigurationManager.AppSettings["Email"].ToString());
            mail.Subject = string.IsNullOrEmpty(subject) ? ConfigurationManager.AppSettings["Subject"].ToString() : subject;

            if (!string.IsNullOrEmpty(bccmails))
            {
                if (bccmails.Contains(","))
                {
                    bccmails.Split(',').ToList().ForEach(x =>
                    {
                        mail.Bcc.Add(new MailAddress(x));
                    });
                }
                else
                {
                    mail.Bcc.Add(new MailAddress(bccmails));
                }
            }

            if (!string.IsNullOrEmpty(ccemails))
            {
                if (ccemails.Contains(","))
                {
                    ccemails.Split(',').ToList().ForEach(x =>
                    {
                        mail.CC.Add(new MailAddress(x));
                    });
                }
                else
                {
                    mail.CC.Add(new MailAddress(ccemails));
                }
            }

            mail.IsBodyHtml = true;
            SmtpClient smtp = new SmtpClient();
            smtp.Host = ConfigurationManager.AppSettings["Host"].ToString();
            smtp.Credentials = new NetworkCredential
                 (ConfigurationManager.AppSettings["Email"].ToString(), ConfigurationManager.AppSettings["Password"].ToString());
            smtp.Port = 587;
            if (alternateViewHtml != null) mail.AlternateViews.Add(alternateViewHtml);
            if (file != null) mail.Attachments.Add(file);

            string body = html;
            mail.Body = body;
            smtp.EnableSsl = false;

            try
            {
                await smtp.SendMailAsync(mail);

            }
            catch (Exception)
            {
                throw;
            }
        }
    
    }

    public class EShipSecondAlertEmail : IJob
    {
        private static void LogMessageToFile(string msg, string filename = "EShipSecondAlertEmail.txt")
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, filename);

            System.IO.StreamWriter sw = System.IO.File.AppendText(path);


            try
            {
                string logLine = System.String.Format(
                    "{0:G}: {1}.", System.DateTime.Now, msg);
                sw.WriteLine(logLine);


            }
            finally
            {
                sw.Close();
            }
        }

        public async Task Execute(IJobExecutionContext context)
        {
            try
            {
                EShipUpdateBookingDestination eShip = new EShipUpdateBookingDestination();

                var unsentData = await eShip.getBillingDataForEmails();


                if (unsentData != null && unsentData.Any())
                {
                    foreach (var item in unsentData.GroupBy(x => new { x.Client_Id, x.Station_Id }))
                    {

                        if (true)
                        {
                            try
                            {
                                var t = SendEShipEmails(item.OrderBy(x => x.Cn_Number).ToList(), "", "");
                                t.Wait();
                                if (t.IsCompleted && !t.IsFaulted && !t.IsCanceled)
                                {
                                    LogMessageToFile("EShip email successfully sent to client : " + item.Key.Client_Id + " and station : " + item.Key.Station_Id + " at " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                                    await Console.Out.WriteLineAsync("EShip email successfully sent to client : " + item.Key.Client_Id + " and station : " + item.Key.Station_Id + " at " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                                }
                                else
                                {
                                    await SendEShipEmails(item.OrderBy(x => x.Cn_Number).ToList(), $@"<b>UNABLE TO SENT BILLING EMAIL TO BELOW CUSTOMER</b><br><br>", "EShip Billing Email Failed : " + item.FirstOrDefault().Email);

                                    item.FirstOrDefault().Remarks = "UNABLE TO SENT BILLING EMAIL TO BELOW CUSTOMER";
                                    await eShip.logFailureEmails(item.FirstOrDefault());

                                    LogMessageToFile("EShip email unsuccessful of client : " + item.Key.Client_Id + " and station : " + item.Key.Station_Id + " at " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                                    await Console.Out.WriteLineAsync("EShip email unsuccessful of client : " + item.Key.Client_Id + " and station : " + item.Key.Station_Id + " at " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                                }
                            }
                            catch (Exception ex)
                            {

                                await SendEShipEmails(item.OrderBy(x => x.Cn_Number).ToList(), $@"<b>" + ex.InnerException.Message + $@"</b><br><br>", "EShip Billing Email Failed : " + item.FirstOrDefault().Email);

                                item.FirstOrDefault().Remarks = ex.InnerException.Message;
                                await eShip.logFailureEmails(item.FirstOrDefault());

                                LogMessageToFile("EShip email error : " + ex.InnerException.Message + " of client : " + item.Key.Client_Id + " and station : " + item.Key.Station_Id + " at " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                                await Console.Out.WriteLineAsync("EShip email error : " + ex.InnerException.Message + " of client : " + item.Key.Client_Id + " and station : " + item.Key.Station_Id + " at " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                            }

                        }
                        else
                        {
                            LogMessageToFile("Email not set of client : " + item.Key.Client_Id + " and station : " + item.Key.Station_Id + " at " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                           
                        }


                    }
                }
                else
                {

                }

            }
            catch (Exception ex)
            {

                LogMessageToFile("EShip Emails Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                await Console.Out.WriteLineAsync("EShip Emails Error : " + ex.Message + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
            }
        }

        public async Task SendEShipEmails(List<BankBooking> model, string errormsg, string errorsubject)
        {
            DateTime bookingdate = Convert.ToDateTime(model.FirstOrDefault().Booking_Date);
            var rows = "";
            var EmailToSent = "";

            var counter = 1;
            foreach (var i in model)
            {
                EmailToSent = i.Email;
                rows += $@"
                <tr>
                <td>{counter}</td>
                <td>{i.Cn_Number}</td>
                <td>{i.Origin}</td>
                <td>{i.Destination}</td>
                <td>{bookingdate.ToString("dd-MM-yyyy")}</td>
                <td>{i.Shipment}</td>
                <td>{i.Pcs}</td>
                <td>{i.Weight}</td>
                <td>{i.Customer_Name}</td>
                <td>{i.Reference_No}</td>
                <td>{i.Status}</td>
                </tr>";

                counter++;
            }


            var header = errormsg + $@"Dear Customer <b>" + model.FirstOrDefault().Client_Id + @" - " + model.FirstOrDefault().Shipper_Name + @"</b> !<br>
Please find attached receipt(s). of consignments booked on " + bookingdate.ToString("ddMMM") + "'" + bookingdate.ToString("yyyy") + @" by our staff (" + model.FirstOrDefault().Cour_Id + @") and summary below for your record.
In case of any query please consult your sale person or you can call at 021-111-300-786.";


            var html = $@"{header}
                                <br><br>
                                <table border='1'>
                                    <thead>
                                        <tr>
                                            <th>S.No</th>
                                            <th>CN</th>
                                            <th>Origin</th>
                                            <th>Destination</th>                                          
                                            <th>Booking Date</th>
                                            <th>Service</th>
                                            <th>Pcs</th>
                                            <th>Weight (Gram)</th>
                                            <th>Consignee</th>
                                            <th>Ref #</th>
                                            <th>Status</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        {rows}
                                    </tbody>
                                </table>
                                <br>
                                <br>
                                <p><b>Disclaimer:</b> Information being sent you is for your ready reference only and may differ from our final invoice due to necessary maintenance of this activity.</p>";

            var subject = "Eship Billing Detail Summary: Acc_no : " + model.FirstOrDefault().Client_Id + " BookingDate : " + bookingdate.ToString("dd-MM-yyyy");


            bool EnableDemoEmail = Convert.ToBoolean(ConfigurationManager.AppSettings["EnableDemoEmail"]);

            if (EnableDemoEmail)
            {
                await SendEmail("saad.nayyer@leopardscourier.com", html, subject, ccemails: "sqa@leopardscourier.com,umer.ahmed@leopardscourier.com,rehan.wahab@leopardscourier.com");
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(errorsubject))
                {
                    await SendEmail("asif@leopardscourier.com,mailreceiving.khi@leopardscourier.com", html, errorsubject, bccmails: "sqa@leopardscourier.com,umer.ahmed@leopardscourier.com");
                }
                else
                {
                    await SendEmail(EmailToSent, html, subject, bccmails: "umer.ahmed@leopardscourier.com,asif@leopardscourier.com,mailreceiving.khi@leopardscourier.com,sqa@leopardscourier.com");
                }

            }
        }

        public async Task SendEmail(string emailAddress, string html, string subject = null, AlternateView alternateViewHtml = null, Attachment file = null, string bccmails = null, string ccemails = null)
        {
            MailMessage mail = new MailMessage();
            mail.To.Add(emailAddress);
            mail.From = new MailAddress(ConfigurationManager.AppSettings["Email"].ToString());
            mail.Subject = string.IsNullOrEmpty(subject) ? ConfigurationManager.AppSettings["Subject"].ToString() : subject;

            if (!string.IsNullOrEmpty(bccmails))
            {
                if (bccmails.Contains(","))
                {
                    bccmails.Split(',').ToList().ForEach(x =>
                    {
                        mail.Bcc.Add(new MailAddress(x));
                    });
                }
                else
                {
                    mail.Bcc.Add(new MailAddress(bccmails));
                }
            }

            if (!string.IsNullOrEmpty(ccemails))
            {
                if (ccemails.Contains(","))
                {
                    ccemails.Split(',').ToList().ForEach(x =>
                    {
                        mail.CC.Add(new MailAddress(x));
                    });
                }
                else
                {
                    mail.CC.Add(new MailAddress(ccemails));
                }
            }

            mail.IsBodyHtml = true;
            SmtpClient smtp = new SmtpClient();
            smtp.Host = ConfigurationManager.AppSettings["Host"].ToString();
            smtp.Credentials = new NetworkCredential
                 (ConfigurationManager.AppSettings["Email"].ToString(), ConfigurationManager.AppSettings["Password"].ToString());
            smtp.Port = 587;
            if (alternateViewHtml != null) mail.AlternateViews.Add(alternateViewHtml);
            if (file != null) mail.Attachments.Add(file);

            string body = html;
            mail.Body = body;
            smtp.EnableSsl = false;

            try
            {
                await smtp.SendMailAsync(mail);

            }
            catch (Exception)
            {
                throw;
            }
        }


    }
}
