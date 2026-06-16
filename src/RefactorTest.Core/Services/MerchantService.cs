using RefactorTest.Core.Models;
using RefactorTest.Core.Repositories;

namespace RefactorTest.Core.Services;

public interface IMerchantService
{
    Task<Merchant?> GetMerchantAsync(int id);
    Task<List<Merchant>> GetAllMerchantsAsync();
    Task<Merchant> RegisterMerchantAsync(string name, string category, decimal commissionRate);
    Task<MerchantStatsDto> GetMerchantStatsAsync(int id, DateTime start, DateTime end);
}

public class MerchantStatsDto
{
    public int MerchantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int TotalOrders { get; set; }
    public int CompletedOrders { get; set; }
    public decimal GrossRevenue { get; set; }
    public decimal TotalCommission { get; set; }
}

public class MerchantService : IMerchantService
{
    private readonly IMerchantRepository _merchantRepository;
    private readonly IOrderRepository _orderRepository;

    public MerchantService(IMerchantRepository merchantRepository, IOrderRepository orderRepository)
    {
        _merchantRepository = merchantRepository;
        _orderRepository = orderRepository;
    }

    public async Task<Merchant?> GetMerchantAsync(int id)
    {
        return await _merchantRepository.GetByIdAsync(id);
    }

    public async Task<List<Merchant>> GetAllMerchantsAsync()
    {
        return await _merchantRepository.GetAllAsync();
    }

    public async Task<Merchant> RegisterMerchantAsync(string name, string category, decimal commissionRate)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name is required");
        }

        if (commissionRate < 0 || commissionRate > 0.5m)
        {
            throw new ArgumentException("Commission rate must be between 0 and 50%");
        }

        var merchant = new Merchant
        {
            Name = name,
            Category = category,
            CommissionRate = commissionRate,
            IsActive = true
        };

        return await _merchantRepository.AddAsync(merchant);
    }

    public async Task<MerchantStatsDto> GetMerchantStatsAsync(int id, DateTime start, DateTime end)
    {
        var merchant = await _merchantRepository.GetByIdAsync(id);
        if (merchant == null)
        {
            throw new InvalidOperationException($"Merchant {id} not found");
        }

        var orders = await _orderRepository.GetByMerchantIdAsync(id);
        var periodOrders = orders
            .Where(o => o.CreatedAt >= start && o.CreatedAt <= end)
            .ToList();

        decimal grossRevenue = 0m;
        decimal totalCommission = 0m;
        int completedCount = 0;

        foreach (var order in periodOrders)
        {
            if (order.Status == OrderStatus.Completed)
            {
                completedCount++;
                grossRevenue += order.Amount;
                totalCommission += Math.Round(order.Amount * merchant.CommissionRate, 2);
            }
        }

        return new MerchantStatsDto
        {
            MerchantId = merchant.Id,
            Name = merchant.Name,
            Category = merchant.Category,
            TotalOrders = periodOrders.Count,
            CompletedOrders = completedCount,
            GrossRevenue = grossRevenue,
            TotalCommission = totalCommission
        };
    }
}
