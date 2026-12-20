namespace MebelOrg.Models
{
    public class User
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public string FullName { get; set; }
        public string Login { get; set; }

        public bool IsAdmin => RoleId == 1;
        public bool IsManager => RoleId == 2;
        public bool IsClient => RoleId == 3;
    }
}
