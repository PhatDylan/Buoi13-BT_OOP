abstract class SanPham
{
    public string MaSanPham {get; set;}
    public string TenSanPham {get; set;}
    public double GiaGoc {get; set;}
    public abstract double TinhGiaBan();
    public virtual void HienThiThongTin()
    {
        Console.WriteLine($"Ma: {MaSanPham}, Ten: {TenSanPham}, Gia ban: {TinhGiaBan()}");
    }

    public SanPham()
    {

    }

    public SanPham(string maSanPham, string tenSanPham, double giaGoc)
    {
        MaSanPham = maSanPham;
        TenSanPham = tenSanPham;
        GiaGoc = giaGoc;
    }
}

class DienTu : SanPham
{
    public double ThueBaoHanh {get; set;}

    public DienTu(string maSanPham, string tenSanPham, double giaGoc, double thueBaoHanh) 
    : base(maSanPham, tenSanPham, giaGoc)
    {
        ThueBaoHanh = thueBaoHanh;
    }

    public override double TinhGiaBan()
    {
        return ThueBaoHanh + GiaGoc;
    }

    public override void HienThiThongTin()
    {
        base.HienThiThongTin();
        Console.WriteLine($"Thue bao hanh: {ThueBaoHanh}");
    }
    
}

class ThoiTrang : SanPham
{
    public double GiamGia {get; set;}

    public ThoiTrang(string maSanPham, string tenSanPham, double giaGoc, double giamGia)
    : base(maSanPham, tenSanPham, giaGoc)
    {
        GiamGia = giamGia;
    }

    public override double TinhGiaBan()
    {
        return GiaGoc - GiamGia;
    }

    public override void HienThiThongTin()
    {
        base.HienThiThongTin();
        Console.WriteLine($"Giam gia theo mua: {GiamGia}");
    }
}

class ThucPham : SanPham
{
    public double PhiVanChuyen {get; set;}

    public ThucPham(string maSanPham, string tenSanPham, double giaGoc, double phiVanChuyen)
    : base(maSanPham, tenSanPham, giaGoc)
    {
        PhiVanChuyen = phiVanChuyen;
    }

    public override double TinhGiaBan()
    {
        return GiaGoc + PhiVanChuyen;
    }

    public override void HienThiThongTin()
    {
        base.HienThiThongTin();
        Console.WriteLine($"Phi van chuyen: {PhiVanChuyen}");
    }
    

}