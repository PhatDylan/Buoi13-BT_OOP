using System.Text.Json;
using Newtonsoft.Json;

class QuanLySanPham
{
    public List<SanPham>? list { get; set; } = new List<SanPham>();

    public QuanLySanPham()
    {
        DocJson();
    }


    public void ThemSanPham()
    {
        Console.WriteLine("Chon loai san pham: ");
        Console.WriteLine("1. Dien tu");
        Console.WriteLine("2. Thoi trang");
        Console.WriteLine("3. Thuc pham");

        string choice = "";
        SanPham spNew;


        while (true)
        {
            Console.Write("Lua chon: ");
            choice = Console.ReadLine();

            while (string.IsNullOrEmpty(choice) || choice != "1" && choice != "2" && choice != "3")
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Chi chon 1 -> 3, vui long nhap lai!");
                Console.ResetColor();
                choice = Console.ReadLine();
            }

            Console.Write("Nhap ma san pham: ");
            string maSP = Console.ReadLine();
            while (string.IsNullOrEmpty(maSP))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ma san pham khong duoc de trong, vui long nhap lai!");
                Console.ResetColor();
                maSP = Console.ReadLine();
            }

            Console.Write("Nhap ten san pham: ");
            string tenSP = Console.ReadLine();
            while (string.IsNullOrEmpty(tenSP))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ten san pham khong duoc de trong, vui long nhap lai!");
                Console.ResetColor();
                tenSP = Console.ReadLine();
            }

            Console.Write("Nhap gia goc: ");
            double giaSP;
            while (!double.TryParse(Console.ReadLine(), out giaSP) || giaSP <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Gia goc phai la so va lon hon 0, vui long nhap lai!");
                Console.ResetColor();

            }

            switch (choice)
            {
                case "1":
                    {
                        Console.Write("Nhap thue bao hanh: ");
                        double thueBaoHanh;
                        while (!double.TryParse(Console.ReadLine(), out thueBaoHanh) || thueBaoHanh < 0)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Thue bao hanh phai la so va lon hon hoac bang 0, vui long nhap lai!");
                            Console.ResetColor();

                        }
                        spNew = new DienTu(maSP, tenSP, giaSP, thueBaoHanh);
                        list.Add(spNew);
                        ThaoTacThanhCong("Them");
                        return;
                    }
                case "2":
                    {
                        Console.Write("Nhap giam gia (%): ");
                        double giamGia;
                        while (!double.TryParse(Console.ReadLine(), out giamGia) || giamGia < 0)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Giam gia phai la so va lon hon hoac bang 0, vui long nhap lai!");
                            Console.ResetColor();

                        }
                        spNew = new ThoiTrang(maSP, tenSP, giaSP, giamGia);
                        list.Add(spNew);
                        ThaoTacThanhCong("Them");
                        return;
                    }
                case "3":
                    {
                        Console.Write("Nhap phi van chuyen: ");
                        double phiVanChuyen;
                        while (!double.TryParse(Console.ReadLine(), out phiVanChuyen) || phiVanChuyen < 0)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Phi van chuyen phai la so va lon hon hoac bang 0, vui long nhap lai!");
                            Console.ResetColor();

                        }
                        spNew = new ThucPham(maSP, tenSP, giaSP, phiVanChuyen);
                        list.Add(spNew);
                        ThaoTacThanhCong("Them");
                        return;
                    }
                default:
                    {
                        Console.WriteLine("Chi chon 1 -> 3, vui long nhap lai!");
                        break;
                    }

            }
        }

    }

    public void HienThiDanhSach()
    {
        Console.WriteLine("=====DANH SACH SAN PHAM=====");

        if (list == null || list.Count == 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Khong co san pham nao trong danh sach");
            Console.ResetColor();
            return;

        }

        foreach (var sp in list)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            sp.HienThiThongTin();
            Console.ResetColor();
        }
    }

    public double TongDoanhThuDuKien()
    {
        double sum = 0;
        foreach (var sp in list)
        {
            sum += sp.TinhGiaBan();
        }
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine($"Tong doanh thu du kien: {sum} VND");
        Console.ResetColor();
        return sum;

    }

    public void XoaSanPham()
    {
        HienThiDanhSach();
        Console.Write("Nhap ma san pham can xoa: ");
        string maSP = Console.ReadLine();

        var spXoa = list.Find(sp => sp.MaSanPham == maSP);
        if (spXoa != null)
        {
            list.Remove(spXoa);
            ThaoTacThanhCong("Xoa");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Khong tim thay san pham co ma tuong ung");
            Console.ResetColor();

        }
    }

    public void ThaoTacThanhCong(string ten)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"{ten} thanh cong");
        Console.ResetColor();
        LuuJson();
    }

    public void DisplayHeThongSP()
    {
        Console.WriteLine("=====HE THONG QUAN LY BAN HANG=====");
        Console.WriteLine("1. Them san pham");
        Console.WriteLine("2. Hien thi danh sach san pham");
        Console.WriteLine("3. Tinh tong doanh thu");
        Console.WriteLine("4. Xoa san pham");
        Console.WriteLine("5. Thoat");
    }

    public void LuuJson()
    {
        var json = JsonConvert.SerializeObject(list, Formatting.Indented, new JsonSerializerSettings
        {
            TypeNameHandling = TypeNameHandling.All
        });
        File.WriteAllText("sanpham.json", json);
    }

    public void DocJson()
    {
        string json = File.ReadAllText("sanpham.json");
        list = JsonConvert.DeserializeObject<List<SanPham>>(json, new JsonSerializerSettings
        {
            TypeNameHandling = TypeNameHandling.All
        });
    }


}