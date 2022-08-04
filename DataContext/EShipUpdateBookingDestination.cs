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
    public class EShipUpdateBookingDestination: IEShipUpdateBookingDestination
    {
     //   private MySqlConnection _con;
        private MySqlConnection _conCentral;
        private MySqlConnection _conBilling;
        public EShipUpdateBookingDestination()
        {
          //  _con = new MySqlConnection(ConfigurationManager.ConnectionStrings["LeopardConnectionString"].ConnectionString);
            _conCentral = new MySqlConnection(ConfigurationManager.ConnectionStrings["LeopardConnectionCentral"].ConnectionString);
            _conBilling = new MySqlConnection(ConfigurationManager.ConnectionStrings["Billing"].ConnectionString);
        }

        public async Task<List<EShipCNDestinationModel>> getCNWithDestination()
        {
            try
            {
                var query = @"SELECT b.`CN_NUMBER` , b.`DEST_CITY_ID` 
FROM `lcs_db`.`book_dispatch` b
WHERE b.`CN_NUMBER` IN (
SELECT  b.`CN_NUMBER` 
			FROM `lcs_eshipment`.`eship_transaction_booking` b
			WHERE b.`booking_date` = DATE_SUB(CURDATE(), INTERVAL 1 DAY)
)
AND b.`STATUS_CODE` = 'DP'
AND b.`ORIGON_CITY_ID` = b.`Station_id`;";
                await _conCentral.OpenAsync();
                var rs = await _conCentral.QueryAsync<EShipCNDestinationModel>(query);
                await _conCentral.CloseAsync();
                return rs.ToList();
            }
            catch(Exception ex)
            {
                await _conCentral.CloseAsync();
                return null;
            }
        }

        public async Task<int> updateDestinationOnBooking(EShipCNDestinationModel model)
        {
            try
            {
                var query = @"UPDATE lcs_billing.`bank_booking` b SET b.`dest_city_id` = '"+model.DEST_CITY_ID+"' WHERE b.`cn_number` = '"+model.CN_NUMBER+"';";
                await _conBilling.OpenAsync();
                var rs = await _conBilling.ExecuteAsync(query);
                await _conBilling.CloseAsync();
                return rs;
            }
            catch (Exception ex)
            {
                await _conBilling.CloseAsync();
                return 0;
            }
        }

        public async Task<List<BankBooking>> GetEShipBooking()
        {
            try
            {

                var query = @"CALL `lcs_eshipment`.`sp_getBookingData_ForMRM`();";

                await _conCentral.OpenAsync();
                var rs = await _conCentral.QueryAsync<BankBooking>(query);
                await _conCentral.CloseAsync();

                return rs.ToList();
            }
            catch (Exception ex)
            {
                await _conCentral.CloseAsync();

                return null;
            }

        }

        public async Task<bool> Add_BankBooking(List<BankBooking> b)
        {
            try
            {


                var query = @"insert ignore into lcs_billing.bank_booking (customer_name, reference_no, address, contact_no, product_name, user_id, station_id, fileid, cn_number, booking_date, client_id, cour_id, weight, pcs, shipment_type_id, pbag, dest_city_id,bank_date,br_code,br_name,br_address,odate,insurance,costcenter,booking_type,shipper_vendor_no, shipper_vendor_name, shipper_vendor_phone, shipper_vendor_address, shipper_name, shipper_phone, shipper_address, shipper_origin , remarks)
                values(@customer_name, @reference_no, @address, @contact_no, @product_name, @user_id, @station_id, @fileid, @cn_number, @booking_date, @client_id, @cour_id, @weight, @pcs, @shipment_type_id, @pbag, @Destination_Id,@bank_date,@br_code,@br_name,@br_address,@odate,@insurance,@costcenter,@BookingType,@shipper_vendor_no, @shipper_vendor_name, @shipper_vendor_phone, @shipper_vendor_address, @shipper_name, @shipper_phone, @shipper_address, @shipper_origin , @Remarks);";

                #region cmtCode
                //                var query = @"insert ignore into lcs_operation.bank_booking (customer_name, reference_no, address, contact_no, product_name, user_id, station_id, fileid, cn_number, booking_date, client_id, cour_id, weight, pcs, shipment_type_id, pbag, dest_city_id,bank_date,br_code,br_name,br_address,odate,insurance,costcenter,booking_type,shipper_vendor_no, shipper_vendor_name, shipper_vendor_phone, shipper_vendor_address, shipper_name, shipper_phone, shipper_address, shipper_origin)
                // SELECT e.`consignee_name` AS customer_name
                //,e.`Reference_No` AS reference_no
                //,e.`consignee_address1` AS address
                //,e.`consignee_cell` AS contact_no
                //,e.`create_date` AS activity

                //,DATE_FORMAT(e.`booking_date`,'%Y-%m-%d') AS bank_date
                //,DATE_FORMAT(e.`booking_date`,'%Y-%m-%d') AS booking_date
                //,e.`master_product` AS booking_type
                //,NULL AS br_address
                //,NULL AS br_code
                //,NULL AS br_name
                //,NULL AS cell1
                //,NULL AS cell2
                //,e.`client_id` AS client_id
                //,e.`CN_NUMBER` AS cn_number

                //,NULL AS costcenter
                //,e.`user_id` AS cour_id

                //,e.`destination_city_id` AS dest_city_id
                //, e.`consignee_email_address` AS email
                //,NULL AS fileid
                //,e.`insured_items` AS insurance
                //,0 AS is_deleted
                //,DATE_FORMAT(e.`booking_date`,'%Y-%m-%d') AS odate
                //,NULL AS pbag
                //,e.`pcs` AS pcs

                //,e.`packet_contents` AS reason
                //, NULL AS reasondate

                //,e.`packet_contents` AS remarks
                //,e.`servcie_id` AS shipment_type_id
                //,e.`shipper_address1` AS shipper_address
                //,e.`shipper_name` AS shipper_name
                //,e.`origin_city_id` AS shipper_origin
                //,e.`shipper_cell` AS shipper_phone
                //,NULL AS shipper_vendor_address
                //,NULL AS shipper_vendor_name
                //,NULL AS shipper_vendor_no
                //,NULL AS shipper_vendor_phone
                //,e.`origin_city_id` AS station_id
                //,NULL AS STATUS
                //,9258 AS user_id
                //,e.`weight` AS weight
                //FROM lcs_eshipment.`eship_transaction_booking` e
                //WHERE DATE(e.`booking_date`) = '2021-06-07';";
                #endregion

                await _conBilling.OpenAsync();
                var rs = await _conBilling.ExecuteAsync(query, b);
                await _conBilling.CloseAsync();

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
                await _conBilling.CloseAsync();

                return false;
            }

        }

        public async Task<int> update_eship_transFlag(List<BankBooking> b)
        {
            try
            {

                var query = "UPDATE lcs_eshipment.eship_transaction_booking b SET b.transmission_flag = 1 WHERE b.CN_NUMBER = @cn_number;";
                await _conCentral.OpenAsync();
                var rs = await _conCentral.ExecuteAsync(query, b);
                await _conCentral.CloseAsync();

                return rs;
            }
            catch (Exception ex)
            {
                await _conCentral.CloseAsync();

                return 0;
            }

        }

        public async Task<bool> UpdateEShipBookingFlag(List<BankBooking> b)
        {
            try
            {


                var query = @"UPDATE `lcs_eshipment`.`eship_transaction_booking` b SET b.`transmission_flag` = 1 WHERE b.`CN_NUMBER` IN @cns;";

                await _conCentral.OpenAsync();
                var rs = await _conCentral.ExecuteAsync(query, new { @cns = b.Select(x => x.Cn_Number).ToList() } );
                await _conCentral.CloseAsync();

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
                await _conCentral.CloseAsync();

                return false;
            }

        }

        public async Task<List<Courier>> GetEShipCouriers()
        {
            try
            {

                var query = @"SELECT c.`cour_code` , c.`station_id`
FROM `oms_leopards`.`eship_courier` c;";

                await _conCentral.OpenAsync();
                var rs = await _conCentral.QueryAsync<Courier>(query);
                await _conCentral.CloseAsync();

                return rs.ToList();
            }
            catch (Exception ex)
            {
                await _conCentral.CloseAsync();

                return null;
            }

        }

        public async Task<int> SyncEShipCourierSequence(Courier c)
        {
            try
            {

                var query = @"CALL `lcs_eshipment`.`sp_sync_sequence`('"+c.cour_code+"','"+c.station_id+"');";

                await _conCentral.OpenAsync();
                var rs = await _conCentral.QueryAsync<int>(query);
                await _conCentral.CloseAsync();


                return rs.FirstOrDefault();
            }
            catch (Exception ex)
            {
                await _conCentral.CloseAsync();

                throw;
            }
        }

        public async Task<List<ShipperEmails>> getShipperEmails()
        {
            try
            {
                await _conCentral.OpenAsync();
                var rs = await _conCentral.QueryAsync<ShipperEmails>("CALL `lcs_eshipment`.`sp_ref_getShipperEmails`();");
                await _conCentral.CloseAsync();
                return rs.ToList();
            }
            catch (Exception ex)
            {
                await _conCentral.CloseAsync();
                throw ex;
            }
        }

        public async Task<List<BankBooking>> getDataForEmails()
        {
            try
            {

                var query = @"CALL lcs_eshipment.sp_getBookingDataForEmail();";

                await _conCentral.OpenAsync();
                var rs = await _conCentral.QueryAsync<BankBooking>(query);
                await _conCentral.CloseAsync();

                return rs.ToList();
            }
            catch (Exception ex)
            {
                await _conCentral.CloseAsync();

                throw ex;
            }

        }

        // second Email from Billing
        public async Task<List<BankBooking>> getBillingDataForEmails()
        {
            try
            {

                var query = @"CALL lcs_eshipment.sp_getBillingDataForEmail();";

                await _conBilling.OpenAsync();
                var rs = await _conBilling.QueryAsync<BankBooking>(query);
                await _conBilling.CloseAsync();

                return rs.ToList();
            }
            catch (Exception ex)
            {
                await _conBilling.CloseAsync();

                throw ex;
            }

        }

        public async Task<int> markEmailSent(List<BankBooking> cNs)
        {
            try
            {
                var query = @"UPDATE `lcs_eshipment`.`eship_transaction_booking` b
SET b.`is_email_sent` = 1
WHERE b.`CN_NUMBER`IN @cnNumbers;";

                await _conCentral.OpenAsync();


                var rs = await _conCentral.ExecuteAsync(query, new { cnNumbers = cNs.Select(x=>x.Cn_Number).ToList() });

                await _conCentral.CloseAsync();

                return rs;

            }
            catch (Exception ex)
            {
                await _conCentral.CloseAsync();
                return 0;
            }

        }

        public async Task<int> logFailureEmails(BankBooking model)
        {
            try
            {
                var query = @"INSERT INTO lcs_eshipment.eship_failure_emails ( email, client_Id, station_id, message, booking_date ) VALUES ( @Email, @Client_Id, @Station_Id, @Remarks, @Booking_Date );";

                await _conCentral.OpenAsync();


                var rs = await _conCentral.ExecuteAsync(query, model);

                await _conCentral.CloseAsync();

                return rs;

            }
            catch (Exception ex)
            {
                await _conCentral.CloseAsync();
                return 0;
            }

        }
    }
}
