using Ats.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Ats.Utils
{
    public static class FacturaValidator
    {
        public static void ValidarFactura(
            SAPbobsCOM.Company oCompany,
            Retenciones retenciones,
            List<Retenciones> ListaRetencionesCONFACT,
            List<Retenciones> ListaRetencionesSINFACT)
        {
            SAPbobsCOM.Recordset oRecordSet10 = (SAPbobsCOM.Recordset)oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            string codigoentryFACT = "0";
            bool facturaEncontrada = false;
            string fuenteFactura = "NO"; // "OINV", "ODPI", "NO"

            XmlDocument xmlDoc = new XmlDocument();
            XmlNodeList nodes;
            string xmlObject;

            // Buscar en OINV por Serie, Punto, Secuencia
            oRecordSet10.DoQuery("SELECT \"DocEntry\" FROM " + Database.DB_NAME + ".\"OINV\" WHERE \"U_LVS_SERIESUC\" = '" + retenciones.establecimiento + "' AND \"U_LVS_MDSD\"= '" + retenciones.ptoEmision + "' AND \"U_LVS_MDCD\" = '" + retenciones.sec + "'");
            xmlObject = oRecordSet10.GetAsXML();
            xmlDoc.LoadXml(xmlObject);
            nodes = xmlDoc.GetElementsByTagName("row");

            foreach (XmlNode node in nodes)
            {
                XmlNode docEntryNode = node.SelectSingleNode("DocEntry");
                if (docEntryNode != null && docEntryNode.InnerText != "0")
                {
                    codigoentryFACT = docEntryNode.InnerText;
                    facturaEncontrada = true;
                    fuenteFactura = "OINV";
                    break;
                }
            }

            // Buscar en OINV por número de autorización si no se encontró antes
            if (!facturaEncontrada && !string.IsNullOrEmpty(retenciones.numAutDocSustento))
            {
                oRecordSet10.DoQuery("SELECT \"DocEntry\" FROM " + Database.DB_NAME + ".\"OINV\" WHERE \"U_LVS_NROAUTO\" = '" + retenciones.numAutDocSustento + "'");
                xmlObject = oRecordSet10.GetAsXML();
                xmlDoc.LoadXml(xmlObject);
                nodes = xmlDoc.GetElementsByTagName("row");

                foreach (XmlNode node in nodes)
                {
                    XmlNode docEntryNode = node.SelectSingleNode("DocEntry");
                    if (docEntryNode != null && docEntryNode.InnerText != "0")
                    {
                        codigoentryFACT = docEntryNode.InnerText;
                        facturaEncontrada = true;
                        fuenteFactura = "OINV";
                        break;
                    }
                }
            }

            // Buscar en ODPI por Serie, Punto, Secuencia si no se encontró en OINV
            if (!facturaEncontrada)
            {
                oRecordSet10.DoQuery("SELECT \"DocEntry\" FROM " + Database.DB_NAME + ".\"ODPI\" WHERE \"U_LVS_SERIESUC\" = '" + retenciones.establecimiento + "' AND \"U_LVS_MDSD\"= '" + retenciones.ptoEmision + "' AND \"U_LVS_MDCD\" = '" + retenciones.sec + "'");
                xmlObject = oRecordSet10.GetAsXML();
                xmlDoc.LoadXml(xmlObject);
                nodes = xmlDoc.GetElementsByTagName("row");

                foreach (XmlNode node in nodes)
                {
                    XmlNode docEntryNode = node.SelectSingleNode("DocEntry");
                    if (docEntryNode != null && docEntryNode.InnerText != "0")
                    {
                        codigoentryFACT = docEntryNode.InnerText;
                        facturaEncontrada = true;
                        fuenteFactura = "ODPI";
                        break;
                    }
                }
            }

            // Buscar en ODPI por número de autorización si no se encontró antes
            if (!facturaEncontrada && !string.IsNullOrEmpty(retenciones.numAutDocSustento))
            {
                oRecordSet10.DoQuery("SELECT \"DocEntry\" FROM " + Database.DB_NAME + ".\"ODPI\" WHERE \"U_LVS_NROAUTO\" = '" + retenciones.numAutDocSustento + "'");
                xmlObject = oRecordSet10.GetAsXML();
                xmlDoc.LoadXml(xmlObject);
                nodes = xmlDoc.GetElementsByTagName("row");

                foreach (XmlNode node in nodes)
                {
                    XmlNode docEntryNode = node.SelectSingleNode("DocEntry");
                    if (docEntryNode != null && docEntryNode.InnerText != "0")
                    {
                        codigoentryFACT = docEntryNode.InnerText;
                        facturaEncontrada = true;
                        fuenteFactura = "ODPI";
                        break;
                    }
                }
            }

            // Asignar la fuente encontrada
            retenciones.FuenteFactura = fuenteFactura;

            // Clasificación final
            if (!string.IsNullOrEmpty(codigoentryFACT) && codigoentryFACT != "0")
            {
                retenciones.DocEntry = codigoentryFACT;
                ListaRetencionesCONFACT.Add(retenciones);
            }
            else
            {
                ListaRetencionesSINFACT.Add(retenciones);
            }
        }
    }


}
