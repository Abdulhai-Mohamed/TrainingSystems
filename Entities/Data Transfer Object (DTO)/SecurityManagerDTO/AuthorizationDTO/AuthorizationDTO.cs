namespace Entities.Data_Transfer_Object__DTO_.AuthorizationDTO
{
    public class AuthorizationDTO
    {
        public string UserEmail { get; set; }
        public string UserId { get; set; }
        public string RoleId { get; set; }
        public string RoleName { get; set; }
        public string NewRoleName { get; set; }
        public string ClaimName { get; set; }
        public string ClaimValue { get; set; }
        public string oldClaimName { get; set; }
        public string oldClaimValue { get; set; }
        public string newClaimName { get; set; }
        public string newClaimValue { get; set; }
    }
}