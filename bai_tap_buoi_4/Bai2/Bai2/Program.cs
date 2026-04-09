// See https://aka.ms/new-console-template for more information

decimal tyGia = 25300m;

Console.Write("Nhập số tiền USD: ");
decimal usd = decimal.Parse(Console.ReadLine());

decimal vnd = usd * tyGia;
decimal phi = vnd * 0.005m;
decimal tong = vnd + phi;

Console.WriteLine("\n--- Kết quả ---");
Console.WriteLine($"Số tiền USD: {usd}");
Console.WriteLine($"Số tiền VND: {vnd:N0}");
Console.WriteLine($"Phí chuyển khoản: {phi:N0}");
Console.WriteLine($"Tổng tiền phải trả: {tong:N0} VND");