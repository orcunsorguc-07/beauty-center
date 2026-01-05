namespace OS.BeautyCenterWebUI.Models.UserContext
{
    public interface ICurrentUser
    {
        public Guid UserId { get; set; }
        public string FullName { get; set; }


        public class CurrentUser : ICurrentUser
        {
            public Guid UserId { get; set; }
            public string FullName { get; set; }
        }
    }
}
