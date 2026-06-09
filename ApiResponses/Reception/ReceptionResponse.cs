using System;
using System.Collections.Generic;

namespace Suppliers.API.ApiResponses.Reception
{
    public class ReceptionResponse
    {
        public string Id { get; set; }
        public int RowNumber { get; set; }
        //public string? Note { get; set; }
        public List<ReceptionResult> Result { get; set; }
    }

    public class ReceptionResult
    {
        public string Id { get; set; }
        public int RowNumber { get; set; }
        //public string? Note { get; set; }
        public ReceptionValueContainer<string> CuryID { get; set; }
        public ReceptionValueContainer<decimal> CuryOrderTotal { get; set; }
        public ReceptionValueContainer</*DateTime*/string> DocDate { get; set; }
        public ReceptionValueContainer<string> DocType { get; set; }
        public ReceptionValueContainer<string> InvoiceNbr { get; set; }
        public ReceptionValueContainer<string> OrderNbr { get; set; }
        public ReceptionValueContainer</*DateTime*/string> ReceiptDate { get; set; }
        public ReceptionValueContainer<string> ReceiptNbr { get; set; }
        public ReceptionValueContainer<string> RefNbr { get; set; }
        public ReceptionValueContainer<decimal> UnbilledQty { get; set; }
        public ReceptionValueContainer<string> VendorID { get; set; }
        public ReceptionValueContainer<string> Custom { get; set; }
    }

    public class ReceptionValueContainer<T>
    {
        public T Value { get; set; }
    }
}
