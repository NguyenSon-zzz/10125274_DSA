using System;

namespace Tuan02;

class Program
{
  static void Main(string[] args)
  {
    string tenchuongtrinh;
    if (args.Length > 0)
      tenchuongtrinh = args[0];
    else
      tenchuongtrinh = Console.ReadLine()!;

    switch (tenchuongtrinh.ToLower())
    {
      case "1":
      case "bai1":
        Bai1();
        break;
      case "2":
      case "bai2":
        Bai2();
        break;
      case "3":
      case "bai3":
        Bai3();
        break;
      case "4":
      case "bai4":
        Bai4();
        break;
      case "5":
      case "bai5":
        Bai5();
        break;
      case "6":
      case "bai6":
        Bai6();
        break;
      case "7":
      case "bai7":
        Bai7();
        break;
      case "8":
      case "bai8":
        Bai8();
        break;
      case "9":
      case "bai9":
        Bai9();
        break;
      case "10":
      case "bai10":
        Bai10();
        break;
      case "11":
      case "bai11":
        Bai11();
        break;
      default:
        Console.WriteLine("Không có bài này");
        break;
    }
  }

  static long Tong1(int n) => n == 1 ? 1 : Tong1(n - 1) + n;

  static void Bai1()
  {
    Console.Write("Nhập n: ");
    int n = int.Parse(Console.ReadLine()!);
    Console.WriteLine($"S({n}) = {Tong1(n)}");
  }

  static long Tong2(int n) => n == 1 ? 1 : Tong2(n - 1) + (long)n * n;

  static void Bai2()
  {
    Console.Write("Nhập n: ");
    int n = int.Parse(Console.ReadLine()!);
    Console.WriteLine($"S({n}) = {Tong2(n)}");
  }

  static double Tong3(int n) => n == 1 ? 1 : Tong3(n - 1) + 1.0 / n;

  static void Bai3()
  {
    Console.Write("Nhập n: ");
    int n = int.Parse(Console.ReadLine()!);
    Console.WriteLine($"S({n}) = {Tong3(n):F4}");
  }

  static double LuyThua(double x, int n) => n == 0 ? 1 : LuyThua(x, n - 1) * x;

  static double S(double x, int n) => n < 0 ? 1.0 / LuyThua(x, -n) : LuyThua(x, n);

  static void Bai4()
  {
    Console.Write("Nhập x: ");
    double x = double.Parse(Console.ReadLine()!);
    Console.Write("Nhập n: ");
    int n = int.Parse(Console.ReadLine()!);
    Console.WriteLine($"S({x}, {n}) = {S(x, n)}");
  }

  static int UocLeMax(int n) => n % 2 == 1 ? n : UocLeMax(n / 2);

  static void Bai5()
  {
    Console.Write("Nhập n: ");
    int n = int.Parse(Console.ReadLine()!);
    Console.WriteLine($"Ước lẻ lớn nhất của {n} là {UocLeMax(n)}");
  }

  static int UCLN(int a, int b) => a % b == 0 ? b : UCLN(b, a % b);

  static void Bai6()
  {
    Console.Write("Nhập a: ");
    int a = int.Parse(Console.ReadLine()!);
    Console.Write("Nhập b: ");
    int b = int.Parse(Console.ReadLine()!);
    Console.WriteLine($"UCLN({a}, {b}) = {UCLN(a, b)}");
  }

  static int SoChuSo(int n) => n == 0 ? 0 : SoChuSo(n / 10) + 1;

  static void Bai7()
  {
    Console.Write("Nhập n: ");
    int n = int.Parse(Console.ReadLine()!);
    Console.WriteLine($"Số chữ số của {n} là {SoChuSo(n)}");
  }

  static double Can(int i, int n) => i == n ? Math.Sqrt(n) : Math.Sqrt(i + Can(i + 1, n));

  static void Bai8()
  {
    Console.Write("Nhập n: ");
    int n = int.Parse(Console.ReadLine()!);
    Console.WriteLine($"S({n}) = {Can(1, n):F4}");
  }

  static int soN;
  static int tong;
  static int dem;
  static int[] luu = Array.Empty<int>();

  static void TaoSo(int k)
  {
    if (tong == soN)
    {
      dem++;
      Console.Write(soN + " = ");
      for (int i = 1; i < k - 1; i++)
        Console.Write(luu[i] + " + ");
      Console.WriteLine(luu[k - 1]);
    }
    else
    {
      for (int j = 1; j <= soN; j++)
      {
        if (tong + j <= soN && j >= luu[k - 1])
        {
          luu[k] = j;
          tong += j;
          TaoSo(k + 1);
          tong -= j;
          luu[k] = 0;
        }
      }
    }
  }

  static void Bai9()
  {
    Console.Write("Nhập n: ");
    int n = int.Parse(Console.ReadLine()!);
    soN = n;
    tong = 0;
    dem = 0;
    luu = new int[n + 2];
    TaoSo(1);
    Console.WriteLine($"Có {dem} cách phân tích");
  }

  static int[] a = Array.Empty<int>();
  static int[] mluu = Array.Empty<int>();
  static bool[] kt = Array.Empty<bool>();
  static int m;
  static int min;

  static void TaoNghiem(int k)
  {
    if (tong == m)
    {
      if (min > k - 1 || min == 0)
      {
        min = k - 1;
        for (int i = 1; i < k; i++)
          mluu[i] = luu[i];
      }
    }
    else
    {
      for (int j = 0; j < a.Length; j++)
      {
        if (kt[j] && tong + a[j] <= m)
        {
          luu[k] = a[j];
          tong += a[j];
          kt[j] = false;
          TaoNghiem(k + 1);
          tong -= a[j];
          kt[j] = true;
          luu[k] = 0;
        }
      }
    }
  }

  static void Xuat()
  {
    if (min == 0)
      Console.WriteLine("Không có cách phân tích thỏa mãn yêu cầu bài toán");
    else
    {
      Console.Write($"Cách phân tích ít số hạng nhất: {m} = ");
      for (int i = 1; i < min; i++)
        Console.Write(mluu[i] + " + ");
      Console.WriteLine(mluu[min]);
    }
  }

  static void Bai10()
  {
    Console.Write("Nhập dãy số (cách nhau bởi khoảng trắng): ");
    a = Array.ConvertAll(Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries), int.Parse);
    Console.Write("Nhập m: ");
    m = int.Parse(Console.ReadLine()!);
    kt = new bool[a.Length];
    Array.Fill(kt, true);
    luu = new int[a.Length + 2];
    mluu = new int[a.Length + 2];
    tong = 0;
    min = 0;
    TaoNghiem(1);
    Xuat();
  }

  static long BSCNN(int a, int b) => (long)a / UCLN(a, b) * b;

  static void Bai11()
  {
    Console.Write("Nhập a: ");
    int a = int.Parse(Console.ReadLine()!);
    Console.Write("Nhập b: ");
    int b = int.Parse(Console.ReadLine()!);
    Console.WriteLine($"UCLN({a}, {b}) = {UCLN(a, b)}");
    Console.WriteLine($"BSCNN({a}, {b}) = {BSCNN(a, b)}");
  }
}