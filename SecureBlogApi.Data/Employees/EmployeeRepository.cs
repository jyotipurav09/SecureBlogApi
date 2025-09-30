

using Microsoft.EntityFrameworkCore;
using SecureBlogApi.Domain;

namespace SecureBlogApi.Data.Employees
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ProjectContext _context;
        public EmployeeRepository(ProjectContext context)
        {
            _context = context;
        }

        public async Task<Employee> CreateEmployee(Employee employee)
        {
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
            return employee;
        }

        public async Task UpdateEmployee(Employee input)
        {
            _context.Employees.Update(input);
            await _context.SaveChangesAsync();
        }

        public async Task<Employee> GetByEmail(string email)
        {
            return await _context.Employees
                .FirstOrDefaultAsync(e => e.Email == email);
        }

        public async Task<Employee?> LoginAsync(string email, string password)
        {
            return await _context.Employees
              .FirstOrDefaultAsync(e => e.Email == email && e.PasswordHash == password);
        }

        public async Task<Employee> GetByIdAndPassword(int id, string password)
        {
            return await _context.Employees
                .FirstOrDefaultAsync(e => e.Id == id && e.PasswordHash == password);
        }

        public async Task<string> ResetPasswordCode(string emailId, int UserId, string ipAddress)
        {
            var resetCode = new ResetPasswordCode(UserId, emailId, ipAddress);
            _context.ResetPasswordCodes.Add(resetCode);
            await _context.SaveChangesAsync();
            return resetCode.Code;
        }

        public async Task<ResetPasswordCode?> ValidateResetPasswordCode(string code)
        {
            return await _context.ResetPasswordCodes
                .FirstOrDefaultAsync(x => x.Code == code
                && x.ValidDate >= DateTime.UtcNow
                && x.Status == ResetPasswordStatus.Created);
        }

        public async Task UpdateResetPasswordCode(ResetPasswordCode input)
        {
            _context.ResetPasswordCodes.Update(input);
            await _context.SaveChangesAsync();
        }

        public async Task<Employee> GetById(int id)
        {
            return await _context.Employees.FindAsync(id);
        }

        public async Task DeleteEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();

        }

        public Task ChangeUserPasswordById(int id, string newPassword)
        {
               var user =   _context.Employees.Find(id);
               user.PasswordHash = newPassword;
                _context.Employees.Update(user);
                return _context.SaveChangesAsync();

        }

        public async Task<List<Employee>> GetAllEmployees()
        {
           return await _context.Employees.ToListAsync();
        }
    }
}






