namespace SupportDesk.Models.ViewModels
{
    public class EmployeeDetailsVM
    {
        public User Employee { get; set; }

        public int TotalIncidents { get; set; }
        public int TotalRequests { get; set; }
        public int TotalLeaves { get; set; }

        public decimal LastSalary { get; set; }

        public List<Incident> RecentIncidents { get; set; }
        public List<ServiceRequest> RecentRequests { get; set; }
    }
}