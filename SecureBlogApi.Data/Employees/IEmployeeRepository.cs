

using SecureBlogApi.Domain;

namespace SecureBlogApi.Data.Employees
{
    public interface IEmployeeRepository
    {
        Task<Employee> CreateEmployee(Employee employee);
        Task<Employee?> GetByEmail(string email);

        Task<Employee?> GetById(int id);

        Task<List<Employee>> GetAllEmployees();
        Task<Employee> GetByIdAndPassword(int id,string password);
        Task UpdateEmployee(Employee employee);
        Task DeleteEmployee(int id);
        Task<Employee?> LoginAsync(string email, string password);

        Task<string> ResetPasswordCode(string emailId,int UserId, string ipAddress);
        Task<ResetPasswordCode?> ValidateResetPasswordCode( string code);    
        Task UpdateResetPasswordCode(ResetPasswordCode input);
        Task ChangeUserPasswordById(int id, string newPassword);
    }
}
