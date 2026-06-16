using RefactorTest.Core.Data;
using RefactorTest.Core.Models;

namespace RefactorTest.Core.Repositories;

public class MerchantRepository : IMerchantRepository
{
    private readonly InMemoryDataStore _store;

    public MerchantRepository(InMemoryDataStore store)
    {
        _store = store;
    }

    public async Task<Merchant?> GetByIdAsync(int id)
    {
        await SimulateDbLatency();
        return _store.Merchants.FirstOrDefault(m => m.Id == id);
    }

    public async Task<List<Merchant>> GetAllAsync()
    {
        await SimulateDbLatency();
        return _store.Merchants.ToList();
    }

    public async Task<List<Merchant>> GetActiveAsync()
    {
        await SimulateDbLatency();
        return _store.Merchants.Where(m => m.IsActive).ToList();
    }

    public async Task<Merchant> AddAsync(Merchant merchant)
    {
        await SimulateDbLatency();
        merchant.Id = _store.NextMerchantId++;
        merchant.JoinedAt = DateTime.UtcNow;
        _store.Merchants.Add(merchant);
        return merchant;
    }

    public async Task UpdateAsync(Merchant merchant)
    {
        await SimulateDbLatency();
        var existing = _store.Merchants.FirstOrDefault(m => m.Id == merchant.Id);
        if (existing != null)
        {
            existing.Name = merchant.Name;
            existing.Category = merchant.Category;
            existing.CommissionRate = merchant.CommissionRate;
            existing.IsActive = merchant.IsActive;
        }
    }

    private static async Task SimulateDbLatency()
    {
        await Task.Delay(1);
    }
}
