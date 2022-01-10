using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UPS_Tracking.IDataContext;
using Dapper;
using UPS_Tracking.Model;

namespace UPS_Tracking.DataContext
{
    public class UPSTracking: IUPSTracking
    {
     //   private MySqlConnection _con;
        private MySqlConnection _conCentral;
        public UPSTracking()
        {
          //  _con = new MySqlConnection(ConfigurationManager.ConnectionStrings["LeopardConnectionString"].ConnectionString);
            _conCentral = new MySqlConnection(ConfigurationManager.ConnectionStrings["LeopardConnectionCentral"].ConnectionString);
        }

        public async Task<List<ManifestingModel>> getUPSAgentAWB()
        {
            try
            {
                //                var query = @"SELECT h.`HAWBNo`,SUBSTRING(h.`HAWBNo`, 3) AS ShortHAWB,h.`MAWB`,h.`AgentHAW_No`,m.`AgentCode`,h.`ConsigneeCity` AS Destination,h.`ShipperCityTown` AS Origin FROM lcs_ref.`hawb` h
                //INNER JOIN lcs_ref.`mawb` m ON h.`MAWB` = m.`MAWB`
                //WHERE  m.`AgentCode`='UPS' AND h.`AgentHAW_No` IS NOT NULL AND
                //DATE(h.`ManifestDate`) <= DATE_SUB(CURDATE(), INTERVAL 34 DAY) AND h.`AgentHAW_No` IS NOT NULL;";
                //                var query = @"SELECT i.`status_type`,i.`status_code`,h.`HAWBNo`,SUBSTRING(h.`HAWBNo`, 3) AS ShortHAWB,h.`MAWB`,h.`AgentHAW_No`,m.`AgentCode`,h.`ConsigneeCity` AS Destination,h.`ShipperCityTown` AS Origin FROM lcs_ref.`hawb` h
                //                INNER JOIN lcs_ref.`mawb` m ON h.`MAWB` = m.`MAWB`
                //                LEFT JOIN 
                //(SELECT i.`CN_NUMBER`,i.`status_type`,i.`status_code`,MAX(CONCAT(i.`action_date`,' ',i.`action_time`)) AS ActionDateTime FROM lcs_ref.`track_detail_info` i GROUP BY i.`CN_NUMBER`) i
                //ON i.`CN_NUMBER`=h.`HAWBNo` 
                //                WHERE  m.`AgentCode`='UPS' AND h.`AgentHAW_No` IS NOT NULL 

                //                AND
                //                DATE(h.`ManifestDate`) <= DATE('2021-09-30')
                //                AND i.`status_type` IS NULL


                //UNION 


                //SELECT i.`status_type`,i.`status_code`,h.`HAWBNo`,SUBSTRING(h.`HAWBNo`, 3) AS ShortHAWB,h.`MAWB`,h.`AgentHAW_No`,m.`AgentCode`,h.`ConsigneeCity` AS Destination,h.`ShipperCityTown` AS Origin FROM lcs_ref.`hawb` h
                //                INNER JOIN lcs_ref.`mawb` m ON h.`MAWB` = m.`MAWB`
                //                LEFT JOIN 
                //(SELECT i.`CN_NUMBER`,i.`status_type`,i.`status_code`,MAX(CONCAT(i.`action_date`,' ',i.`action_time`)) AS ActionDateTime FROM lcs_ref.`track_detail_info` i GROUP BY i.`CN_NUMBER`) i
                //ON i.`CN_NUMBER`=h.`HAWBNo` 
                //                WHERE  m.`AgentCode`='UPS' AND h.`AgentHAW_No` IS NOT NULL 

                //                AND
                //                DATE(h.`ManifestDate`) <= DATE('2021-09-30')
                //                AND i.`status_type` NOT IN ('D')
                //                ;";
                var query = @"SELECT i.`status_type`,i.`status_code`,h.`HAWBNo`,SUBSTRING(h.`HAWBNo`, 3) AS ShortHAWB,h.`MAWB`,h.`AgentHAW_No`,m.`AgentCode`,h.`ConsigneeCity` AS Destination,h.`ShipperCityTown` AS Origin FROM lcs_ref.`hawb` h
                INNER JOIN lcs_ref.`mawb` m ON h.`MAWB` = m.`MAWB`
                LEFT JOIN 
(
SELECT idetail.*  FROM 
(SELECT id.`CN_NUMBER`,id.`status_type`,id.`status_code`,CONCAT(id.`action_date`,' ',id.`action_time`) AS ActionDateTime  FROM lcs_ref.`track_detail_info` id) idetail
INNER JOIN 
(SELECT im.`CN_NUMBER`,MAX(CONCAT(im.`action_date`,' ',im.`action_time`)) AS ActionDateTime FROM lcs_ref.`track_detail_info` im GROUP BY im.`CN_NUMBER`) imax
ON  imax.CN_NUMBER=idetail.CN_NUMBER AND  imax.ActionDateTime=idetail.ActionDateTime
) i
ON i.`CN_NUMBER`=h.`HAWBNo` 
                WHERE  m.`AgentCode`='UPS' AND h.`AgentHAW_No` IS NOT NULL 
                
                AND
                DATE(h.`ManifestDate`)  /*<= DATE(NOW())*/  BETWEEN DATE_SUB(NOW(), INTERVAL 30 DAY) AND NOW()
                AND i.`status_type` IS NULL


UNION 


SELECT i.`status_type`,i.`status_code`,h.`HAWBNo`,SUBSTRING(h.`HAWBNo`, 3) AS ShortHAWB,h.`MAWB`,h.`AgentHAW_No`,m.`AgentCode`,h.`ConsigneeCity` AS Destination,h.`ShipperCityTown` AS Origin FROM lcs_ref.`hawb` h
                INNER JOIN lcs_ref.`mawb` m ON h.`MAWB` = m.`MAWB`
                LEFT JOIN 
(
SELECT idetail.*  FROM 
(SELECT id.`CN_NUMBER`,id.`status_type`,id.`status_code`,CONCAT(id.`action_date`,' ',id.`action_time`) AS ActionDateTime  FROM lcs_ref.`track_detail_info` id) idetail
INNER JOIN 
(SELECT im.`CN_NUMBER`,MAX(CONCAT(im.`action_date`,' ',im.`action_time`)) AS ActionDateTime FROM lcs_ref.`track_detail_info` im GROUP BY im.`CN_NUMBER`) imax
ON  imax.CN_NUMBER=idetail.CN_NUMBER AND  imax.ActionDateTime=idetail.ActionDateTime 
) i
ON i.`CN_NUMBER`=h.`HAWBNo` 
                WHERE  m.`AgentCode`='UPS' AND h.`AgentHAW_No` IS NOT NULL 
                
                AND
                DATE(h.`ManifestDate`)  /*<= DATE(NOW())*/  BETWEEN DATE_SUB(NOW(), INTERVAL 30 DAY) AND NOW()
                AND i.`status_type` NOT IN ('D')
                ;";
                await _conCentral.OpenAsync();
                var rs = await _conCentral.QueryAsync<ManifestingModel>(query);
                await _conCentral.CloseAsync();
                return rs.ToList();
            }
            catch(Exception e)
            {
                await _conCentral.CloseAsync();
                return null;
            }
        }

        public async Task<int> setUPSTracking(ManifestingModel model,UPSTrackingModel upsmodel)
        {
            
            try
            {
                var result = 0;
//                foreach(var item in upsmodel.shipment[0].package[0].activity)
//                {
//                    var activitydate = DateTime.ParseExact(item.date, "yyyyMMdd", null).ToString("yyyy-MM-dd");
//                    var activitytime = DateTime.ParseExact(item.time, "HHmmss", null).ToString("HH:mm:ss");
//                    var statuscode = item.status.code;
//                    var statusdescription = item.status.description;
//                    var locationcode = item.location.address.postalCode;
//                    var locationdescription = item.location.address.city;
//                    var countrycode = item.location.address.country;
//                    var countrydescription = item.location.address.city;
//                    var check = @"SELECT IFNULL(COUNT(*),0) AS checkTrack FROM `lcs_ref`.`track_detail_info` t WHERE t.`action_date`='" + activitydate + "'AND t.`action_time`='" + activitytime + "'AND t.`CN_NUMBER`='"+model.HAWBNo+ "' AND t.`status_description`='"+ statusdescription + "';";
//                    await _con.OpenAsync();
//                    var rscheck = await _con.QueryAsync<int>(check);
//                    await _con.CloseAsync();
//                    if(rscheck.ToList()[0] == 0)
//                    {
//                        var query = @"INSERT INTO `lcs_ref`.`track_detail_info` (`CN_NUMBER`,`CN_SHORT_NUMBER`,`origin`,`destination`,`action_date`,`action_time`,`status_code`,`status_description`,`country_code`,`country_description`,`location_code`,`location_desciption`) 
//VALUES(@HAWBNo,@ShortHAWB,@Origin,@Destination,'" + activitydate + "','" + activitytime + "','" + statuscode + "','" + statusdescription + "','" + countrycode + "','" + countrydescription + "','" + locationcode + "','" + locationdescription + "');";
//                        await _con.OpenAsync();
//                        var rs = await _con.ExecuteAsync(query, model);
//                        await _con.CloseAsync();
//                        if (rs >= 0)
//                        {
//                            result = rs;
//                        }
//                        else
//                        {
//                            result = 0;
//                        }
//                    }
                    
//                }

                return result;
            }
            catch(Exception e)
            {
                await _conCentral.CloseAsync();
                return 0;
            }
        }

        public async Task<int> setUPSTrack(ManifestingModel model, UPSTrackingResponseModel upsmodel)
        {

            try
            {
                var result = 0;
                if(upsmodel.TrackResponse != null)
                {
                    if (upsmodel.TrackResponse.Shipment.Package[0].Activity.Count > 0)
                    {
                        foreach (var item in upsmodel.TrackResponse.Shipment.Package[0].Activity)
                        {
                            var activitydate = DateTime.ParseExact(item.Date, "yyyyMMdd", null).ToString("yyyy-MM-dd");
                            var activitytime = DateTime.ParseExact(item.Time, "HHmmss", null).ToString("HH:mm:ss");
                            var statuscode = item.Status.Code;
                            var statusdescription = item.Status.Description;
                            var status_type = item.Status.Type;
                            var activity_code = "";
                            var activity_description = "";
                            var activity_recieved_by = "";
                            var locationcode = "";
                            var locationdescription = "";
                            var countrycode = "";
                            var countrydescription = "";
                            var deliverycode = "";
                            if (item.ActivityLocation != null)
                            {
                                deliverycode = String.IsNullOrEmpty(item.ActivityLocation.SignedForByName) ? "NULL" : statuscode;
                                activity_recieved_by = String.IsNullOrEmpty(item.ActivityLocation.SignedForByName) ? "NULL" : item.ActivityLocation.SignedForByName;
                                activity_code = String.IsNullOrEmpty(item.ActivityLocation.Code) ? "NULL" : item.ActivityLocation.Code;
                                activity_description = String.IsNullOrEmpty(item.ActivityLocation.Description) ? "NULL" : item.ActivityLocation.Description;
                                if (item.ActivityLocation.Address != null)
                                {
                                    locationcode = String.IsNullOrEmpty(item.ActivityLocation.Address.PostalCode) ? "" : item.ActivityLocation.Address.PostalCode;
                                    locationdescription = String.IsNullOrEmpty(item.ActivityLocation.Address.City) ? "" : item.ActivityLocation.Address.City;
                                    countrycode = String.IsNullOrEmpty(item.ActivityLocation.Address.CountryCode) ? "" : item.ActivityLocation.Address.CountryCode;
                                    countrydescription = String.IsNullOrEmpty(item.ActivityLocation.Address.City) ? "" : item.ActivityLocation.Address.City;
                                }
                            }
                            var check = @"SELECT IFNULL(COUNT(*),0) AS checkTrack FROM `lcs_ref`.`track_detail_info` t WHERE t.`action_date`='" + activitydate + "'AND t.`action_time`='" + activitytime + "'AND t.`CN_NUMBER`='" + model.HAWBNo + "' AND t.`status_description`=\"" + statusdescription + "\";";
                            await _conCentral.OpenAsync();
                            var rscheck = await _conCentral.QueryAsync<int>(check);
                            await _conCentral.CloseAsync();
                            if (rscheck.ToList()[0] == 0)
                            {
                                var query = @"INSERT INTO `lcs_ref`.`track_detail_info` (`CN_NUMBER`,`CN_SHORT_NUMBER`,`origin`,`destination`,`action_date`,`action_time`,`status_code`,`status_description`,`country_code`,`country_description`,`location_code`,`location_desciption`,`delivery_code`,`status_type`,`activity_code`,`activity_description`,`activity_recieved_by`) 
                VALUES(@HAWBNo,@ShortHAWB,@Origin,@Destination,'" + activitydate + "','" + activitytime + "','" + statuscode + "',\"" + statusdescription + "\",'" + countrycode + "',\"" + countrydescription + "\",'" + locationcode + "',\"" + locationdescription + "\",'" + deliverycode + "','" + status_type + "','" + activity_code + "',\"" + activity_description + "\",'" + activity_recieved_by + "');";
                                await _conCentral.OpenAsync();
                                var rs = await _conCentral.ExecuteAsync(query, model);
                                await _conCentral.CloseAsync();
                                if (rs >= 0)
                                {
                                    //                                    var arrivalcheckquery = @"SELECT COUNT(*) AS CheckDelivery FROM lcs_db.`arival` a WHERE a.`CN_NUMBER` = '"+model.HAWBNo+"' AND a.`STATUS` = 'DV';";
                                    //                                    await _conCentral.OpenAsync();
                                    //                                    var rsarrivalcheck = await _conCentral.QueryAsync<int>(arrivalcheckquery);
                                    //                                    await _conCentral.CloseAsync();
                                    //                                    if(rsarrivalcheck.ToList()[0] == 0)
                                    //                                    {
                                    //                                        foreach(var status in DeliveryStatus)
                                    //                                        {
                                    //                                            if (statuscode.Contains(status))
                                    //                                            {

                                    //                                                var insertquery = @"SET @OriginId = (SELECT city_id FROM lcs_db.`city` c WHERE c.`city_name` = 'KARACHI');
                                    //INSERT INTO `lcs_db`.`arival` (`CN_NUMBER`,`ARVL_DATE`,`ARVL_TIME`,`Arvl_Origin`,`ARVL_VIA`,`ARVL_ZONE`,`ARVL_DEST`,`CN_TYPE`,`PCS`,`WEIGHT`,`STATUS`,`REMARKS`,`SHART_CN`,`USER_ID`,`COURIER_ID`,`COUR_DATE`,`Cour_Time`,`BH_REMARKS`,`REASON`,`RECEIVER_NAME`,`ACTIVITY_DATE`,`ACTIVITY_TIME`,`DELIVERY_DATE`,`DELIVERY_TIME`,`Cour_Name`,`cnic_no`) 
                                    //VALUES(  '" + model.HAWBNo+"',  '"+activitydate+ "',  '" + activitytime + "', @OriginId,  '',  '', @OriginId,  '',  " + upsmodel.TrackResponse.Shipment.Package.Count + ",  "+upsmodel.TrackResponse.Shipment.ShipmentWeight.Weight+",  'DV',  '',  '" + model.ShortHAWB+ "',  1,  '',  '" + activitydate + "',  '" + activitytime + "',  '',  '',  '" + statusdescription+"',  '" + activitydate + "',  '" + activitytime + "',  '" + activitydate + "',  '" + activitytime + "',  '',  '');";
                                    //                                                await _conCentral.OpenAsync();
                                    //                                                var rsinsert = await _conCentral.ExecuteAsync(insertquery);
                                    //                                                await _conCentral.CloseAsync();
                                    //                                            }
                                    //                                        }

                                    //                                    }
                                    result = rs;
                                }
                                else
                                {
                                    result = 0;
                                }
                            }

                        }
                    }
                }
                
                

                return result;
            }
            catch (Exception e)
            {
                await _conCentral.CloseAsync();
                return 0;
            }
        }
    }
}
