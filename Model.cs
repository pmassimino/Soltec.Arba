using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Soltec.ARBA
{
    [ComVisible(true)]
    public class COTResult
    {        
        public string Message { get; set; } = "";
        public string CodigoError { get; set; } = "";
        public string CuitEmpresa { get; set; } = "";
        public string NumeroComprobante { get; set; } = "";
        public string NombreArchivo { get; set; }
        public string CodigoIntegridad { get; set; } = "";
        public string Cot { get; set; } = "";
        public string NumeroUnico { get; set; } = "";
        public bool Result { get; set; } = false;
        public string ResponseRaw { get; set; } = "";
    }
    

// Clase para el formato de error alternativo
[XmlRoot("TBError")]
    public class TBError
    {
        [XmlElement("tipoError")]
        public string TipoError { get; set; }

        [XmlElement("codigoError")]
        public string CodigoError { get; set; }

        [XmlElement("mensajeError")]
        public string MensajeError { get; set; }
    }

    // Clase base para manejar ambos tipos de respuesta
    [XmlRoot("ROOT")]
    public class ArbaResponse
    {
        [XmlElement("TBCOMPROBANTE")]
        public TbComprobante Comprobante { get; set; }

        [XmlElement("TBError")]
        public TBError Error { get; set; }

        [XmlIgnore]
        public bool IsError => Error != null;
    }

    [XmlRoot("TBCOMPROBANTE")]
    public class TbComprobante
    {
        [XmlElement("cuitEmpresa")]
        public string CuitEmpresa { get; set; }

        [XmlElement("numeroComprobante")]
        public string NumeroComprobante { get; set; }

        [XmlElement("nombreArchivo")]
        public string NombreArchivo { get; set; }

        [XmlElement("codigoIntegridad")]
        public string CodigoIntegridad { get; set; }

        [XmlElement("validacionesRemitos")]
        public ValidacionesRemitos ValidacionesRemitos { get; set; }
    }

    public class ValidacionesRemitos
    {
        [XmlAttribute("class")]
        public string Class { get; set; }

        [XmlElement("remito")]
        public List<Remito> Remitos { get; set; }
    }

    public class Remito
    {
        [XmlElement("numeroUnico")]
        public string NumeroUnico { get; set; }

        [XmlElement("procesado")]
        public string Procesado { get; set; }

        [XmlElement("cot")]
        public string Cot { get; set; }

        [XmlElement("errores")]
        public Errores Errores { get; set; }
    }

    public class Errores
    {
        [XmlAttribute("class")]
        public string Class { get; set; }

        [XmlElement("error")]
        public List<Error> ErrorList { get; set; }
    }

    public class Error
    {
        [XmlElement("codigo")]
        public string Codigo { get; set; }

        [XmlElement("descripcion")]
        public string Descripcion { get; set; }
    }
}
