using Contraacts;
using Entities;
using Entities.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Repository
{
    public class CompanyRepository : RepositoryBase<Company>, ICompanyRepository
    {
        public CompanyRepository(RepositoryContext RepositoryContext) : base(RepositoryContext)
        {
        }

        //3-see Miscellaneous about Members of a class

        //CREATE
        public void POSTCompany(Company company) =>
            Create(company);

        //READ
        public async Task<IEnumerable<Company>> GetAllCompinesAsync(bool trackChanges) =>
           await FindAll(trackChanges).OrderBy(company => company.Name).ToListAsync();

        //note we here fixed and write the condition manually
        public async Task<Company> GetCompanyByIdAsync(Guid CompanyId, bool trackChanges) =>
           await FindByConditionSingle(company => company.Id.Equals(CompanyId), trackChanges).SingleOrDefaultAsync();

        //note we here fixed and write the condition manually
        public async Task<IEnumerable<Company>> GetAllCompinesByIdsAsync(IEnumerable<Guid> CompaniesIds, bool trackChanges) =>
                     await FindByConditionSingle(company => CompaniesIds.Contains(company.Id), trackChanges).ToListAsync();

        //note we here have Single dynamic condition
        public async Task<IEnumerable<Company>> GetCompaniesByConditionSingleAsync(bool trackChanges, Expression<Func<Company, bool>> expression) =>
             await FindByConditionSingle(expression, trackChanges).ToListAsync();//note that in Single and NOT  we returned list not single or default because the expression may return list of achevied rows, and we didnot do that in the above methods because we was check expressoin by unique property and it is the Id, so no way to return multiple rows

        //note we here have Single dynamic NOT condition
        public async Task<IEnumerable<Company>> GetCompinesByConditionNOTAsync(bool trackChanges, Expression<Func<Company, bool>> expression) =>
                   await FindByConditionNot(trackChanges, expression).ToListAsync();//note that in Single and NOT  we returned list not single or default because the expression may return list of achevied rows, and we didnot do that in the above methods because we was check expressoin by unique property and it is the Id, so no way to return multiple rows

        //note we here have Multiple dynamic AND conditions
        public async Task<IEnumerable<Company>> GetCompinesByConditionsANDAsync(bool trackChanges, params Expression<Func<Company, bool>>[] expressions) =>
                    await FindByConditionsAND(trackChanges, expressions).ToListAsync();

        //note we here have Multiple dynamic OR conditions
        public async Task<IEnumerable<Company>> GetCompinesByConditionsORAsync(bool trackChanges, params Expression<Func<Company, bool>>[] expressions) =>
                     await FindByConditionsOR(trackChanges, expressions).ToListAsync();

        //UPDATE

        //DELETE
        public void DeleteCompany(Company company) =>
            Delete(company);
    }
}