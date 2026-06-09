using MediatR.NotificationPublishers;

namespace Suppliers.API.Xmls.Cfdi
{
    public class CfdiComprobante
    {
        //public string? Version { get; set; }
        //public string? Serie { get; set; }
        //public string? Folio { get; set; }
        //public string? Fecha { get; set; }
        //public string? Sello { get; set; }
        public string? TipoDeComprobante { get; set; }
        public string? SubTotal { get; set; }
        //public CfdiEmisor? Emisor { get; set; }
        public CfdiReceptor? Receptor { get; set; }
        public List<CfdiConcepto>? Conceptos { get; set; }
        public CfdiComplemento? Complemento { get; set; }
    }

    //public class CfdiEmisor
    //{
    //    public string? Rfc { get; set; }
    //    public string? Nombre { get; set; }
    //}

    public class CfdiReceptor
    {
        public string? Rfc { get; set; }
        //public string? Nombre { get; set; }
    }

    public class CfdiConcepto
    {
        //public string? Descripcion { get; set; }
        //public string? ValorUnitario { get; set; }
        public string? Cantidad { get; set; }
    }

    public class CfdiComplemento
    {
        public string? UUID { get; set; }
    }
}
