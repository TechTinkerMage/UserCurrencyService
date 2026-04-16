namespace WpfClient.Models;

public class CurrencyModel
{
    public int Id { get; set; }
    public string CharCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Rate { get; set; }
    public int Nominal { get; set; }
}
