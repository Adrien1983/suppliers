using System;
using System.Collections.Generic;

namespace Suppliers.API.ApiResponses.Check
{
    public class CheckResponse
    {
        public List<CheckApi> Checks { get; set; }
    }

    public class CheckApi
    {
        public string Id { get; set; }

        //public int RowNumber { get; set; }

        //public CheckValueContainer<string> Note { get; set; }

        public CheckValueContainer</*DateTime*/string> ApplicationDate { get; set; }

        //public CheckValueContainer<string> CashAccount { get; set; }

        public CheckValueContainer<string> CurrencyID { get; set; }

        public CheckValueContainer<string> Description { get; set; }

        //public CheckValueContainer<bool> Hold { get; set; }

        //public CheckValueContainer<DateTime> LastModifiedDateTime { get; set; }

        public CheckValueContainer<decimal> PaymentAmount { get; set; }

        public CheckValueContainer<string> PaymentMethod { get; set; }

        public CheckValueContainer<string> PaymentRef { get; set; }

        public CheckValueContainer<string> ReferenceNbr { get; set; }

        public CheckValueContainer<string> Status { get; set; }

        public CheckValueContainer<string> Type { get; set; }

        //public CheckValueContainer<decimal> UnappliedBalance { get; set; }

        public CheckValueContainer<string> Vendor { get; set; }

        //public CheckValueContainer<string> Custom { get; set; }

        //public CheckLinks Links { get; set; }
    }

    public class CheckValueContainer<T>
    {
        public T Value { get; set; }
    }

    public class CheckLinks
    {
        public string Self { get; set; }
        public string FilesPut { get; set; }
    }
}
