namespace Api.Models
{
    public class UserModel
    {
        public Guid? Id { get; set; }
        public string? UserName { get; set; }
        public string? ContactNo {get; set; }
        public string? AadharCardNo { get; set; }
        public string? Email { get; set; }
        public string? Addr { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
