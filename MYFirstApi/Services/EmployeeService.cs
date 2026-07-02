using MyFirstApi.Dto;
using MyFirstApi.Entities;
using MyFirstApi.IService;
using MyFirstApi.Repositories;

namespace MyFirstApi.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }
        public async Task<Tuple<int, List<EmployeeDto>>> GetAllEmployeeAsync()
        {
            try
            {
                var employees = await _employeeRepository.GetAllEmployeesAsync();

                var employeeDtos = employees.Select(x => new EmployeeDto
                {
                    Id = x.Id,
                    CreatedDate = x.CreatedDate,
                    LastModifiedDate = x.LastModifiedDate,
                    Department = x.Department,
                    DOB = x.DOB,
                    Name = x.Name,
                    EmailAddress = x.EmailAddress,
                    Position = x.Position
                }).ToList();

                return new Tuple<int, List<EmployeeDto>>(1, employeeDtos);
            }
            catch (Exception)
            {
                throw;
            }
        }


        public async Task<Tuple<int, string>> CreateEmployee(EmployeeDto employee)
        {
            var existing = await _employeeRepository.EmployeeExistsByEmailAsync(employee.EmailAddress);

            if (existing)
            {
                return new Tuple<int, string>(0, "Employee Already exist With same Email Id");
            }

            var newEmployee = new Employee
            {
                Id = Guid.NewGuid(),
                CreatedDate = DateTime.Now,
                LastModifiedDate = null,
                Department = employee.Department,
                DOB = employee.DOB,
                Name = employee.Name,
                EmailAddress = employee.EmailAddress,
                Position = employee.Position
            };

            await _employeeRepository.CreateEmployeeAsync(newEmployee);

            return new Tuple<int, string>(1, "employee Created Successfully!");
        }



        public async Task<Tuple<int, string>> UpdateEmployee(EmployeeDto employee)
        {
            if (employee == null)
            {
                return new Tuple<int, string>(0, "Please fill All The Details");
            }
            var existing = await _employeeRepository.GetEmployeeByEmailAsync(employee.EmailAddress);

            if (existing == null)
            {
                return new Tuple<int, string>(0, "Employee Not Exist With This Email Id");
            }

            existing.Position = string.IsNullOrWhiteSpace(employee.Position) ? existing.Position : employee.Position;
            existing.DOB = employee.DOB ?? existing.DOB;
            existing.Name = string.IsNullOrWhiteSpace(employee.Name) ? existing.Name : employee.Name;
            existing.EmailAddress = string.IsNullOrWhiteSpace(employee.EmailAddress) ? existing.EmailAddress : employee.EmailAddress;
            existing.Department = string.IsNullOrWhiteSpace(employee.Department) ? existing.Department : employee.Department;
            existing.LastModifiedDate = DateTime.Now;

            await _employeeRepository.UpdateEmployeeAsync(existing);

            return new Tuple<int, string>(1, "employee Updated Successfully!");
        }


        public async Task<Tuple<int, string>> DeleteEmployee(Guid id)
        {
            var data = await _employeeRepository.GetEmployeeByIdAsync(id);

            if (data == null)
            {
                return new Tuple<int, string>(0, "Employee Not Exist With This Id");
            }

            await _employeeRepository.DeleteEmployeeAsync(id);

            return new Tuple<int, string>(0, "Employee Deleted Successfully!");
        }


        public async Task<Tuple<int, EmployeeDto>> GetEmployeeById(Guid id)
        {
            var data = await _employeeRepository.GetEmployeeByIdAsync(id);

            if (data == null)
            {
                return new Tuple<int, EmployeeDto>(0, null);
            }

            var employeeDto = new EmployeeDto
            {
                Id = data.Id,
                CreatedDate = data.CreatedDate,
                LastModifiedDate = data.LastModifiedDate,
                Department = data.Department,
                DOB = data.DOB,
                Name = data.Name,
                EmailAddress = data.EmailAddress,
                Position = data.Position
            };

            return new Tuple<int, EmployeeDto>(1, employeeDto);
        }
    }
}
