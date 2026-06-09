using Suppliers.API.Xmls.Cfdi;
using System.Xml.Linq;

namespace Suppliers.API.Services
{
    public class XmlCfdiParsingService : IXmlCfdiParsingService
    {
        public CfdiComprobante ParseXml(string xml)
        {
            XDocument doc = XDocument.Parse(xml);

            // Access the root element
            XElement comprobante = doc.Root!;

            // Map the root element attributes
            var cfdiComprobante = new CfdiComprobante
            {
                //Version = comprobante.Attribute("Version")?.Value,
                //Serie = comprobante.Attribute("Serie")?.Value,
                //Folio = comprobante.Attribute("Folio")?.Value,
                //Fecha = comprobante.Attribute("Fecha")?.Value,
                //Sello = comprobante.Attribute("Sello")?.Value,
                TipoDeComprobante = comprobante.Attribute("TipoDeComprobante")?.Value,
                SubTotal = comprobante.Attribute("SubTotal")?.Value,
                //Emisor = new CfdiEmisor
                //{
                //    Rfc = comprobante.Element(XName.Get("Emisor", "http://www.sat.gob.mx/cfd/4"))?.Attribute("Rfc")?.Value,
                //    Nombre = comprobante.Element(XName.Get("Emisor", "http://www.sat.gob.mx/cfd/4"))?.Attribute("Nombre")?.Value
                //},
                Receptor = new CfdiReceptor
                {
                    Rfc = comprobante.Element(XName.Get("Receptor", "http://www.sat.gob.mx/cfd/4"))?.Attribute("Rfc")?.Value,
                    //Nombre = comprobante.Element(XName.Get("Receptor", "http://www.sat.gob.mx/cfd/4"))?.Attribute("Nombre")?.Value
                },
                Conceptos = comprobante.Element(XName.Get("Conceptos", "http://www.sat.gob.mx/cfd/4"))
                    ?.Elements(XName.Get("Concepto", "http://www.sat.gob.mx/cfd/4"))
                    .Select(concepto => new CfdiConcepto
                    {
                        //Descripcion = concepto.Attribute("Descripcion")?.Value,
                        //ValorUnitario = concepto.Attribute("ValorUnitario")?.Value,
                        Cantidad = concepto.Attribute("Cantidad")?.Value,
                    }).ToList(),
                Complemento = new CfdiComplemento
                {
                    UUID = comprobante.Element(XName.Get("Complemento", "http://www.sat.gob.mx/cfd/4"))
                        ?.Element(XName.Get("TimbreFiscalDigital", "http://www.sat.gob.mx/TimbreFiscalDigital"))
                        ?.Attribute("UUID")?.Value
                },

            };

            return cfdiComprobante;
        }
    }
}
