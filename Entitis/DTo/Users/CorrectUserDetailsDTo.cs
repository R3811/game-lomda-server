namespace Entitis.DTo.Users
{
    public class CorrectUserDetailsDTo
    {
        public string SubscriptionPrefix { get; set; } = null!;

        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public bool? ReceiveEmails { get; set; }

        public string Phone { get; set; } = null!;
    }
}
