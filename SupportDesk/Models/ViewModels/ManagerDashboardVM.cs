namespace SupportDesk.Models.ViewModels
{
    public class ManagerDashboardVM
    {
        // Requests
        public int TotalRequests { get; set; }
        public int PendingRequests { get; set; }
        public int ResolvedRequests { get; set; }

        // Incidents
        public int TotalIncidents { get; set; }
        public int OpenIncidents { get; set; }
        public int InProgressIncidents { get; set; }
        public int ResolvedIncidents { get; set; }

        // Leaves
        public int TotalLeaves { get; set; }
        public int PendingLeaves { get; set; }
        public int ApprovedLeaves { get; set; }

        // Tables
        public List<ServiceRequest> RecentRequests { get; set; }
        public List<Incident> RecentIncidents { get; set; }
        public List<Leave> RecentLeaves { get; set; }
        public decimal TotalSalaryPaid { get; set; }

        public decimal ThisMonthPayroll { get; set; }

        public Salary HighestPaidEmployee { get; set; }
    }
}