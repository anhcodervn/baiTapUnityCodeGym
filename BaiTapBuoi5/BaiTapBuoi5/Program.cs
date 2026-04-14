// See https://aka.ms/new-console-template for more information

Console.WriteLine("BAI TAP BUOI 5");
Console.WriteLine("Chon so: ");
Console.WriteLine("(1) Kiem tra chan le");
Console.WriteLine("(2) So sanh 2 so");
Console.WriteLine("(3) Kiem tra so duong / am / 0");
Console.WriteLine("(4) Kiem tra tuoi");
Console.WriteLine("(5) Xep loai hoc luc");
Console.WriteLine("(6) Tinh tien dien don gian");
Console.WriteLine("(7) Kiem tra nam nhuan");
Console.WriteLine("(8) Ngay trong tuan");
Console.WriteLine("(9) Menu don gian");
Console.WriteLine("(10) Giai phuong trinh bac 1");
Console.WriteLine("(11) Tinh BMI");

Console.Write("Chon bai tap: ");
int inputAction = int.Parse(Console.ReadLine());

switch (inputAction)
{
    case 1:
        Console.Write("Nhap 1 so nguyen: ");
        int n = int.Parse(Console.ReadLine());
        if (n % 2 == 0)
        {
            Console.WriteLine($"{n} la so chan");
        }
        else
        {
            Console.WriteLine($"{n} la so le");
        }
        break;
    case 2:
        Console.Write("Nhap so nguyen 1: ");
        int n1 = int.Parse(Console.ReadLine());
        Console.Write("Nhap so nguyen 2: ");
        int n2 = int.Parse(Console.ReadLine());
        
        if (n1 > n2)
        {
            Console.WriteLine(n1);
        }
        else
        {
            Console.WriteLine(n2);
        }

        break;

    case 3:
        Console.Write("Nhap so bat ki (so am/ so duong/ 0): ");
        int numberCheck = int.Parse(Console.ReadLine());

        if (numberCheck > 0)
        {
            Console.WriteLine(numberCheck + "la so duong");
        }

        else if(numberCheck < 0)
        {
            Console.WriteLine(numberCheck + "la so am");
        }
        else
        {
            Console.WriteLine(numberCheck + "la so 0");
        }

        break;
    
    case 4:
        Console.Write("Nhap tuoi cua ban: ");
        int tuoi = int.Parse(Console.ReadLine());
        if (tuoi < 18)
        {
            Console.WriteLine("chua du tuoi");    
        }
        else
        {
            Console.WriteLine("da du tuoi");
        }
        break;
    case 5:
        Console.Write("Nhap diem (0-10): ");
        int diem = int.Parse(Console.ReadLine());
        if (diem >= 8)
        {   
            Console.WriteLine("hoc luc gioi");
        }else if (diem >= 6.5)
        {
            Console.WriteLine("hoc luc kha");
        }
        else if (diem >= 5)
        {
            Console.WriteLine("hoc luc trung binh");
        }
        else
        {
            Console.WriteLine("hoc luc yeu");
        }
        break;
    case 6:
        Console.Write("Nhap dien (kWh): ");
        int kWh = int.Parse(Console.ReadLine());
        int giaDien = 2000;

        if (kWh <= 50)
        {
            giaDien = 1500;
        }
        Console.WriteLine("Gia dien: " + giaDien);
        Console.WriteLine("Tong tien dien: "+kWh * giaDien);
        break;
    case 7:
        Console.Write("Nhap nam: ");
        int nam = int.Parse(Console.ReadLine());
        if ((nam % 4 == 0 && nam % 100 != 0) || nam % 400 == 0)
        {
            Console.WriteLine($"nam {nam} la nam nhuan");
        }
        else
        {
            Console.WriteLine($"nam {nam} la nam khong nhuan");
        }
        break;
    case 8:
        Console.Write("Nhap so (1-7): ");
        int ngay =  int.Parse(Console.ReadLine());

        switch (ngay)
        {
            case 1:
                Console.WriteLine("thu 2");
                break;
            case 2:
                Console.WriteLine("thu 3");
                break;
            case 3: 
                Console.WriteLine("thu 4");
                break;
            case 4:
                Console.WriteLine("thu 5");
                break;
            case 5:
                Console.WriteLine("thu 6");
                break;
            case 6:
                Console.WriteLine("thu 7");
                break;
            case 7:
                Console.WriteLine("chu nhat");
                break;
            default:
                Console.WriteLine("so nhap khong hop le");
                break;
        }
        break;
    case 9:
        Console.WriteLine("Vui long chon: ");
        Console.WriteLine("1. xem thong tin: ");
        Console.WriteLine("2. Cai dat: ");
        Console.WriteLine("3. thoat: ");
        Console.Write("Chon so: ");
        int inputSo = int.Parse(Console.ReadLine());
        switch (inputSo)
        {
            case 1:
                Console.WriteLine("da chon xem thong tin");
                break;
            case 2:
                Console.WriteLine("da chon cai dat");
                break;
            case 3:
                Console.WriteLine("da chon thoat");
                break;
            default:
                Console.WriteLine("lua chon khong hop le");
                break;
        }
        break;
    case 10:
        Console.WriteLine("giai phuong trinh ax + b = 0");
        Console.Write("Nhap so a: ");
        int a = int.Parse(Console.ReadLine());
        Console.Write("Nhap so b: ");
        int b = int.Parse(Console.ReadLine());

        if (a == 0)
        {
            if (b == 0)
            {
                Console.WriteLine("Vo so ngiem");
            }
            else
            {
                Console.WriteLine("Vo ngiem");
            }
        }
        else
        {
            Console.WriteLine("Ket qua: x ="+(-b/a));
        }
        break;
    case 11:
        Console.Write("Nhap chieu cao (m): ");
        int chieucao  = int.Parse(Console.ReadLine());
        Console.Write("Nhap can nang (kg): ");
        int canNang = int.Parse(Console.ReadLine());
        int BMI = canNang / (chieucao * chieucao);
        if (BMI < 18.5)
        {
            Console.WriteLine("gay");
        }else if (BMI >= 18.5 && BMI <= 25)
        {
            Console.WriteLine("binh thuong");
        }else if (BMI >= 25 && BMI <= 30)
        {
            Console.WriteLine("thua can");
        }
        else
        {
            Console.WriteLine("beo phi");
        }
        break;
    default:
        Console.WriteLine("Lua chon khong hop le");
        break;
}