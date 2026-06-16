using RefactorTest.Core.Common;
using RefactorTest.Core.Models;

namespace RefactorTest.Core.Services;

public class FeeCalculator
{
    public decimal CalculateProcessingFee(decimal amount, string paymentMethod)
    {
        if (paymentMethod == "bank_transfer")
        {
            return Math.Round(amount * 0.01m, 2);
        }

        var fee = amount * BusinessConstants.BaseProcessingFee + BusinessConstants.FlatFee;
        return Math.Round(fee, 2);
    }

    public decimal CalculateCommission(decimal orderAmount, decimal commissionRate)
    {
        return Math.Round(orderAmount * commissionRate, 2);
    }

    public decimal CalculateDiscount(decimal amount, string tier)
    {
        if (tier == BusinessConstants.PremiumTier)
        {
            return Math.Round(amount * BusinessConstants.VipDiscountRate, 2);
        }
        return 0m;
    }
}
