namespace Quick_Dish.Models
{
    public partial class User
    {
        public bool IsEmployee => Employee != null;
    }
}
