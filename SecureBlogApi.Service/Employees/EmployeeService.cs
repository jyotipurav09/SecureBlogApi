

using SecureBlogApi.Data.Employees;
using SecureBlogApi.Data.Roles;
using SecureBlogApi.Domain;
using SecureBlogApi.Service.Employees.Dtos;

namespace SecureBlogApi.Service.Employees;
    public class EmployeeService : IEmployeeService
{
    
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IRoleRepository _roleRepository;

        public EmployeeService(IEmployeeRepository employeeRepository,
            IRoleRepository roleRepository
             )
        {
            _employeeRepository = employeeRepository;
            _roleRepository = roleRepository;
        }

        public async Task<int> CreateEmployee(CreateEmployeeDto input)
        {
            var checkEmployee = await _employeeRepository.GetByEmail(input.Email);
            if (checkEmployee != null)

            {
                throw new Exception("Email Id already exists");
            }
            var employee = new Employee();
            employee.Name = input.Name;
            employee.Email = input.Email;
            employee.PasswordHash = input.Password;
            employee.CreatedDate = DateTime.Now;
            employee.RoleId = 1;
            var response = await _employeeRepository.CreateEmployee(employee);
            return response.Id;
        }

        public async Task<LoginResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await _employeeRepository.LoginAsync(dto.Email, dto.Password);
            if(user == null)
       {
            throw new Exception("Invalid username/email or password");
        }
            var role = await _roleRepository.GetById(user.RoleId);

            return new LoginResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = role.Name ?? "User"

            };
        }
        public async Task<bool> ChangePasswordAsync(int id, ChangePasswordDto dto)
        {
            var employee = await _employeeRepository.GetByIdAndPassword(id, dto.OldPassword);


            if (employee == null)
            {
                throw new Exception("Employee Not Found !");
            }



            employee.PasswordHash = dto.NewPassword;


            await _employeeRepository.UpdateEmployee(employee);

            return true;

        }

        public async Task<string> forgetPasswordAsync(string emailId, string ipAddress)
        {
            var checkEmployee = await _employeeRepository.GetByEmail(emailId);
            if (checkEmployee == null)
            {
                throw new Exception("Email Id not Exists !");
            }
            var code= await _employeeRepository.ResetPasswordCode(emailId, checkEmployee.Id, ipAddress);
            return code;
        }

       public async Task ResetPassword(ResetPasswordDto input)
        {
            var result = await _employeeRepository.ValidateResetPasswordCode(input.Code);
            if (result == null)
            {
                throw new Exception("Invalid code");
            }
            var employee = await _employeeRepository.GetById(result.UserId);
            if(employee == null)
            {
                throw new Exception("Employee Not Found !");
            }
            employee.PasswordHash = input.Password;
            await _employeeRepository.UpdateEmployee(employee);
            result.Status = ResetPasswordStatus.Used;
            await _employeeRepository.UpdateResetPasswordCode(result);
        }

        public async Task<EmployeeDto> GetById(int id)
        {
            var result = await _employeeRepository.GetById(id);
            var data = new EmployeeDto()
            {
                Id = result.Id,
                Name = result.Name,
                Email = result.Email,
                IsEnabled = result.IsEnabled
               /* PasswordHash = result.PasswordHash,
                UpdatedDate = result.UpdatedDate,
                CreatedDate = result.CreatedDate*/
            };
            return data;
        }

        public async Task<List<EmployeeDto>> GetAllEmployees()
        {
           var data = await _employeeRepository.GetAllEmployees();
            var employee = data.Select(result => new EmployeeDto()
            {
                Id = result.Id,
                Name = result.Name,
                Email = result.Email,
                IsEnabled = result.IsEnabled
                /*PasswordHash = result.PasswordHash,
                UpdatedDate = result.UpdatedDate,
                CreatedDate = result.CreatedDate
*/                }).ToList();
            return employee;
        }

        public async Task<string> DeleteEmployee(int id)
        {
            await _employeeRepository.DeleteEmployee(id);
            return "Employee Deleted Successfully";
        }

        public async Task<ResetPasswordResponseDto> ResetPasswordById(int id)
        {   
            var user = await  _employeeRepository.GetById(id);
            if (user == null)
            {
                throw new Exception("Invalid user id");
           }
            if(user.RoleId !=3)// user role id 3 is for admin
            {
                throw new Exception("Only admin can reset password");
        }
            //332485
            //349348
            string password = Random.Shared.Next(100000, 999999).ToString();
        await _employeeRepository.ChangeUserPasswordById(id, password);
        var result = new ResetPasswordResponseDto()
        {
            Subject = "Password Reset",
            Body = $"Your new password is :" + password,
            Email = user.Email,
        };
        return result;









    }
    }

