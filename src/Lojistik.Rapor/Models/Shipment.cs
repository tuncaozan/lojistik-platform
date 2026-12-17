namespace Lojistik.Rapor.Models;

public enum ShipmentStatus
{
    Preparing,
    InTransit,
    Delivered,
    Cancelled
}

public record Shipment(
    int Id,
    string Customer,
    string Origin,
    string Destination,
    decimal WeightKg,
    ShipmentStatus Status,
    DateTime CreatedAt);