class Program
{
    public static void Main(string[] args)
    {
        QuanLySanPham qlsp = new QuanLySanPham();

        while (true)
        {
            qlsp.DisplayHeThongSP();

            Console.Write("Vui long chon chuc nang: ");
            string choice = "";
            choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    {
                        qlsp.ThemSanPham();
                        break;
                    }
                case "2":
                    {
                        qlsp.HienThiDanhSach();
                        break;
                    }
                case "3":
                    {
                        qlsp.TongDoanhThuDuKien();
                        break;
                    }
                case "4":
                    {
                        qlsp.XoaSanPham();
                        break;
                    }
                case "5":
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Thoat chuong trinh thanh cong!");
                        Console.ResetColor();
                        return;
                    }
                default:
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Chi chon 1 -> 5, vui long nhap lai!");
                        Console.ResetColor();
                        break;
                    }
            }

        }
    }
}
