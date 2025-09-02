namespace EventHive.Api.Dtos
{
    public record BookingRequest(int EventId, int Quantity);
    public record PaymentSimulateRequest(int BookingId, decimal Amount, string SimulateStatus); // "success" | "fail"
}