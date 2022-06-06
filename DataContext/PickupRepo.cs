using Dapper;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UPS_Tracking.IDataContext;
using UPS_Tracking.Model;

namespace UPS_Tracking.DataContext
{
    
    public class PickupRepo : IPickupRepo
    {
        private MySqlConnection _conPMS;
        private MySqlConnection _conBilling;
        public PickupRepo() 
        {
            _conPMS = new MySqlConnection(ConfigurationManager.ConnectionStrings["PMSLeopardConnectionString"].ConnectionString);
            _conBilling = new MySqlConnection(ConfigurationManager.ConnectionStrings["Billing"].ConnectionString);
        }
        public async Task<List<CallPickupModel>> getTodaysCalendar(string day)
        {
            try
            {
                var query = @"SELECT
IFNULL(c.`Cell1`,1) AS CP_Cell,
c.`CONT_PERSON1` AS CP_Name , 
c.`Email` AS CP_Email,
c.`LandMark` AS LandMark,
c.`CLNT_ID` AS ClientId,
c.`CLNT_NAME` AS ClientName,
3 AS pickup_type_id,
c.`Client_p_id` AS client_p_id,
c.`RouteCode` AS route_code,
ca.LeopardID AS courier_id,
'' AS CourierName,
c.`ADDRESS` AS Address,
2 AS shipment_category_id, -- Doc/heavy
IFNULL(c.`pd_shipment`,0) AS pieces,
IFNULL(c.`pd_weight`,0) AS weight,
c.`City_id` AS req_city_id,
c.`City_id` AS pick_city_id,
c.`City_id` AS dstn_city_id,
'Pickup generated from system according to calendar' AS current_remarks,
ca.`id` AS calendar_id,
-- 1 as sla_id,
1 AS source_id,
ca.VehicleTypeId AS vehicle_type_id,
ca.`start_time` AS start_time,
ca.`end_time` AS end_time,
NULL AS updated_on,
NULL AS updated_by,
NOW() AS created_on,
130 AS created_by,
1 AS is_active,
0 AS is_completed,
0 AS is_SMS_sent,
NULL AS reasonId,
c.`CLNT_STATUS_CODE` as client_status
FROM `lcs_pms`.`pms_trans_client` c
INNER JOIN `lcs_pms`.`pms_trans_calendar` ca ON ca.`client_p_id` = c.`Client_p_id`
WHERE ca.`day` = '" + day + "' AND c.`CLNT_STATUS_CODE` = 'ACTIVE' AND c.IsScheduleActive = 1";

                await _conPMS.OpenAsync();
                var rs = await _conPMS.QueryAsync<CallPickupModel>(query);
                await _conPMS.CloseAsync();
                return rs.ToList();
            }
            catch (Exception ex) 
            {
                await _conPMS.CloseAsync();
                return null;
            }
        }

        public async Task<List<CallPickupModel>> getInActiveClients()
        {
            try
            {
                var query = @"SELECT c.`CLNT_ID` as ClientId, c.`City_id` as pick_city_id, c.`CLNT_STATUS_CODE` as client_status
							FROM `lcs_billing`.`client` c WHERE c.`CLNT_STATUS_CODE` = 'CLOSE' AND c.`ACNT_CLOSE_DATE` = DATE(NOW());";

                await _conBilling.OpenAsync();
                var rs = await _conBilling.QueryAsync<CallPickupModel>(query);
                await _conBilling.CloseAsync();
                return rs.ToList();
            }
            catch (Exception ex)
            {
                await _conBilling.CloseAsync();
                return null;
            }
        }

        public async Task<int> updatePMSClientStatus(List<CallPickupModel> model)
        {
            try
            {
                var query = @"UPDATE `lcs_pms`.`pms_trans_client` c SET c.`CLNT_STATUS_CODE` = 'CLOSE' WHERE c.`CLNT_ID` = @ClientId AND c.`City_id` = @pick_city_id;";

                await _conPMS.OpenAsync();
                var rs = await _conPMS.ExecuteAsync(query, model);
                await _conPMS.CloseAsync();
                return rs;
            }
            catch (Exception ex)
            {
                await _conPMS.CloseAsync();
                throw;
            }
        }

        public async Task<int> CreateRegularPickups()
        {
            try
            {
                var today = DateTime.Now.ToString("yyyy-MM-dd");

                var query = @"CALL `pms_trans_CreateTodaysPickup`('"+ today + "');";

                await _conPMS.OpenAsync();
                var rs = await _conPMS.ExecuteAsync(query);
                await _conPMS.CloseAsync();

                
                return rs;
            }
            catch (Exception ex)
            {
                await _conPMS.CloseAsync();

                throw;
            }
        }


        public async Task<bool> CreateRegularPickups(CallPickupModel model)
        {
            try
            {

                var query = @"INSERT INTO `lcs_pms`.`pms_trans_pickup`(`id`,`CP_Cell`,`CP_Name`,`CP_Email`,`LandMark`,`ClientId`,`ClientName`,`PickupDate`,`pickup_type_id`,`route_code`,`courier_id`,`CourierName`,`Address`,`shipment_category_id`,`pieces`,`weight`,
`req_city_id`,`pick_city_id`,`dstn_city_id`,`current_status`,`current_remarks`,`source_id`,`vehicle_type_id`,`start_time`,`end_time` ,`created_on`,`created_by`,`is_active`,`is_completed`,`is_SMS_sent`)
                VALUES (NULL , @CP_Cell , @CP_Name , @CP_Email , @LandMark , @ClientId , @ClientName , DATE(NOW()) , @pickup_type_id  , @route_code,
                LPAD(@courier_id,5,'0') , @CourierName , @Address , @shipment_category_id , @pieces , @weight , @req_city_id , @pick_city_id , @dstn_city_id , @current_status , @current_remarks,
                @source_id , @vehicle_type_id , @start_time , @end_time , NOW() , 130 , 1 , 0 ,0 );";

                await _conPMS.OpenAsync();
                var rs = await _conPMS.ExecuteAsync(query,model);
                await _conPMS.CloseAsync();


                if (rs > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                await _conPMS.CloseAsync();

                throw;
            }
        }


        public async Task<int> getProcessHistory(string date)
        {
            try
            {
                var query = @"SELECT COUNT(p.id)
FROM lcs_setup.auto_processes p
WHERE p.app_name = 'PMS' AND p.process_name = 'RegPickups' AND p.for_date = '"+ date + "';";

                await _conPMS.OpenAsync();
                var rs = await _conPMS.QueryFirstOrDefaultAsync<int>(query);
                await _conPMS.CloseAsync();
                return rs;
            }
            catch (Exception ex)
            {
                await _conPMS.CloseAsync();
                return 3;
            }
        }

        public async Task<int> updateProcessHistory(string appName , string process , string f_Date)
        {
            try
            {
                var query = @"INSERT INTO lcs_setup.auto_processes( app_name, process_name, created_date, for_date ) VALUES ( @app, @processName, NOW(), @ForDate );";

                await _conPMS.OpenAsync();
                var rs = await _conPMS.ExecuteAsync(query, new { @app = appName , @processName = process , @ForDate = f_Date } );
                await _conPMS.CloseAsync();
                return rs;
            }
            catch (Exception ex)
            {
                await _conPMS.CloseAsync();
                return 0;
            }
        }
    }
}
