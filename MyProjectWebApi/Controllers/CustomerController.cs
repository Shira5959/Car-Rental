using DTO;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MyProjectWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        // GET: api/<CustomerController>
        [HttpGet]
        public IEnumerable<CustomerDTO> Get()
        {
            return new BLL.CustomerBL().GetAllCustomers();
        }

        // GET api/<CustomerController>/5
        [HttpGet("{id}")]
        public CustomerDTO? Get(int id)
        {
            return new BLL.CustomerBL().GetCustomerById(id);
        }

        // POST api/<CustomerController>
        [HttpPost]
        public bool Post([FromBody] CustomerDTO value)
        {
            return new BLL.CustomerBL().AddCustomer(value);
        }

        // PUT api/<CustomerController>/5
        [HttpPut("{id}")]
        public bool Put(int id, [FromBody] CustomerDTO value)
        {
            return new BLL.CustomerBL().UpdateCustomer(id, value);
        }

        // DELETE api/<CustomerController>/5
        [HttpDelete("{id}")]
        public bool Delete(int id)
        {
            return new BLL.CustomerBL().DeleteCustomer(id);
        }
    }
}