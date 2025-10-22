namespace Entities.Data_Transfer_Object__DTO_.SecurityManagerDTO.AuthenticationDTO
{
    public class UpdateUserDTO
    {
        public string CurrentEmail { get; set; }

        public string NewEmail { get; set; }

        public string NewUserName { get; set; }

        public string NewPhnoeNumber { get; set; }

        public string OldPassword { get; set; }

        public string NewPassword { get; set; }
    }
}