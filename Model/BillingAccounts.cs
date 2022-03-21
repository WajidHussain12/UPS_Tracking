using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UPS_Tracking.Model
{
    public class BillingAccounts
    {

        public int ClientId
        {
            get;
            set;
        }

        public string Address
        {
            get;
            set;
        }

        public int SaleCityId
        {
            get;
            set;
        }

        public int Saleslocationid
        {
            get;
            set;
        }

        public int SaleOfficerId
        {
            get;
            set;
        }

        public int RecoveryCityId
        {
            get;
            set;
        }

        public int RecoverylocationId
        {
            get;
            set;
        }

        public int RecoveryOfficerId
        {
            get;
            set;
        }

        public int CentralId
        {
            get;
            set;
        }

        public string Name
        {
            get;
            set;
        }

        public int ClientStatusCode
        {
            get;
            set;
        }

        public string AccountOpenDate
        {
            get;
            set;
        }

        public string Industry
        {
            get;
            set;
        }

        public int ReferSalesPersonID
        {
            get;
            set;
        }

        public int ReferCityID
        {
            get;
            set;
        }

        public string NTN
        {
            get;
            set;
        }

        public string GSTNO
        {
            get;
            set;
        }

        public string PhoneNO
        {
            get;
            set;
        }
    }
}
