using Suppliers.API.Models;

using System;
using System.Collections.Generic;

namespace Suppliers.API.ApiResponses.PurchaseOrder
{
    public class PurchaseOrderResponse
    {
        public List<PurchaseOrderApi> PurchaseOrders { get; set; }
    }

    public class PurchaseOrderApi
    {
        public string Id { get; set; }

        //public int RowNumber { get; set; }

        //public PurchaseOrderValueContainer<string> Note { get; set; }

        //public PurchaseOrderValueContainer<string> BaseCurrencyID { get; set; }

        //public PurchaseOrderValueContainer<string> Branch { get; set; }

        //public PurchaseOrderValueContainer<decimal> ControlTotal { get; set; }

        //public PurchaseOrderValueContainer<DateTime> CurrencyEffectiveDate { get; set; }

        public PurchaseOrderValueContainer<string> CurrencyID { get; set; }

        //public PurchaseOrderValueContainer<decimal> CurrencyRate { get; set; }

        //public PurchaseOrderValueContainer<string> CurrencyRateTypeID { get; set; }

        //public PurchaseOrderValueContainer<decimal> CurrencyReciprocalRate { get; set; }

        public PurchaseOrderValueContainer</*DateTime*/string> Date { get; set; }

        //public PurchaseOrderValueContainer<bool> Hold { get; set; }

        //public PurchaseOrderValueContainer<string> IsTaxValid { get; set; }

        //public PurchaseOrderValueContainer<DateTime> LastModifiedDateTime { get; set; }

        //public PurchaseOrderValueContainer<decimal> LineTotal { get; set; }

        //public PurchaseOrderValueContainer<string> Location { get; set; }

        public PurchaseOrderValueContainer<string> OrderNbr { get; set; }
        public PurchaseOrderValueContainer<decimal> OrderTotal { get; set; }

        //public PurchaseOrderValueContainer<string> Owner { get; set; }
        public PurchaseOrderValueContainer</*DateTime*/string> PromisedOn { get; set; }
        public PurchaseOrderValueContainer<string> Status { get; set; }

        //public PurchaseOrderValueContainer<decimal> TaxTotal { get; set; }

        //public PurchaseOrderValueContainer<string> Terms { get; set; }
        public PurchaseOrderValueContainer<string> Type { get; set; }
        public PurchaseOrderValueContainer<string> VendorID { get; set; }

        //public PurchaseOrderValueContainer<string> VendorRef { get; set; }

        //public PurchaseOrderValueContainer<string> VendorTaxZone { get; set; }

        //public PurchaseOrderValueContainer<string> Custom { get; set; }

        //public PurchaseOrderLinks Links { get; set; }

        public List<PurchaseOrderDetail> Details { get; set; } // Include Details list
    }

    public class PurchaseOrderValueContainer<T>
    {
        public T Value { get; set; }
    }

    public class PurchaseOrderLinks
    {
        public string Self { get; set; }
        public string FilesPut { get; set; }
    }

    public class PurchaseOrderDetail
    {
        public string Id { get; set; }

        //public int RowNumber { get; set; }

        //public PurchaseOrderValueContainer<string> Note { get; set; }

        //public PurchaseOrderValueContainer<string> Account { get; set; }

        //public PurchaseOrderValueContainer<string> AlternateID { get; set; }

        public PurchaseOrderValueContainer<decimal> Amount { get; set; }

        //public PurchaseOrderValueContainer<string> BranchID { get; set; }

        //public PurchaseOrderValueContainer<string> CalculateDiscountsOnImport { get; set; }

        //public PurchaseOrderValueContainer<bool> Cancelled { get; set; }

        //public PurchaseOrderValueContainer<bool> Completed { get; set; }

        //public PurchaseOrderValueContainer<decimal> CompleteOn { get; set; }

        //public PurchaseOrderValueContainer<string> Description { get; set; }

        //public PurchaseOrderValueContainer<decimal> ExtendedCost { get; set; }

        public PurchaseOrderValueContainer<string> InventoryID { get; set; }

        public PurchaseOrderValueContainer<string> LineDescription { get; set; }

        //public PurchaseOrderValueContainer<int> LineNbr { get; set; }

        //public PurchaseOrderValueContainer<string> LineType { get; set; }

        //public PurchaseOrderValueContainer<decimal> MaxReceiptPercent { get; set; }

        //public PurchaseOrderValueContainer<decimal> MinReceiptPercent { get; set; }

        //public PurchaseOrderValueContainer<decimal> OrderedQty { get; set; }

        //public PurchaseOrderValueContainer<string> OrderNbr { get; set; }

        public PurchaseOrderValueContainer<decimal> OrderQty { get; set; }

        //public PurchaseOrderValueContainer<string> OrderType { get; set; }

        //public PurchaseOrderValueContainer<string> OrigPONbr { get; set; }

        //public PurchaseOrderValueContainer<string> OrigPOType { get; set; }

        public PurchaseOrderValueContainer</*DateTime*/string> Promised { get; set; }

        public PurchaseOrderValueContainer<decimal> QtyOnReceipts { get; set; }

        //public PurchaseOrderValueContainer<string> ReceiptAction { get; set; }

        //public PurchaseOrderValueContainer<string> ReceivedAmount { get; set; }

        //public PurchaseOrderValueContainer<DateTime> Requested { get; set; }

        //public PurchaseOrderValueContainer<string> Subaccount { get; set; }

        //public PurchaseOrderValueContainer<string> TaxCategory { get; set; }

        public PurchaseOrderValueContainer<decimal> UnitCost { get; set; }

        public PurchaseOrderValueContainer<string> UOM { get; set; }

        //public PurchaseOrderValueContainer<string> WarehouseID { get; set; }

        //public PurchaseOrderValueContainer<string> Custom { get; set; }

        //public Dictionary<string, string> Links { get; set; }
    }
}
