using System.Collections.Generic;
using System.Web.Http;
using Task3.Models;
using Task3.Repositories;

namespace Task3.Controllers
{
    [RoutePrefix("api/client")]
    public class ClientController : ApiController
    {
        private readonly ClientRepository _repository;

        public ClientController()
        {
            _repository = new ClientRepository();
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
        public IHttpActionResult GetAllClients()
        {
            List<Client> clients = _repository.GetAllClients();
            return Ok(clients);
        }

        [HttpPost]
        [Route("")]
        public IHttpActionResult AddClient([FromBody] Client client)
        {
            if (client == null || string.IsNullOrWhiteSpace(client.Name))
                return BadRequest("Client name is required.");

            _repository.AddClient(client);
            return Ok("Client added successfully.");
        }

        [HttpPut]
        [Route("{id:int}")]
        public IHttpActionResult UpdateClient(int id, [FromBody] Client client)
        {
            if (client == null || string.IsNullOrWhiteSpace(client.Name))
                return BadRequest("Client name is required.");

            client.Id = id;
            _repository.UpdateClient(client);
            return Ok("Client updated successfully.");
        }

        // Updated: Get Client Type Report with optional filtering by type
        [HttpGet]
        [Route("report")]
        public IHttpActionResult GetClientTypeReport(int? type = null)
        {
            List<ClientTypeReport> report;

            if (type.HasValue)
            {
                report = _repository.GetClientTypeReport(type.Value);
            }
            else
            {
                report = _repository.GetClientTypeReport();
            }

            return Ok(report);
        }
    }
}
