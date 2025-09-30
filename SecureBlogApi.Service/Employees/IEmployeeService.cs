

using SecureBlogApi.Service.Employees.Dtos;

namespace SecureBlogApi.Service.Employees
{
    public interface IEmployeeService
    {
        Task<int> CreateEmployee(CreateEmployeeDto employee);

        Task<EmployeeDto> GetById(int id);
        Task<List<EmployeeDto>> GetAllEmployees();
        Task<String> DeleteEmployee(int id);
       Task<LoginResponseDto> LoginAsync (LoginDto dto);
        Task<bool> ChangePasswordAsync(int id, ChangePasswordDto dto);
        Task<string> forgetPasswordAsync(string emailId, string ipAddress);
        Task<ResetPasswordResponseDto> ResetPasswordById(int id);


    }
}
