namespace Quick_Dish.Requests.Users
{
    public class UserUpdateDto
    {
        public long? Id { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public bool? Status { get; set; }
        public int? ProfileId { get; set; }
        public string? Password { get; set; }
        public string? AvatarBase64 { get; set; }
    }
}
