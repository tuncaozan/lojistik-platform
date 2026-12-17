using Lojistik.Rapor.Models;

List<Shipment> shipments =
[
    new(1, "Frankenlog GmbH", "Nuernberg", "Muenchen", 1200m, ShipmentStatus.InTransit, new DateTime(2026, 12, 1)),
    new(2, "Alpha Parts AG",  "Nuernberg", "Berlin",    850m, ShipmentStatus.Preparing, new DateTime(2026, 12, 3)),
    new(3, "Frankenlog GmbH", "Fuerth",    "Hamburg",  3400m, ShipmentStatus.Delivered, new DateTime(2026, 11, 20)),
    new(4, "Mainline KG",     "Erlangen",  "Muenchen",  640m, ShipmentStatus.InTransit, new DateTime(2026, 12, 5)),
    new(5, "Alpha Parts AG",  "Nuernberg", "Stuttgart",2100m, ShipmentStatus.Delivered, new DateTime(2026, 11, 28)),
    new(6, "Mainline KG",     "Nuernberg", "Koeln",     300m, ShipmentStatus.Cancelled, new DateTime(2026, 12, 2))
];

var inTransit = shipments
    .Where(s => s.Status == ShipmentStatus.InTransit)
    .OrderBy(s => s.CreatedAt);

Console.WriteLine("--- Yoldaki sevkiyatlar ---");
foreach (var s in inTransit)
{
    Console.WriteLine($"{s.Id} | {s.Customer} | {s.Origin} -> {s.Destination} | {s.WeightKg} kg");
}