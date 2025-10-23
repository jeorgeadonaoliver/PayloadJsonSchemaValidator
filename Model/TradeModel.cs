namespace Payload_JsonSchema_Validator.Model
{
    public class TradeModel
    {
        public record ExistingInvestorOnboardingModel(

        string UniqueId,

        string CompanyCode,

        string PortfolioNumber,

        IReadOnlyList<FundTradeDetail> Funds
    );

        public record FundTradeDetail(
            
            int FundCount,

            
            string FundCode,

             
            string UnitClassCode,

           
            decimal SettleAmount,

             
            string TradeReference,

            
            DateTime EffectiveDate
        );
    }
}
