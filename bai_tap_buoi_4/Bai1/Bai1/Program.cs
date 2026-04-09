// See https://aka.ms/new-console-template for more information

Console.Write("Nhập điểm Toán: ");
double toan = double.Parse(Console.ReadLine());

Console.Write("Nhập điểm Lý: ");
double ly = double.Parse(Console.ReadLine());

Console.Write("Nhập điểm Hóa: ");
double hoa = double.Parse(Console.ReadLine());

double diemTrungBinh = (toan + ly + hoa) / 3;
diemTrungBinh = Math.Round(diemTrungBinh, 2);

string xepLoai;

if (diemTrungBinh >= 8.0)
{
    xepLoai = "Giỏi";
}
else if (diemTrungBinh >= 6.5)
{
    xepLoai = "Khá";
} else if (diemTrungBinh >= 5.0)
{
    xepLoai = "Trung bình";
}
else
{
    xepLoai = "Yếu";
}
    

Console.WriteLine("\n--- Kết quả ---");
Console.WriteLine($"Điểm Toán: {toan}");
Console.WriteLine($"Điểm Lý: {ly}");
Console.WriteLine($"Điểm Hóa: {hoa}");
Console.WriteLine($"Điểm trung bình: {diemTrungBinh:F2}");
Console.WriteLine($"Xếp loại: {xepLoai}");