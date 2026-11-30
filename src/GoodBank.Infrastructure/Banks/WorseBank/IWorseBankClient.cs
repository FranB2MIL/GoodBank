namespace GoodBank.Infrastructure.Banks.WorseBank;

internal interface IWorseBankClient
{
    Task<string> PostTransferenciaAsync(string requestXml);
    Task<string> ConsultarAsync(string idOperacion);
}