using System.Collections.Generic;
using System.Threading.Tasks;

public interface IItemService
{
    Task<List<Item>> GetAllAsync();
    Task<Item?> GetByIdAsync(string id);
    Task<Item> CreateAsync(Item novoItem);
    Task<Item> UpdateAsync(string id, Item itemAtualizado);
    Task DeleteAsync(string id);
}