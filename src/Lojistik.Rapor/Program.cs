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

Console.WriteLine("--- 1) Teslim edilen toplam ağırlık ---");
var deliveredTotal = shipments
    .Where(s => s.Status == ShipmentStatus.Delivered)
    .Sum(s => s.WeightKg);
Console.WriteLine($"{deliveredTotal} kg");


Console.WriteLine("--- 2) Durumlara Göre Sevkiyat Sayısı ---");
var groups = shipments.GroupBy(s => s.Status);
    foreach (var group in groups){
        Console.WriteLine($"{group.Key}: {group.Count()}");
    };

Console.WriteLine("--- 3) En ağır 3 sevkiyat ---");
var heaviest = shipments
    .OrderByDescending(s => s.WeightKg)
    .Take(3);
    foreach (var s in heaviest){
        Console.WriteLine($"{s.Id} | {s.Customer} | {s.WeightKg} kg");
    };

Console.WriteLine("--- 4) Muenchen'e giden var mı? ---");
var hasMuenchen = shipments.Any(s => s.Destination == "Muenchen");
Console.WriteLine(hasMuenchen);

Console.WriteLine("--- 5) with ile kopya ---");
var original = shipments[1];                                        // 2 numaralı sevkiyat
var updated  = original with { Status = ShipmentStatus.Delivered }; // durumu değişmiş kopya

Console.WriteLine(original);
Console.WriteLine(updated);
Console.WriteLine($"original == updated : {original == updated}");
Console.WriteLine($"original == shipments[1] : {original == shipments[1]}");