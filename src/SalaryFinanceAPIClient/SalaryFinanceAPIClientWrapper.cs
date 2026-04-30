using SalaryFinanceAPIClient.Generated;

namespace SalaryFinanceAPIClient;

public class SalaryFinanceAPIClientWrapper : ISalaryFinanceAPIClient
{
    public ISalaryFinanceAPIClientGenerated Api { get; }

    public SalaryFinanceAPIClientWrapper(HttpClient httpClient)
    {
        Api = new SalaryFinanceAPIClientGenerated(httpClient);
    }
}
