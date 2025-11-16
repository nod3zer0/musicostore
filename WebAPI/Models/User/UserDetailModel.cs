using MusicoStore.Models.Address;

namespace MusicoStore.Models.User
{
    public class UserDetailModel
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public bool IsActive { get; set; }

        public List<AddressModel> Addresses { get; set; } = new();
    }
}
