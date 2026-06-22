namespace SupportDesk.Models.ViewModels
{
    public class AdminDashboardVM
    {
        // Cards
        public int TotalRequests { get; set; }
        public int PendingRequests { get; set; }
        public int ResolvedRequests { get; set; }

        public int TotalIncidents { get; set; }
        public int OpenIncidents { get; set; }

        public int TotalLeaves { get; set; }
        public int InProgressIncidents { get; set; }
        public int ResolvedIncidents { get; set; }
        // Tables
        public List<ServiceRequest> RecentRequests { get; set; }
        public List<Incident> RecentIncidents { get; set; }
        public List<Leave> RecentLeaves { get; set; }
    }
}
