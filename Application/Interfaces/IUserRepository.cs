using WebApi.DTOs;

public interface IUserRepository
{
    Task AddAsync(ApplicationUser User);
    Task<ApplicationUser?> GetByIdAsync(int id);
    Task DeleteAsync(int User);
    Task UpdateAsync(ApplicationUser User);
    Task<PagedResult<ApplicationUser>> GetAllUsersAsync(UserFilter filter, PagedQuery query);
    Task<List<ApplicationUser>> GetAllOrdersOfWaiterByIdAsync(string WaiterId);
}