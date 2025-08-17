using BackendDeveloperNET.Models;

namespace BackendDeveloperNET.Services
{
    // Calcula el bonus usando Strategy Pattern (Patron)
    public class BonusCalculator : IBonusCalculator
    {
        public decimal CalculateYearlyBonus(Employee employee)
        {
            if (IsManager(employee))
                return employee.Salary * 0.20M;
            return employee.Salary * 0.10M;
        }

        private bool IsManager(Employee employee)
        {
            // Se puede extender para diferentes tipos de managers
            return employee.CurrentPosition >= 100; // ejemplo: posiciones >=100 son managers
        }
    }
}
