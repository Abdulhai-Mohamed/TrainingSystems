using Entities.Models;
using System.Linq.Expressions;

namespace Contraacts
{
    public interface ICompanyRepository
    {
        //CREATE
        void POSTCompany(Company company);

        //READ
        Task<IEnumerable<Company>> GetAllCompinesAsync(bool trackChanges);

        Task<Company> GetCompanyByIdAsync(Guid CompanyId, bool trackChanges);

        Task<IEnumerable<Company>> GetAllCompinesByIdsAsync(IEnumerable<Guid> CompaniesIds, bool trackChanges);

        Task<IEnumerable<Company>> GetCompaniesByConditionSingleAsync(bool trackChanges, Expression<Func<Company, bool>> expression);

        Task<IEnumerable<Company>> GetCompinesByConditionNOTAsync(bool trackChanges, Expression<Func<Company, bool>> expression);

        Task<IEnumerable<Company>> GetCompinesByConditionsANDAsync(bool trackChanges, params Expression<Func<Company, bool>>[] expressions);

        Task<IEnumerable<Company>> GetCompinesByConditionsORAsync(bool trackChanges, params Expression<Func<Company, bool>>[] expressions);

        //UPDATE

        //If you're wondering why you don't explicitly see a call to an update method of the
        //DbContext(SaveChanges or similar), it's because the changes are likely being tracked by the DbContext's
        //change tracker.When you modify an entity that is being tracked by the DbContext, the changes are detected
        //automatically when calling SaveChanges. This is part of Entity Framework's change tracking mechanism.
        ////
        //so you maybe ask when it tracked? inside ValidateEmployeeForCompanyExistsAttribute we get the entity and tracked it
        //we track it in each put/patch method
        //DELETE
        void DeleteCompany(Company company);
    }
}