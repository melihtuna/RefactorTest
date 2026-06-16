using RefactorTest.Core.Models;

namespace RefactorTest.Core.Repositories;

public interface IMerchantRepository
{
    Task<Merchant?> GetByIdAsync(int id);
    Task<List<Merchant>> GetAllAsync();
    Task<List<Merchant>> GetActiveAsync();
    Task<Merchant> AddAsync(Merchant merchant);
    Task UpdateAsync(Merchant merchant);
}
