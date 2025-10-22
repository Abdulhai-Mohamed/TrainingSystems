using Contraacts;
using Entities.Models;

namespace Repository.Extensions
{
    public class IsActiveCompanySpecification : SingleSpecification<Company>
    {
        public IsActiveCompanySpecification() : base(company => company.IsActive)
        {
        }
    }

    public class IsFANGCompanySpecification : SingleSpecification<Company>
    {
        public IsFANGCompanySpecification() : base(company => company.IsFANG)
        {
        }
    }

    public class IsRichCompanySpecification : SingleSpecification<Company>
    {
        public IsRichCompanySpecification() : base(company => company.ProfitsPerYear > 1000)
        {
        }
    }

    public static class CompanyExtensions
    {
        //we can use the specification maually on single company like:
        //Company c =new();
        //IsFANGCompanySpecification spec=new();
        //spec.IsSatisfiedBy(c)
        ////
        //but how to use it to filter list of companies?
        //either by passing the Expression directly to the db and db filter it
        //or by addanExtension method to the Entity being checked which her is Company
        //and for each company on the list we can run this extension method and inside it run the expression,
        //so lets create it
        public static bool IsActiveSpecification(this Company company)
        {
            IsActiveCompanySpecification IsActiveCompanySpecification = new IsActiveCompanySpecification();
            return IsActiveCompanySpecification.IsSatisfiedBy(company);
        }

        public static bool IsFANGSpecification(this Company company)
        {
            IsFANGCompanySpecification IsFANGCompanySpecification = new IsFANGCompanySpecification();
            return IsFANGCompanySpecification.IsSatisfiedBy(company);
        }

        public static bool SpecificationNOT(this Company company, ISpecificationDesignPattern<Company> specification)
        {
            return specification.IsSatisfiedBy(company);
        }

        public static bool SpecificationAND(this Company company, ISpecificationDesignPattern<Company> specification)
        {
            return specification.IsSatisfiedBy(company);
        }

        public static bool SpecificationOR(this Company company, ISpecificationDesignPattern<Company> specification)
        {
            return specification.IsSatisfiedBy(company);
        }
    }
}