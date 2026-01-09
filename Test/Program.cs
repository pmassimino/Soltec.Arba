// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
Soltec.ARBA.COTService service = new Soltec.ARBA.COTService();
service.baseUrl = "https://cot.test.arba.gov.ar/TransporteBienes/SeguridadCliente/presentarRemitos.do";
service.user = "30708383089";
service.password = "2025Trento$";
string file = "C:\\tmp\\cot\\TB_30708383089_000000_20251127_000003.txt";
var result = service.EnviarRemito(file);
Console.WriteLine("Success: " + result.Result);
Console.WriteLine("Message: " + result.Message);
Console.WriteLine("ResponseRaw: " + result.Cot);
