using Microsoft.AspNetCore.Mvc;
using MultiLayerDemo.Application.Interfaces;

namespace MultiLayerDemo.Web.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ICustomerService _service;

        public CustomerController(ICustomerService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            var customers = _service.GetAll();
            if(customers == null || customers.Count == 0)
            {
                return Content("No customers found.");
            }
            return View(customers);
        }
    }
}
