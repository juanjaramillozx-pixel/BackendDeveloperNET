namespace BackendDeveloperNET.Models.DTOs
{
    public class UpdateEmployeeDto
    {
        public int EmployeeId { get; set; }  // ID del empleado (para validar que coincide con la URL)
        public string Name { get; set; } = string.Empty;
        public int CurrentPosition { get; set; }
        public decimal Salary { get; set; }
        public int DepartmentId { get; set; }
    }
}