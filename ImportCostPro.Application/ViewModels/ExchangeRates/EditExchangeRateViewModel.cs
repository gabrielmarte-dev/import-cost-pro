namespace ImportCostPro.Application.ViewModels.ExchangeRates;

public class EditExchangeRateViewModel : CreateExchangeRateViewModel
{
    public int Id { get; set; }
    public bool IsUsedInCalculation { get; set; }
}