using Employee.API.Data;
using Employee.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace Employee.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeRepository _repository;

        public EmployeeController(EmployeeRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_repository.GetEmployees());
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            return Ok(_repository.GetEmployeesById(id));
        }

        [HttpPost]
        public IActionResult Post(global::Employee.API.Models.Employee employee)
        {
            _repository.Insert(employee);
            return Ok();
        }

        [HttpPut]
        public IActionResult Put(global::Employee.API.Models.Employee employee)
        {
            _repository.Update(employee);
            return Ok();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _repository.Delete(id);
            return Ok();
        }
    }
}
