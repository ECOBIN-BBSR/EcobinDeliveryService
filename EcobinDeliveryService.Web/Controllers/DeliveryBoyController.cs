using EcobinDeliveryService.Service.Abstractions;
using EcobinDeliveryService.Shared.DTOs.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EcobinDeliveryService.Web.Controllers
{
    [Route("api/delivery-boys")]
    [ApiController]
    [Authorize(Roles = "DeliveryBoy")]
    public class DeliveryBoyController : ControllerBase
    {
        private readonly IGetAvailableDeliveriesService _getAvailableDeliveriesService;
        private readonly IAcceptDeliveryBoyService _acceptDeliveryBoyService;
        private readonly IConfirmDeliveryPickupService _confirmDeliveryPickupService;
        private readonly IStartTransportationService _startTransportationService;
        private readonly IFailDeliveryByDeliveryBoyService _failDeliveryByDeliveryBoyService;

        public DeliveryBoyController(
            IGetAvailableDeliveriesService getAvailableDeliveriesService,
            IAcceptDeliveryBoyService acceptDeliveryBoyService,
            IConfirmDeliveryPickupService confirmDeliveryPickupService,
            IStartTransportationService startTransportationService,
            IFailDeliveryByDeliveryBoyService failDeliveryByDeliveryBoyService)
        {
            _getAvailableDeliveriesService = getAvailableDeliveriesService;
            _acceptDeliveryBoyService = acceptDeliveryBoyService;
            _confirmDeliveryPickupService = confirmDeliveryPickupService;
            _startTransportationService = startTransportationService;
            _failDeliveryByDeliveryBoyService = failDeliveryByDeliveryBoyService;
        }

        [HttpGet("available")]
        public async Task<IActionResult> GetAvailableDeliveries()
        {
            var result = await _getAvailableDeliveriesService.HandleAsync();

            return Ok(result);
        }

        [HttpPost("{id:long}/accept")]
        public async Task<IActionResult> AcceptDelivery(long id)
        {
            if (id <= 0)
                return BadRequest(new
                {
                    message = "Invalid delivery ID."
                });

            var deliveryBoyIdClaim = User.FindFirst("sub")?.Value;

            if (!long.TryParse(deliveryBoyIdClaim, out var deliveryBoyId))
                return Unauthorized(new
                {
                    message = "Invalid Delivery Boy identity."
                });

            var result = await _acceptDeliveryBoyService.HandleAsync(
                id,
                deliveryBoyId);

            if (!result)
            {
                return Conflict(new
                {
                    message = "This delivery is no longer available. It may already have been assigned."
                });
            }

            return Ok(new
            {
                message = "Delivery accepted successfully.",
                deliveryId = id,
                deliveryBoyId,
                status = "DeliveryAssigned"
            });
        }

        [HttpPost("{id:long}/pickup")]
        public async Task<IActionResult> ConfirmPickup(long id)
        {
            if (id <= 0)
                return BadRequest(new
                {
                    message = "Invalid delivery ID."
                });

            var deliveryBoyIdClaim = User.FindFirst("sub")?.Value;

            if (!long.TryParse(deliveryBoyIdClaim, out var deliveryBoyId))
                return Unauthorized(new
                {
                    message = "Invalid Delivery Boy identity."
                });

            var result = await _confirmDeliveryPickupService.HandleAsync(
                id,
                deliveryBoyId);

            if (!result)
                return Conflict(new
                {
                    message = "Pickup cannot be confirmed. The delivery may not be assigned to you or is in an invalid status."
                });

            return Ok(new
            {
                message = "Waste pickup confirmed successfully.",
                deliveryId = id,
                status = "Pickup"
            });
        }

        [HttpPost("{id:long}/in-transit")]
        public async Task<IActionResult> StartTransportation(long id)
        {
            if (id <= 0)
                return BadRequest(new
                {
                    message = "Invalid delivery ID."
                });

            var deliveryBoyIdClaim = User.FindFirst("sub")?.Value;

            if (!long.TryParse(deliveryBoyIdClaim, out var deliveryBoyId))
                return Unauthorized(new
                {
                    message = "Invalid Delivery Boy identity."
                });

            var result = await _startTransportationService.HandleAsync(
                id,
                deliveryBoyId);

            if (!result)
                return Conflict(new
                {
                    message = "Transportation cannot be started. The delivery may not be assigned to you or pickup has not been confirmed."
                });

            return Ok(new
            {
                message = "Transportation started successfully.",
                deliveryId = id,
                status = "InTransit"
            });
        }

        [HttpPost("{id:long}/fail")]
        public async Task<IActionResult> FailDelivery(
            long id,
            [FromBody] FailDeliveryByDeliveryBoyRequestDto request)
        {
            if (id <= 0)
                return BadRequest(new { message = "Invalid delivery ID." });

            if (string.IsNullOrWhiteSpace(request.Reason))
                return BadRequest(new { message = "Failure reason is required." });

            var deliveryBoyIdClaim = User.FindFirst("sub")?.Value;

            if (!long.TryParse(deliveryBoyIdClaim, out var deliveryBoyId))
                return Unauthorized(new { message = "Invalid Delivery Boy identity." });

            var result = await _failDeliveryByDeliveryBoyService.HandleAsync(
                id,
                deliveryBoyId,
                request.Reason);

            if (!result)
                return Conflict(new
                {
                    message = "The delivery cannot be marked as failed. Verify its assignment and current status."
                });

            return Ok(new
            {
                message = "Delivery marked as failed successfully.",
                deliveryId = id,
                status = "Failed"
            });
        }
    }
}
