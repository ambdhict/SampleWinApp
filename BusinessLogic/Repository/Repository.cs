using BusinessLogic.Interface;
using BusinessLogic.Model;

namespace BusinessLogic.Repository;

public class Repository
{
    private readonly IBase _Base;

    public Repository(IBase Base)
    {
        _Base = Base;
    }

    public string GetCustomerName(Guid id)
    {
        var qry = "SELECT * FROM [Employee] WHERE Id = @Id";
        var customer = _Base.QuerySingle<User>(qry, new { Id = id });
        return customer?.FirstName ?? "Unknown";
    }
}
