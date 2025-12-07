using System.Collections.Generic;
using System.Web.Http;
using Task3.Models;
using Task3.Repositories;

namespace Task3.Controllers
{
    [RoutePrefix("api/phone")]
    public class PhoneController : ApiController
    {
        private readonly PhoneRepository _repository;

        public PhoneController()
        {
            _repository = new PhoneRepository();
        }

        [HttpGet]
        [Route("testconnection")]
        public IHttpActionResult TestConnection()
        {
            bool isConnected = _repository.TestConnection();

            if (isConnected)
                return Ok("✅ Database connected successfully!");
            else
                return InternalServerError(new System.Exception("❌ Failed to connect to the database!"));
        }


        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAllPhones()
        {
            List<Phone> phones = _repository.GetAllPhones();
            return Ok(phones);
        }

        [HttpPost]
        [Route("")]
        public IHttpActionResult AddPhone([FromBody] Phone phone)
        {
            if (phone == null || string.IsNullOrWhiteSpace(phone.Number))
                return BadRequest("Phone number is required.");

            _repository.AddPhone(phone);
            return Ok("Phone added successfully.");
        }

        [HttpPut]
        [Route("{id:int}")]
        public IHttpActionResult UpdatePhone(int id, [FromBody] Phone phone)
        {
            if (phone == null || string.IsNullOrWhiteSpace(phone.Number))
                return BadRequest("Phone number is required.");

            phone.Id = id;
            _repository.UpdatePhone(phone);
            return Ok("Phone updated successfully.");
        }
    }
}
