namespace BackendDeveloperNET.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int CurrentPosition { get; set; }
        public decimal Salary { get; set; }
        public int DepartmentId { get; set; }
        public Department Department { get; set; } = null!;
        public ICollection<PositionHistory> PositionHistories { get; set; } = new List<PositionHistory>();
        public ICollection<EmployeeProject> EmployeeProjects { get; set; } = new List<EmployeeProject>();

        // Historial de posiciones
        //public List<PositionHistory> PositionHistories { get; set; } = new List<PositionHistory>();
    }
}
