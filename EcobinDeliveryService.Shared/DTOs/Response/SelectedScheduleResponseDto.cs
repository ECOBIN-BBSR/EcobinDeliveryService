using System;

namespace EcobinDeliveryService.Shared.DTOs.Response;

public class SelectedScheduleResponseDto
{
    public long Id { get; set; }

    public DateTimeOffset StartAt { get; set; }

    public DateTimeOffset EndAt { get; set; }
}
