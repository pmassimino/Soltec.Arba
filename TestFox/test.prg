suspend
service = CREATEOBJECT("Soltec.ARBA.COTService")
service.baseUrl = "https://cot.test.arba.gov.ar/TransporteBienes/SeguridadCliente/presentarRemitos.do"
service.user = "30708383089"
service.password = "2025Trento$"
pfile = "C:\tmp\cot\TB_30708383089_000000_20251127_000005.txt"
presult = service.EnviarRemito(pfile)
MESSAGEBOX("Success: " + IIF(presult.Result,"ok","fail"))
MESSAGEBOX("Message: " + presult.Message)
MESSAGEBOX("Numero Cot: " + presult.cot)
MESSAGEBOX("Numero Comprobante: " + presult.NumeroComprobante) 
MESSAGEBOX("Codigo Integridad: " + presult.CodigoIntegridad) 