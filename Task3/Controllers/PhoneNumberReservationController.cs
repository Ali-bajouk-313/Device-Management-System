using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Http;
using Task3.Models;
using Task3.Repositories;
using static Task3.Models.Client;

namespace Task3.Controllers
{
    [RoutePrefix("api/phoneNumberReservations")]
    public class PhoneNumberReservationController : ApiController
    {
        private readonly PhoneNumberReservationRepository _repository = new PhoneNumberReservationRepository();

        [HttpGet, Route("")]
        public IEnumerable<PhoneNumberReservation> GetAll()
        {
            return _repository.GetAllReservations();
        }

        [HttpGet, Route("client/{clientId:int}")]
        public IEnumerable<Phone> GetActiveReservationsByClient(int clientId)
        {
            return _repository.GetActiveReservationsByClient(clientId);
        }

        [HttpPost, Route("reserve")]
        public IHttpActionResult Reserve([FromBody] ReservationRequest request)
        {
            if (request == null || request.ClientId <= 0 || request.PhoneNumberId <= 0)
                return BadRequest("❌ Invalid request data. Please provide both ClientId and PhoneNumberId.");

            try
            {
                _repository.ReservePhoneNumber(request.ClientId, request.PhoneNumberId);
                return Ok("✅ Phone number reserved successfully.");
            }
            catch (InvalidOperationException ex)
            {
                return Content(HttpStatusCode.Conflict, "⚠️ " + ex.Message);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpPost, Route("unreserve")]
        public IHttpActionResult Unreserve([FromBody] ReservationRequest request)
        {
            if (request == null || request.ClientId <= 0 || request.PhoneNumberId <= 0)
                return BadRequest("❌ Invalid request data. Please provide both ClientId and PhoneNumberId.");

            try
            {
                var activeReservations = _repository.GetActiveReservationsByClient(request.ClientId);
                bool isReservedByClient = activeReservations.Any(p => p.Id == request.PhoneNumberId);

                if (!isReservedByClient)
                    return BadRequest("⚠️ This phone number is not currently reserved by the client.");

                _repository.UnreservePhoneNumber(request.ClientId, request.PhoneNumberId);
                return Ok("✅ Phone number unreserved successfully.");
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpGet, Route("statusReport")]
        public IHttpActionResult GetPhoneNumberStatusReport(int? deviceId = null, string status = null)
        {
            try
            {
                var report = _repository.GetPhoneNumberStatusReport(deviceId, status);
                return Ok(report);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        public class ReservationRequest
        {
            public int ClientId { get; set; }
            public int PhoneNumberId { get; set; }
        }

        public class PhoneNumberStatusReport
        {
            public string Device { get; set; }
            public string PhoneNumberStatus { get; set; }
            public int NumberOfPhoneNumbers { get; set; }
        }
    }
}
