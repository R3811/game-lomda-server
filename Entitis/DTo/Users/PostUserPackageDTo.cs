namespace Entitis.DTo.Users
{
    public class PostUserPackageDTo
    {
        public int? UserId { get; set; } = 0;
        public int PackageId { get; set; }
        public DateOnly StartDate { get; set; }
    }
}
