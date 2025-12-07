using System.Collections.Generic;
using System.Web.Http;
using Task3.Models;
using Task3.Repositories;

namespace Task3.Controllers
{
    [RoutePrefix("api/device")]
    public class DeviceController : ApiController
    {
        private readonly DeviceRepository _repository;

        public DeviceController()
        {
            _repository = new DeviceRepository();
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
        public IHttpActionResult GetAllDevices()
        {
            List<Device> devices = _repository.GetAllDevices();
            return Ok(devices);
        }

        [HttpPost]
        [Route("")]
        public IHttpActionResult AddDevice([FromBody] Device device)
        {
            if (device == null || string.IsNullOrWhiteSpace(device.Name))
                return BadRequest("Device name is required.");

            _repository.AddDevice(device);
            return Ok("Device added successfully.");
        }

        [HttpPut]
        [Route("{id:int}")]
        public IHttpActionResult UpdateDevice(int id, [FromBody] Device device)
        {
            if (device == null || string.IsNullOrWhiteSpace(device.Name))
                return BadRequest("Device name is required.");

            device.Id = id; 

            _repository.UpdateDevice(device);
            return Ok("Device updated successfully.");
        }
    }
}
