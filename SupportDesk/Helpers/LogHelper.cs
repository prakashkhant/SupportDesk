using SupportDesk.Models;

namespace SupportDesk.Helpers
{
    public static class LogHelper
    {
        public static void AddLog(
            SupportDeskDbContext context,
            int userId,
            string action,
            string details)
        {
            Log log = new Log()
            {
                UserId = userId,
                Action = action,
                Details = details,
                CreatedDate = DateTime.Now
            };

            context.Logs.Add(log);

            context.SaveChanges();
        }
    }
}