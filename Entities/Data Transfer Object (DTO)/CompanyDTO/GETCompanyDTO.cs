namespace Entities.Data_Transfer_Object__DTO_.CompanyDTO
{
    public class GETCompanyDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string FullAddress { get; set; }
        public bool IsActive { get; set; }
        public bool IsFANG { get; set; }
        public int ProfitsPerYear { get; set; }
    }
}