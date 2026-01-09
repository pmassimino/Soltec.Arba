using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using System.Xml;
using System.IO;

namespace Soltec.ARBA
{
    public class ArbaXmlParser
    {
        public static COTResult ParseToCOTResult(string xmlContent)
        {
            var result = new COTResult
            {
                ResponseRaw = xmlContent
            };

            if (string.IsNullOrEmpty(xmlContent))
            {
                result.Message = "Respuesta vacía del servidor";
                return result;
            }

            try
            {
                // Usar Encoding ISO-8859-1 para la deserialización
                var encoding = Encoding.GetEncoding("ISO-8859-1");
                var bytes = encoding.GetBytes(xmlContent);

                using (var stream = new MemoryStream(bytes))
                {
                    var xmlDoc = new XmlDocument();
                    xmlDoc.Load(stream);

                    stream.Position = 0;

                    // CASO 1: Es un error TBError
                    if (xmlDoc.DocumentElement.Name == "TBError")
                    {
                        var serializer = new XmlSerializer(typeof(TBError));
                        var error = (TBError)serializer.Deserialize(stream);

                        result.Result = false;
                        result.Message = error.MensajeError;
                        result.CodigoError = error.CodigoError;
                        return result;
                    }

                    // CASO 2: Es un TBCOMPROBANTE
                    if (xmlDoc.DocumentElement.Name == "TBCOMPROBANTE")
                    {
                        var serializer = new XmlSerializer(typeof(TbComprobante));
                        var comprobante = (TbComprobante)serializer.Deserialize(stream);

                        // Extraer datos básicos del comprobante
                        result.CuitEmpresa = comprobante.CuitEmpresa;
                        result.NumeroComprobante = comprobante.NumeroComprobante;
                        result.NombreArchivo = comprobante.NombreArchivo;
                        result.CodigoIntegridad = comprobante.CodigoIntegridad;

                        // Verificar si hay remitos
                        if (comprobante.ValidacionesRemitos?.Remitos?.Count > 0)
                        {
                            var remito = comprobante.ValidacionesRemitos.Remitos[0]; // Tomamos el primero
                            result.NumeroUnico = remito.NumeroUnico;

                            // Determinar si fue exitoso
                            bool tieneErrores = remito.Errores?.ErrorList?.Count > 0 ||
                                               remito.Procesado?.ToUpper() == "NO";

                            result.Result = !tieneErrores;

                            if (tieneErrores)
                            {
                                // Construir mensaje de error
                                if (remito.Errores?.ErrorList?.Count > 0)
                                {
                                    var errores = remito.Errores.ErrorList
                                        .Select(e => $"Error {e.Codigo}: {e.Descripcion}")
                                        .ToList();
                                    result.Message = string.Join("; ", errores);
                                    result.CodigoError = remito.Errores.ErrorList[0].Codigo;
                                }
                                else
                                {
                                    result.Message = $"Remito {remito.NumeroUnico} no procesado";
                                    result.CodigoError = "NO_PROC";
                                }
                            }
                            else
                            {
                                // Éxito
                                result.Cot = remito.Cot;
                                result.Message = $"Remito {remito.NumeroUnico} procesado exitosamente";
                                if (!string.IsNullOrEmpty(remito.Cot))
                                {
                                    result.Message += $". COT: {remito.Cot}";
                                }
                            }
                        }
                        else
                        {
                            result.Result = false;
                            result.Message = "No se encontraron remitos en la respuesta";
                        }

                        return result;
                    }

                    // CASO 3: Formato no reconocido
                    result.Result = false;
                    result.Message = $"Formato XML no reconocido: {xmlDoc.DocumentElement.Name}";
                    return result;
                }
            }
            catch (Exception ex)
            {
                result.Result = false;
                result.Message = $"Error al parsear XML: {ex.Message}";
                return result;
            }
        }

        // Clases auxiliares para el parseo interno
        [XmlRoot("TBError")]
        public class TBError
        {
            [XmlElement("tipoError")] public string TipoError { get; set; }
            [XmlElement("codigoError")] public string CodigoError { get; set; }
            [XmlElement("mensajeError")] public string MensajeError { get; set; }
        }

        [XmlRoot("TBCOMPROBANTE")]
        public class TbComprobante
        {
            [XmlElement("cuitEmpresa")] public string CuitEmpresa { get; set; }
            [XmlElement("numeroComprobante")] public string NumeroComprobante { get; set; }
            [XmlElement("nombreArchivo")] public string NombreArchivo { get; set; }
            [XmlElement("codigoIntegridad")] public string CodigoIntegridad { get; set; }
            [XmlElement("validacionesRemitos")] public ValidacionesRemitos ValidacionesRemitos { get; set; }
        }

        public class ValidacionesRemitos
        {
            [XmlAttribute("class")] public string Class { get; set; }
            [XmlElement("remito")] public List<Remito> Remitos { get; set; }
        }

        public class Remito
        {
            [XmlElement("numeroUnico")] public string NumeroUnico { get; set; }
            [XmlElement("procesado")] public string Procesado { get; set; }
            [XmlElement("cot")] public string Cot { get; set; }
            [XmlElement("errores")] public Errores Errores { get; set; }
        }

        public class Errores
        {
            [XmlAttribute("class")] public string Class { get; set; }
            [XmlElement("error")] public List<Error> ErrorList { get; set; }
        }

        public class Error
        {
            [XmlElement("codigo")] public string Codigo { get; set; }
            [XmlElement("descripcion")] public string Descripcion { get; set; }
        }
    }
}
