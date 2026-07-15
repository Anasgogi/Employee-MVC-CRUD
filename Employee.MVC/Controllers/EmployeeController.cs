using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace Employee.MVC.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly HttpClient _client;

        public EmployeeController(IHttpClientFactory factory)
        {
            _client = factory.CreateClient();
            _client.BaseAddress = new Uri("https://localhost:7045/");
        }

        public async Task<IActionResult> Index()
        {
            var employees = await _client.GetFromJsonAsync<List<global::Employee.MVC.Models.Employee>>("api/Employee");
            return View(employees);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(global::Employee.MVC.Models.Employee employee)
        {
            if (employee.Id == 0)
            {
                await _client.PostAsJsonAsync("api/Employee", employee);
            }
            else
            {
                await _client.PutAsJsonAsync("api/Employee", employee);
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            var employee = await _client.GetFromJsonAsync<global::Employee.MVC.Models.Employee>($"api/Employee/{id}");
            return View("Create", employee);
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _client.DeleteAsync($"api/Employee/{id}");
            return RedirectToAction("Index");
        }
    }
}