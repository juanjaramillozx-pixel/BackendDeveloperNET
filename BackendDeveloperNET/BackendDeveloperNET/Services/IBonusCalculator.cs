using BackendDeveloperNET.Models;

namespace BackendDeveloperNET.Services
{
    public interface IBonusCalculator
    {
        decimal CalculateYearlyBonus(Employee employee);
    }
}
