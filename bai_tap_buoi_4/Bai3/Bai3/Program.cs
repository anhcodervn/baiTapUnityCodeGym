// See https://aka.ms/new-console-template for more information



Console.WriteLine("Hình chữ nhật 1:");
Console.Write("Chiều dài: ");
double dai1 = double.Parse(Console.ReadLine());
Console.Write("Chiều rộng: ");
double rong1 = double.Parse(Console.ReadLine());

Console.WriteLine("\nHình chữ nhật 2:");
Console.Write("Chiều dài: ");
double dai2 = double.Parse(Console.ReadLine());
Console.Write("Chiều rộng: ");
double rong2 = double.Parse(Console.ReadLine());

double dienTich1 = dai1 * rong1;
double chuVi1 = 2 * (dai1 + rong1);

double dienTich2 = dai2 * rong2;
double chuVi2 = 2 * (dai2 + rong2);

Console.WriteLine("\n--- Kết quả ---");

Console.WriteLine("Hình chữ nhật 1:");
Console.WriteLine($"Diện tích: {dienTich1} m²");
Console.WriteLine($"Chu vi: {chuVi1} m");

Console.WriteLine("\nHình chữ nhật 2:");
Console.WriteLine($"Diện tích: {dienTich2} m²");
Console.WriteLine($"Chu vi: {chuVi2} m");

Console.WriteLine("\n--- So sánh ---");
if (dienTich1 > dienTich2)
{
    Console.WriteLine("Hình chữ nhật 1 có diện tích lớn hơn.");
}
else if (dienTich1 < dienTich2)
{
    Console.WriteLine("Hình chữ nhật 2 có diện tích lớn hơn.");
}
else
{
    Console.WriteLine("Hai hình có diện tích bằng nhau.");
}
    