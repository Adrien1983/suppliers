using System;
using System.Collections.Generic;

namespace Suppliers.API.ApiResponses.Bill
{
    public class BillResponse
    {
        public List<BillApi> Bills { get; set; }
    }

    public class BillApi
    {
        public string Id { get; set; }

        //public int RowNumber { get; set; }

        //public BillValueContainer<string> Note { get; set; }

        public BillValueContainer<decimal> Amount { get; set; }

        //public BillValueContainer<bool> ApprovedForPayment { get; set; }

        public BillValueContainer<decimal> Balance { get; set; }

        //public BillValueContainer<string> BranchID { get; set; }

        //public BillValueContainer<string> CashAccount { get; set; }

        public BillValueContainer<string> CurrencyID { get; set; }
        public BillValueContainer</*DateTime*/string> Date { get; set; }

        //public BillValueContainer<string> Description { get; set; }

        public List<BillDetail> Details { get; set; }

        public BillValueContainer</*DateTime*/string> DueDate { get; set; }

        //public BillValueContainer<bool> Hold { get; set; }

        //public BillValueContainer<string> IsTaxValid { get; set; }

        //public BillValueContainer<DateTime> LastModifiedDateTime { get; set; }

        //public BillValueContainer<string> LocationID { get; set; }

        //public BillValueContainer<string> PostPeriod { get; set; }

        public BillValueContainer<string> ReferenceNbr { get; set; }
        public BillValueContainer<string> Status { get; set; }

        //public BillValueContainer<decimal> TaxTotal { get; set; }

        public BillValueContainer<string> Terms { get; set; }

        public BillValueContainer<string> Type { get; set; }

        public BillValueContainer<string> Vendor { get; set; }
        public BillValueContainer<string> VendorRef { get; set; }

        //public BillValueContainer<string> Custom { get; set; }

        //public BillLinks? Links { get; set; }
    }

    public class BillValueContainer<T>
    {
        public T Value { get; set; }
    }

    public class BillLinks
    {
        public string Self { get; set; }
        public string FilesPut { get; set; }
    }

    public class BillDetail
    {
        public string Id { get; set; }

        //public int RowNumber { get; set; }

        //public BillValueContainer<string> Note { get; set; }

        //public BillValueContainer<string> Account { get; set; }

        public BillValueContainer<decimal> Amount { get; set; }

        //public BillValueContainer<string> Branch { get; set; }

        //public BillValueContainer<string> CalculateDiscountsOnImport { get; set; }
        public BillValueContainer<string> Description { get; set; }

        //public BillValueContainer<decimal> ExtendedCost { get; set; }
        public BillValueContainer<string> InventoryID { get; set; }

        //public BillValueContainer<int> POLine { get; set; }

        public BillValueContainer<string> POOrderNbr { get; set; }

        //public BillValueContainer<string> POOrderType { get; set; }

        //public BillValueContainer<int> POReceiptLine { get; set; }

        public BillValueContainer<string> POReceiptNbr { get; set; }

        //public BillValueContainer<string> POReceiptType { get; set; }

        public BillValueContainer<decimal> Qty { get; set; }

        //public BillValueContainer<string> Subaccount { get; set; }

        //public BillValueContainer<string> TaxCategory { get; set; }

        //public BillValueContainer<string> TransactionDescription { get; set; }

        public BillValueContainer<decimal> UnitCost { get; set; }

        public BillValueContainer<string> UOM { get; set; }

        //public BillValueContainer<string> Custom { get; set; }

        //public Dictionary<string, string> Links { get; set; }
    }
}
