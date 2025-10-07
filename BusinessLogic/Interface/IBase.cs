
namespace BusinessLogic.Interface
{
    public interface IBase
    {
        Task<IEnumerable<T>> QueryListAsync<T>(string sql, object? parameters = null);
        T? QuerySingle<T>(string sql, object? parameters = null);
    }
}
