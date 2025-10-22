using Entities.Models;
using Entities.RequestFeatures;

namespace Contraacts
{
    public interface IEmployeeRepository
    {
        //CREATE
        void POSTEmployeeForCompany(Guid companyId, Employee Employee);

        //READ
        Task<PagedList<Employee>> GetEmployeesAsync(Guid companyId, EmployeeParameters EmployeeParameters, bool trackChanges);

        Task<Employee> GetEmployeeByIdAsync(Guid companyId, Guid EmployeeId, bool trackChanges);

        //UPDATE

        //If you're wondering why you don't explicitly see a call to an update method of the
        //DbContext(SaveChanges or similar), it's because the changes are likely being tracked by the DbContext's
        //change tracker.When you modify an entity that is being tracked by the DbContext, the changes are detected
        //automatically when calling SaveChanges. This is part of Entity Framework's change tracking mechanism.
        ////
        //so you maybe ask when it tracked? inside ValidateEmployeeForCompanyExistsAttribute we get the entity and tracked it
        //we track it in each put/patch method
        //DELETE
        void DeleteEmployee(Employee employee);
    }
}