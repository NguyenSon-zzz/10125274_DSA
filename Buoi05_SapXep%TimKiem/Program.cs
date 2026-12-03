using System;

namespace Chuong7;

struct SV
{
  public string ma;
  public string hoten;
  public double d1;
  public double d2;
  public double d3;
  public double tb;
}

struct SinhVien
{
  public string MaSV;
  public string Ten;
  public string NgaySinh;
  public string QueQuan;
  public string Lop;
  public double DiemTB;
}

class Node
{
  public SinhVien sv;
  public Node left;
  public Node right;
}

struct NguoiDung
{
  public string Ten;
  public string SDT;
}

struct SVCay
{
  public string MaSV;
  public string Ten;
  public double DiemTB;
}

class NodeSV
{
  public SVCay sv;
  public NodeSV left;
  public NodeSV right;
}

class Program
{
  static void Main(string[] args)
  {
    string tenchuongtrinh;
    if (args.Length>0)
      tenchuongtrinh = args[0];
    else
      tenchuongtrinh = Console.ReadLine();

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
      case "th3":
      case "baith3":
        BaiTH3();
        break;
      case "th4":
      case "baith4":
        BaiTH4();
        break;
      case "th5":
      case "baith5":
        BaiTH5();
        break;
      case "th6":
      case "baith6":
        BaiTH6();
        break;
      case "tk1":
      case "baitk1":
        Baitk1();
        break;
      case "tk2":
      case "baitk2":
        Baitk2();
        break;
      default:
        Console.WriteLine("Không có bài này");
        break;
    }
  }

  static SV[] NhapSV()
  {
    Console.Write("Nhap so sinh vien: ");
    int n = int.Parse(Console.ReadLine());
    SV[] ds = new SV[n];
    for (int i=0; i<n; i++)
    {
      Console.WriteLine("Sinh vien thu " + (i+1) + ":");
      Console.Write("Ma sinh vien: ");
      ds[i].ma = Console.ReadLine();
      Console.Write("Ho ten: ");
      ds[i].hoten = Console.ReadLine();
      Console.Write("Diem mon 1: ");
      ds[i].d1 = double.Parse(Console.ReadLine());
      Console.Write("Diem mon 2: ");
      ds[i].d2 = double.Parse(Console.ReadLine());
      Console.Write("Diem mon 3: ");
      ds[i].d3 = double.Parse(Console.ReadLine());
      ds[i].tb = (ds[i].d1+ds[i].d2+ds[i].d3)/3;
    }
    return ds;
  }

  static void InSV(SV[] ds)
  {
    Console.WriteLine($"{"Ma",-10}{"Ho ten",-25}{"Mon 1",-8}{"Mon 2",-8}{"Mon 3",-8}{"TB",-8}");
    for (int i=0; i<ds.Length; i++)
      Console.WriteLine($"{ds[i].ma,-10}{ds[i].hoten,-25}{ds[i].d1,-8}{ds[i].d2,-8}{ds[i].d3,-8}{ds[i].tb,-8:F2}");
  }

  static void SapXepTB(SV[] ds)
  {
    int n = ds.Length;
    for (int i=0; i<n-1; i++)
    {
      int max = i;
      for (int j=i+1; j<n; j++)
      {
        if (ds[j].tb>ds[max].tb)
          max = j;
      }
      SV tmp = ds[i];
      ds[i] = ds[max];
      ds[max] = tmp;
    }
  }

  static void Bai1()
  {
    SV[] ds = NhapSV();
    Console.WriteLine("Danh sach ban dau:");
    InSV(ds);
    SapXepTB(ds);
    Console.WriteLine("Danh sach theo diem trung binh tu cao xuong thap:");
    InSV(ds);
  }

  static void SapXepHoTen(SV[] ds)
  {
    int n = ds.Length;
    for (int i=0; i<n-1; i++)
    {
      int min = i;
      for (int j=i+1; j<n; j++)
      {
        if (ds[j].hoten.CompareTo(ds[min].hoten)<0)
          min = j;
      }
      SV tmp = ds[i];
      ds[i] = ds[min];
      ds[min] = tmp;
    }
  }

  static void Bai2()
  {
    SV[] ds = NhapSV();
    Console.WriteLine("Danh sach ban dau:");
    InSV(ds);
    SapXepHoTen(ds);
    Console.WriteLine("Danh sach theo ho ten:");
    InSV(ds);
  }

  static int[] NhapMang()
  {
    Console.Write("Nhap so phan tu: ");
    int n = int.Parse(Console.ReadLine());
    int[] arr = new int[n];
    for (int i=0; i<n; i++)
    {
      Console.Write("arr[" + i + "] = ");
      arr[i] = int.Parse(Console.ReadLine());
    }
    return arr;
  }

  static void InMang(int[] arr)
  {
    for (int i=0; i<arr.Length; i++)
      Console.Write(arr[i] + " ");
    Console.WriteLine();
  }

  static void BubbleSort(int[] a)
  {
    int n = a.Length;
    for (int i=0; i<n-1; i++)
    {
      for (int j=0; j<n-1-i; j++)
      {
        if (a[j]>a[j+1])
        {
          int tmp = a[j];
          a[j] = a[j+1];
          a[j+1] = tmp;
        }
      }
    }
  }

  static void InsertionSort(int[] a)
  {
    for (int i=1; i<a.Length; i++)
    {
      int key = a[i];
      int j = i-1;
      while (j>=0 && a[j]>key)
      {
        a[j+1] = a[j];
        j--;
      }
      a[j+1] = key;
    }
  }

  static void SelectionSort(int[] a)
  {
    int n = a.Length;
    for (int i=0; i<n-1; i++)
    {
      int min = i;
      for (int j=i+1; j<n; j++)
      {
        if (a[j]<a[min])
          min = j;
      }
      int tmp = a[i];
      a[i] = a[min];
      a[min] = tmp;
    }
  }

  static void BaiTH3()
  {
    int[] arr = NhapMang();
    Console.Write("Mang ban dau: ");
    InMang(arr);
    Console.WriteLine("1. Bubble Sort");
    Console.WriteLine("2. Insertion Sort");
    Console.WriteLine("3. Selection Sort");
    Console.Write("Chon giai thuat: ");
    int chon = int.Parse(Console.ReadLine());
    if (chon==1)
      BubbleSort(arr);
    else if (chon==2)
      InsertionSort(arr);
    else if (chon==3)
      SelectionSort(arr);
    else
    {
      Console.WriteLine("Lua chon khong hop le");
      return;
    }
    Console.Write("Mang sau khi sap xep: ");
    InMang(arr);
  }

  static SinhVien[] NhapDS()
  {
    Console.Write("Nhap so sinh vien: ");
    int n = int.Parse(Console.ReadLine());
    SinhVien[] ds = new SinhVien[n];
    for (int i=0; i<n; i++)
    {
      Console.WriteLine("Sinh vien thu " + (i+1) + ":");
      Console.Write("Ma sinh vien: ");
      ds[i].MaSV = Console.ReadLine();
      Console.Write("Ten: ");
      ds[i].Ten = Console.ReadLine();
      Console.Write("Ngay sinh: ");
      ds[i].NgaySinh = Console.ReadLine();
      Console.Write("Que quan: ");
      ds[i].QueQuan = Console.ReadLine();
      Console.Write("Lop: ");
      ds[i].Lop = Console.ReadLine();
      Console.Write("DiemTB: ");
      ds[i].DiemTB = double.Parse(Console.ReadLine());
    }
    return ds;
  }

  static void InSinhVien(SinhVien s)
  {
    Console.WriteLine($"{s.MaSV,-10}{s.Ten,-20}{s.NgaySinh,-12}{s.QueQuan,-15}{s.Lop,-10}{s.DiemTB,-8:F2}");
  }

  static void InDS(SinhVien[] ds)
  {
    if (ds.Length==0)
    {
      Console.WriteLine("Danh sach rong");
      return;
    }

    Console.WriteLine($"{"MaSV",-10}{"Ten",-20}{"Ngay sinh",-12}{"Que quan",-15}{"Lop",-10}{"DiemTB",-8}");
    for (int i=0; i<ds.Length; i++)
      InSinhVien(ds[i]);
  }

  static void HoanDoi(ref SinhVien a, ref SinhVien b)
  {
    SinhVien tmp = a;
    a = b;
    b = tmp;
  }

  static void SapXepTen(SinhVien[] ds)
  {
    int n = ds.Length;
    for (int i=0; i<n-1; i++)
    {
      for (int j=0; j<n-1-i; j++)
      {
        if (ds[j].Ten.CompareTo(ds[j+1].Ten)>0)
          HoanDoi(ref ds[j], ref ds[j+1]);
      }
    }
  }

  static void SapXepMaSV(SinhVien[] ds)
  {
    int n = ds.Length;
    for (int i=0; i<n-1; i++)
    {
      for (int j=0; j<n-1-i; j++)
      {
        if (ds[j].MaSV.CompareTo(ds[j+1].MaSV)>0)
          HoanDoi(ref ds[j], ref ds[j+1]);
      }
    }
  }

  static void SapXepDiemTB(SinhVien[] ds)
  {
    int n = ds.Length;
    for (int i=0; i<n-1; i++)
    {
      for (int j=0; j<n-1-i; j++)
      {
        if (ds[j].DiemTB<ds[j+1].DiemTB)
          HoanDoi(ref ds[j], ref ds[j+1]);
      }
    }
  }

  static void BaiTH4()
  {
    SinhVien[] ds = new SinhVien[0];
    bool chay = true;
    while (chay)
    {
      Console.WriteLine("1. Nhap danh sach sinh vien");
      Console.WriteLine("2. Hien thi danh sach");
      Console.WriteLine("3. Sap xep theo Ten (alphabet)");
      Console.WriteLine("4. Sap xep theo MaSV (tang dan)");
      Console.WriteLine("5. Sap xep theo DiemTB (giam dan)");
      Console.WriteLine("0. Thoat");
      Console.Write("Chon: ");
      int chon = int.Parse(Console.ReadLine());
      switch (chon)
      {
        case 1:
          ds = NhapDS();
          break;
        case 2:
          InDS(ds);
          break;
        case 3:
          SapXepTen(ds);
          InDS(ds);
          break;
        case 4:
          SapXepMaSV(ds);
          InDS(ds);
          break;
        case 5:
          SapXepDiemTB(ds);
          InDS(ds);
          break;
        case 0:
          chay = false;
          break;
        default:
          Console.WriteLine("Lua chon khong hop le");
          break;
      }
    }
  }

  static int TimTuyenTinh(int[] a, int x)
  {
    for (int i=0; i<a.Length; i++)
    {
      if (a[i]==x)
        return i;
    }
    return -1;
  }

  static int TimNhiPhan(int[] a, int x)
  {
    int l = 0;
    int r = a.Length-1;
    while (l<=r)
    {
      int m = (l+r)/2;
      if (a[m]==x)
        return m;
      if (a[m]<x)
        l = m+1;
      else
        r = m-1;
    }
    return -1;
  }

  static void BaiTH5()
  {
    int[] a = NhapMang();
    Console.Write("Nhap gia tri X can tim: ");
    int x = int.Parse(Console.ReadLine());

    int vt = TimTuyenTinh(a, x);
    if (vt==-1)
      Console.WriteLine("Linear Search: khong ton tai");
    else
      Console.WriteLine("Linear Search: tim thay o vi tri " + vt + " (tinh tu 0)");

    vt = TimNhiPhan(a, x);
    if (vt==-1)
      Console.WriteLine("Binary Search: khong ton tai");
    else
      Console.WriteLine("Binary Search: tim thay o vi tri " + vt + " (tinh tu 0)");
  }

  static void Chen(ref Node T, SinhVien sv)
  {
    if (T==null)
    {
      T = new Node();
      T.sv = sv;
      T.left = null;
      T.right = null;
    }
    else if (sv.MaSV.CompareTo(T.sv.MaSV)<0)
      Chen(ref T.left, sv);
    else if (sv.MaSV.CompareTo(T.sv.MaSV)>0)
      Chen(ref T.right, sv);
  }

  static Node TimSV(Node T, string ma)
  {
    Node p = T;
    while (p!=null && p.sv.MaSV!=ma)
    {
      if (ma.CompareTo(p.sv.MaSV)<0)
        p = p.left;
      else
        p = p.right;
    }
    return p;
  }

  static void DuyetLNR(Node T)
  {
    if (T!=null)
    {
      DuyetLNR(T.left);
      InSinhVien(T.sv);
      DuyetLNR(T.right);
    }
  }

  static void BaiTH6()
  {
    SinhVien[] ds = new SinhVien[0];
    Node T = null;
    bool chay = true;
    while (chay)
    {
      Console.WriteLine("1. Nhap danh sach sinh vien");
      Console.WriteLine("2. Hien thi danh sach");
      Console.WriteLine("3. In sinh vien co DiemTB > 7");
      Console.WriteLine("4. Xay dung cay BST theo MaSV");
      Console.WriteLine("5. Tim sinh vien theo MaSV trong cay");
      Console.WriteLine("6. Duyet cay (LNR)");
      Console.WriteLine("0. Thoat");
      Console.Write("Chon: ");
      int chon = int.Parse(Console.ReadLine());
      switch (chon)
      {
        case 1:
          ds = NhapDS();
          break;
        case 2:
          InDS(ds);
          break;
        case 3:
          int dem = 0;
          for (int i=0; i<ds.Length; i++)
          {
            if (ds[i].DiemTB>7)
            {
              if (dem==0)
                Console.WriteLine($"{"MaSV",-10}{"Ten",-20}{"Ngay sinh",-12}{"Que quan",-15}{"Lop",-10}{"DiemTB",-8}");
              InSinhVien(ds[i]);
              dem++;
            }
          }
          if (dem==0)
            Console.WriteLine("Khong co sinh vien nao co DiemTB > 7");
          break;
        case 4:
          T = null;
          for (int i=0; i<ds.Length; i++)
            Chen(ref T, ds[i]);
          Console.WriteLine("Da xay dung cay BST");
          break;
        case 5:
          if (T==null)
          {
            Console.WriteLine("Cay rong, hay xay dung cay truoc");
            break;
          }
          Console.Write("Nhap MaSV can tim: ");
          string ma = Console.ReadLine();
          Node p = TimSV(T, ma);
          if (p==null)
            Console.WriteLine("Khong tim thay sinh vien " + ma);
          else
          {
            Console.WriteLine($"{"MaSV",-10}{"Ten",-20}{"Ngay sinh",-12}{"Que quan",-15}{"Lop",-10}{"DiemTB",-8}");
            InSinhVien(p.sv);
          }
          break;
        case 6:
          if (T==null)
            Console.WriteLine("Cay rong");
          else
            DuyetLNR(T);
          break;
        case 0:
          chay = false;
          break;
        default:
          Console.WriteLine("Lua chon khong hop le");
          break;
      }
    }
  }

  static NguoiDung[] NhapDanhBa()
  {
    Console.Write("Nhap so nguoi dung: ");
    int n = int.Parse(Console.ReadLine());
    NguoiDung[] ds = new NguoiDung[n];
    for (int i=0; i<n; i++)
    {
      Console.WriteLine("Nguoi dung thu " + (i+1) + ":");
      Console.Write("Ten: ");
      ds[i].Ten = Console.ReadLine();
      Console.Write("So dien thoai: ");
      ds[i].SDT = Console.ReadLine();
    }
    return ds;
  }

  static void InNguoiDung(NguoiDung u)
  {
    Console.WriteLine($"{u.Ten,-25}{u.SDT,-15}");
  }

  static void InDanhBa(NguoiDung[] ds)
  {
    if (ds.Length==0)
    {
      Console.WriteLine("Danh ba rong");
      return;
    }

    Console.WriteLine($"{"Ten",-25}{"So dien thoai",-15}");
    for (int i=0; i<ds.Length; i++)
      InNguoiDung(ds[i]);
  }

  static int TimTuanTuSDT(NguoiDung[] ds, string sdt)
  {
    for (int i=0; i<ds.Length; i++)
    {
      if (ds[i].SDT==sdt)
        return i;
    }
    return -1;
  }

  static int TimTuanTuTen(NguoiDung[] ds, string ten)
  {
    for (int i=0; i<ds.Length; i++)
    {
      if (ds[i].Ten==ten)
        return i;
    }
    return -1;
  }

  static void SapXepTenDB(NguoiDung[] ds)
  {
    int n = ds.Length;
    for (int i=0; i<n-1; i++)
    {
      int min = i;
      for (int j=i+1; j<n; j++)
      {
        if (ds[j].Ten.CompareTo(ds[min].Ten)<0)
          min = j;
      }
      NguoiDung tmp = ds[i];
      ds[i] = ds[min];
      ds[min] = tmp;
    }
  }

  static int TimNhiPhanTen(NguoiDung[] ds, string ten)
  {
    int l = 0;
    int r = ds.Length-1;
    while (l<=r)
    {
      int m = (l+r)/2;
      int c = ten.CompareTo(ds[m].Ten);
      if (c==0)
        return m;
      if (c>0)
        l = m+1;
      else
        r = m-1;
    }
    return -1;
  }

  static void ChenNguoiDung(ref NguoiDung[] ds, NguoiDung u, int vt)
  {
    NguoiDung[] moi = new NguoiDung[ds.Length+1];
    for (int i=0; i<vt; i++)
      moi[i] = ds[i];
    moi[vt] = u;
    for (int i=vt; i<ds.Length; i++)
      moi[i+1] = ds[i];
    ds = moi;
  }

  static void XoaNguoiDung(ref NguoiDung[] ds, int vt)
  {
    NguoiDung[] moi = new NguoiDung[ds.Length-1];
    for (int i=0; i<vt; i++)
      moi[i] = ds[i];
    for (int i=vt+1; i<ds.Length; i++)
      moi[i-1] = ds[i];
    ds = moi;
  }

  static void Baitk1()
  {
    NguoiDung[] ds = new NguoiDung[0];
    bool chay = true;
    while (chay)
    {
      Console.WriteLine("1. Nhap danh sach nguoi dung");
      Console.WriteLine("2. Hien thi danh sach");
      Console.WriteLine("3. Tim tuan tu theo so dien thoai");
      Console.WriteLine("4. Tim tuan tu theo ten");
      Console.WriteLine("5. Sap xep theo ten");
      Console.WriteLine("6. Tim nhi phan theo ten");
      Console.WriteLine("7. Them nguoi dung");
      Console.WriteLine("8. Xoa nguoi dung (theo so dien thoai)");
      Console.WriteLine("0. Thoat");
      Console.Write("Chon: ");
      int chon = int.Parse(Console.ReadLine());
      switch (chon)
      {
        case 1:
          ds = NhapDanhBa();
          break;
        case 2:
          InDanhBa(ds);
          break;
        case 3:
          Console.Write("Nhap so dien thoai can tim: ");
          string sdtTim = Console.ReadLine();
          int vtSdt = TimTuanTuSDT(ds, sdtTim);
          if (vtSdt==-1)
            Console.WriteLine("Khong tim thay so " + sdtTim);
          else
          {
            Console.WriteLine("Tim thay o vi tri " + vtSdt + " (tinh tu 0)");
            InNguoiDung(ds[vtSdt]);
          }
          break;
        case 4:
          Console.Write("Nhap ten can tim: ");
          string tenTim = Console.ReadLine();
          int vtTen = TimTuanTuTen(ds, tenTim);
          if (vtTen==-1)
            Console.WriteLine("Khong tim thay " + tenTim);
          else
          {
            Console.WriteLine("Tim thay o vi tri " + vtTen + " (tinh tu 0)");
            InNguoiDung(ds[vtTen]);
          }
          break;
        case 5:
          SapXepTenDB(ds);
          InDanhBa(ds);
          break;
        case 6:
          Console.Write("Nhap ten can tim: ");
          string tenNP = Console.ReadLine();
          int vtNP = TimNhiPhanTen(ds, tenNP);
          if (vtNP==-1)
            Console.WriteLine("Khong tim thay " + tenNP);
          else
          {
            Console.WriteLine("Tim thay o vi tri " + vtNP + " (tinh tu 0)");
            InNguoiDung(ds[vtNP]);
          }
          break;
        case 7:
          NguoiDung nd = new NguoiDung();
          Console.Write("Ten: ");
          nd.Ten = Console.ReadLine();
          Console.Write("So dien thoai: ");
          nd.SDT = Console.ReadLine();
          Console.Write("Vi tri chen (0.." + ds.Length + "): ");
          int vtChen = int.Parse(Console.ReadLine());
          if (vtChen<0 || vtChen>ds.Length)
            Console.WriteLine("Vi tri khong hop le");
          else
          {
            ChenNguoiDung(ref ds, nd, vtChen);
            Console.WriteLine("Da them nguoi dung");
          }
          break;
        case 8:
          Console.Write("Nhap so dien thoai can xoa: ");
          string sdtXoa = Console.ReadLine();
          int vtXoa = TimTuanTuSDT(ds, sdtXoa);
          if (vtXoa==-1)
            Console.WriteLine("Khong tim thay so " + sdtXoa);
          else
          {
            XoaNguoiDung(ref ds, vtXoa);
            Console.WriteLine("Da xoa nguoi dung");
          }
          break;
        case 0:
          chay = false;
          break;
        default:
          Console.WriteLine("Lua chon khong hop le");
          break;
      }
    }
  }

  static void InSVCay(SVCay s)
  {
    Console.WriteLine($"{s.MaSV,-10}{s.Ten,-25}{s.DiemTB,-8:F2}");
  }

  static bool ChenSV(ref NodeSV T, SVCay sv)
  {
    if (T==null)
    {
      T = new NodeSV();
      T.sv = sv;
      T.left = null;
      T.right = null;
      return true;
    }
    if (sv.MaSV.CompareTo(T.sv.MaSV)<0)
      return ChenSV(ref T.left, sv);
    if (sv.MaSV.CompareTo(T.sv.MaSV)>0)
      return ChenSV(ref T.right, sv);
    return false;
  }

  static NodeSV TimSVCay(NodeSV T, string ma)
  {
    NodeSV p = T;
    while (p!=null && p.sv.MaSV!=ma)
    {
      if (ma.CompareTo(p.sv.MaSV)<0)
        p = p.left;
      else
        p = p.right;
    }
    return p;
  }

  static bool XoaSV(ref NodeSV T, string ma)
  {
    if (T==null)
      return false;
    int c = ma.CompareTo(T.sv.MaSV);
    if (c<0)
      return XoaSV(ref T.left, ma);
    if (c>0)
      return XoaSV(ref T.right, ma);

    if (T.left==null)
      T = T.right;
    else if (T.right==null)
      T = T.left;
    else
    {
      NodeSV p = T.right;
      while (p.left!=null)
        p = p.left;
      T.sv = p.sv;
      XoaSV(ref T.right, p.sv.MaSV);
    }
    return true;
  }

  static void DuyetLNRSV(NodeSV T)
  {
    if (T!=null)
    {
      DuyetLNRSV(T.left);
      InSVCay(T.sv);
      DuyetLNRSV(T.right);
    }
  }

  static bool LaBST(NodeSV T)
  {
    if (T==null)
      return true;
    if (T.left!=null && T.left.sv.MaSV.CompareTo(T.sv.MaSV)>=0)
      return false;
    if (T.right!=null && T.right.sv.MaSV.CompareTo(T.sv.MaSV)<=0)
      return false;
    return LaBST(T.left) && LaBST(T.right);
  }

  static void Baitk2()
  {
    NodeSV T = null;
    bool chay = true;
    while (chay)
    {
      Console.WriteLine("1. Them sinh vien");
      Console.WriteLine("2. Tim sinh vien theo MaSV");
      Console.WriteLine("3. Xoa sinh vien theo MaSV");
      Console.WriteLine("4. Hien thi danh sach (MaSV tang dan)");
      Console.WriteLine("5. Kiem tra tinh chat cay BST");
      Console.WriteLine("0. Thoat");
      Console.Write("Chon: ");
      int chon = int.Parse(Console.ReadLine());
      switch (chon)
      {
        case 1:
          SVCay s = new SVCay();
          Console.Write("Ma sinh vien: ");
          s.MaSV = Console.ReadLine();
          Console.Write("Ten sinh vien: ");
          s.Ten = Console.ReadLine();
          Console.Write("Diem trung binh: ");
          s.DiemTB = double.Parse(Console.ReadLine());
          if (ChenSV(ref T, s))
            Console.WriteLine("Da them sinh vien");
          else
            Console.WriteLine("Ma sinh vien " + s.MaSV + " da ton tai");
          break;
        case 2:
          if (T==null)
          {
            Console.WriteLine("Cay rong");
            break;
          }
          Console.Write("Nhap MaSV can tim: ");
          string maTim = Console.ReadLine();
          NodeSV pTim = TimSVCay(T, maTim);
          if (pTim==null)
            Console.WriteLine("Khong tim thay sinh vien " + maTim);
          else
          {
            Console.WriteLine($"{"MaSV",-10}{"Ten",-25}{"DiemTB",-8}");
            InSVCay(pTim.sv);
          }
          break;
        case 3:
          if (T==null)
          {
            Console.WriteLine("Cay rong");
            break;
          }
          Console.Write("Nhap MaSV can xoa: ");
          string maXoa = Console.ReadLine();
          if (XoaSV(ref T, maXoa))
            Console.WriteLine("Da xoa sinh vien " + maXoa);
          else
            Console.WriteLine("Khong tim thay sinh vien " + maXoa);
          break;
        case 4:
          if (T==null)
            Console.WriteLine("Cay rong");
          else
          {
            Console.WriteLine($"{"MaSV",-10}{"Ten",-25}{"DiemTB",-8}");
            DuyetLNRSV(T);
          }
          break;
        case 5:
          if (LaBST(T))
            Console.WriteLine("Cay thoa tinh chat BST");
          else
            Console.WriteLine("Cay KHONG con la BST");
          break;
        case 0:
          chay = false;
          break;
        default:
          Console.WriteLine("Lua chon khong hop le");
          break;
      }
    }
  }
}