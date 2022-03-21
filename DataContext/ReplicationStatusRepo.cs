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
    public class ReplicationStatusRepo : IReplicationStatusRepo
    {
        private MySqlConnection _conCentral;
        //private MySqlConnection _conWindows;
        private MySqlConnection _conLinux;
        public ReplicationStatusRepo()
        {
            _conCentral = new MySqlConnection(ConfigurationManager.ConnectionStrings["LeopardConnectionCentral"].ConnectionString);
            //_conWindows = new MySqlConnection(ConfigurationManager.ConnectionStrings["MisOld"].ConnectionString);
            //_conLinux = new MySqlConnection(ConfigurationManager.ConnectionStrings["Mis"].ConnectionString);
        }


        public async Task<int> getCurrentTableRecords(int tableId , string serverName )
        {
            try
            {
                _conLinux = new MySqlConnection(ConfigurationManager.ConnectionStrings[serverName].ConnectionString);

                var query = @"SELECT COUNT(*) FROM lcs_db.arival a WHERE a.COUR_DATE = CURDATE();";

                await _conLinux.OpenAsync();
                var rs = await _conLinux.QueryFirstOrDefaultAsync<int>(query);
                await _conLinux.CloseAsync();

                return rs;
            }
            catch (Exception ex)
            {
                await _conLinux.CloseAsync();
                throw new Exception(_conLinux.DataSource + " | " + ex.Message);
            }
        }

        public async Task<List<ReplicationTableModel>> getTables()
        {
            try
            {

                var query = @"SELECT t.id AS table_id , t.code AS table_code 
FROM lcs_db.replication_tables t 
WHERE t.is_active = 1;";

                await _conCentral.OpenAsync();
                var rs = await _conCentral.QueryAsync<ReplicationTableModel>(query);
                await _conCentral.CloseAsync();

                return rs.ToList();
            }
            catch (Exception ex)
            {
                await _conCentral.CloseAsync();
                throw new Exception(_conCentral.DataSource + " | " + ex.Message);
            }
        }

        public async Task<int> saveStatus(List<ReplicationTableModel> model)
        {
            try
            {
                await _conCentral.OpenAsync();

                var q = @"SELECT MAX(id) FROM lcs_db.replication_comparison";

                var lastid = await _conCentral.QueryFirstOrDefaultAsync<int>(q);

                model.ForEach(x => x.id = lastid + 1);

                var query = @"INSERT INTO lcs_db.replication_comparison ( id, table_id, table_code, server_name, total_records, difference, color ) 
VALUES ( @id, @table_id, @table_code, @server_name, @total_records, @difference, @color);";

                
                var rs = await _conCentral.ExecuteAsync(query,model);
                await _conCentral.CloseAsync();

                return rs;
            }
            catch (Exception ex)
            {
                await _conCentral.CloseAsync();
                throw new Exception(_conCentral.DataSource + " | " + ex.Message);
            }
        }
    }
}
