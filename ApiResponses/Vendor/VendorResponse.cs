using System.Numerics;

using System;
using System.Collections.Generic;

namespace Suppliers.API.ApiResponses.Vendor
{
    public class VendorResponse
    {
        public List<VendorApi> Vendors { get; set; }
    }

    public class VendorApi
    {
        public string Id { get; set; }

        //public int RowNumber { get; set; }

        //public VendorValueContainer<string> Note { get; set; }

        //public VendorValueContainer<string> AccountRef { get; set; }

        //public VendorValueContainer<string> APAccount { get; set; }

        //public VendorValueContainer<string> APSubaccount { get; set; }

        //public VendorValueContainer<string> CashAccount { get; set; }

        //public VendorValueContainer<DateTime> CreatedDateTime { get; set; }
        public VendorValueContainer<string> CurrencyID { get; set; }

        //public VendorValueContainer<string> CurrencyRateType { get; set; }
        public VendorValueContainer<string> Email { get; set; }

        //public VendorValueContainer<bool> EnableCurrencyOverride { get; set; }

        //public VendorValueContainer<bool> EnableRateOverride { get; set; }

        //public VendorValueContainer<string> FOBPoint { get; set; }

        //public VendorValueContainer<bool> LandedCostVendor { get; set; }

        //public VendorValueContainer<DateTime> LastModifiedDateTime { get; set; }

        //public VendorValueContainer<int> LeadTimedays { get; set; }

        //public VendorValueContainer<string> LegalName { get; set; }

        //public VendorValueContainer<string> LocationName { get; set; }

        //public VendorValueContainer<decimal> MaxReceipt { get; set; }

        //public VendorValueContainer<decimal> MinReceipt { get; set; }

        //public VendorValueContainer<string> ParentAccount { get; set; }

        //public VendorValueContainer<string> PaymentBy { get; set; }

        //public VendorValueContainer<int> PaymentLeadTimedays { get; set; }

        //public VendorValueContainer<string> PaymentMethod { get; set; }

        //public VendorValueContainer<bool> PaySeparately { get; set; }
        public VendorValueContainer<string> Phone1 { get; set; }
        public VendorValueContainer<string> Phone1Type { get; set; }
        public VendorValueContainer<string> Phone2 { get; set; }
        public VendorValueContainer<string> Phone2Type { get; set; }

        //public VendorValueContainer<bool> PrintOrders { get; set; }

        //public VendorValueContainer<string> ReceiptAction { get; set; }

        //public VendorValueContainer<string> ReceivingBranch { get; set; }

        //public VendorValueContainer<string> RemittanceAddressOverride { get; set; }

        //public VendorValueContainer<string> RemittanceContactOverride { get; set; }

        //public VendorValueContainer<bool> SendOrdersbyEmail { get; set; }

        //public VendorValueContainer<string> ShippingAddressOverride { get; set; }

        //public VendorValueContainer<string> ShippingContactOverride { get; set; }

        //public VendorValueContainer<string> ShippingTerms { get; set; }

        //public VendorValueContainer<string> ShipVia { get; set; }

        //public VendorValueContainer<string> Status { get; set; }
        public VendorValueContainer<string> TaxRegistrationID { get; set; }

        //public VendorValueContainer<string> TaxZone { get; set; }

        public VendorValueContainer<string> Terms { get; set; }

        //public VendorValueContainer<decimal> ThresholdReceipt { get; set; }

        //public VendorValueContainer<string> VendorClass { get; set; }
        public VendorValueContainer<string> VendorID { get; set; }

        //public VendorValueContainer<bool> VendorIsLaborUnion { get; set; }

        //public VendorValueContainer<bool> VendorIsTaxAgency { get; set; }

        public VendorValueContainer<string> VendorName { get; set; }

        //public VendorValueContainer<string> Warehouse { get; set; }

        //public VendorValueContainer<string> Custom { get; set; }

        //public VendorLinks Links { get; set; }

        public VendorValueContainer<bool> Portaldeproveedores { get; set; }

    }

    public class VendorValueContainer<T>
    {
        public T Value { get; set; }
    }

    public class VendorLinks
    {
        public string Self { get; set; }
        public string FilesPut { get; set; }
    }
}
