List<Kendaraan> data_kendaraan = new List<Kendaraan>()
{
    new Kendaraan("Vario", 125000, "N 1234 ABC"),
    new Kendaraan("NMAX", 200000, "B 5678 DEF"),
    new Mobil("Avanza", 300000, "B 9012 GHI"),
    new Mobil("BMW", 1000000, "N 27 "),
    new MiniBus("Elf", 400000, "B 7890 MNO"),
    new MiniBus("Hiace", 450000, "B 1122 PQR")
};

while (true)
{
    Console.WriteLine("\n=======> R E N T A L  A R Y  C A R S <=======");
    Console.WriteLine("\nDaftar Kendaraan");

    foreach (var dk in data_kendaraan)
    {
        dk.tampilkanInfo();
    }

    Console.WriteLine("\nPilih Menu: ");
    Console.WriteLine("1. Sewa\n2. Kembali\n3. Keluar");
    Console.Write("Pilihan Anda: ");
    string pilihan = Console.ReadLine();

    if (pilihan == "1") //Proses penyewaan kendaraan
    {
        Console.Write("\nInput nama kendaraan: ");
        string namaKendaraan = Console.ReadLine();

        var cari_kendaran = data_kendaraan.FirstOrDefault(ck => string.Equals(namaKendaraan, ck.NamaKendaraan, StringComparison.OrdinalIgnoreCase));

        if (cari_kendaran == null)
        {
            Console.WriteLine("\nKendaraan tidak ditemukan");
        }
        else if (cari_kendaran.IsAvailable)
        {
            Console.WriteLine("\nInput jumlah hari sewa: ");
            int hari = int.Parse(Console.ReadLine());

            double total_sewa = cari_kendaran.hitungtotal(hari);

            cari_kendaran.ubahstatus();

            Console.WriteLine($"Total pembayaran sewa: Rp {total_sewa}");
        }
        else
        {
            Console.WriteLine("\nKendaraan tidak tersedia");
        }
    }
    else if (pilihan == "2")    //Proses pengembalian kendaraan
    {
        Console.Write("\nInput nama kendaraan: ");
        string namaKendaraan = Console.ReadLine();

        var cari_kendaran = data_kendaraan.FirstOrDefault(ck => string.Equals(namaKendaraan, ck.NamaKendaraan, StringComparison.OrdinalIgnoreCase));

        if (cari_kendaran == null)
        {
            Console.WriteLine("\nKendaraan tidak ditemukan");
        }
        else if (!cari_kendaran.IsAvailable)
        {
            cari_kendaran.ubahstatus();
            Console.WriteLine("\nKendaraan berhasil dikembalikan");
        }
        else
        {
            Console.WriteLine("\nKendaraan tidak sedang disewa");
        }
    }
    else if (pilihan == "3")
    {
        Console.WriteLine("\nTekan E N T E R untuk menutup aplikasi...");
        Console.ReadLine();
        break;
    }
    else
    {
        Console.WriteLine("\nPilihan Invalid!");
    }
}

class Kendaraan
{
    protected string _namaKendaraan;
    protected double _hargaSewaPerHari;
    protected string _nomorPolisi;
    protected bool _IsAvailable;

    public Kendaraan(string nama_Kendaraan, double harga_SewaPerHari, string nomor_Polisi)
    {
        _namaKendaraan = nama_Kendaraan;
        _hargaSewaPerHari = harga_SewaPerHari;
        _nomorPolisi = nomor_Polisi;
        _IsAvailable = true;
    }
    public string NamaKendaraan
    {

        get { return _namaKendaraan; }
        set { _namaKendaraan = value; }
    }
    public double HargaSewaPerHari
    {
        get { return _hargaSewaPerHari; }
        set
        {
            if (value < 0)
                _hargaSewaPerHari = value;

            else
                Console.WriteLine("Harga sewa per hari tidak boleh negatif.");
        }
    }
    public string NomorPolisi
    {
        get { return _nomorPolisi; }
        set { _nomorPolisi = value; }
    }
    public bool IsAvailable
    {
        get { return _IsAvailable; }
    }
    public void tampilkanInfo()
    {
        Console.WriteLine($"Nama Kendaraan: {_namaKendaraan}");
        Console.WriteLine($"Harga Sewa Per Hari: {_hargaSewaPerHari}");
        Console.WriteLine($"Nomor Polisi: {_nomorPolisi}");
        Console.WriteLine($"Ketersediaan: {(_IsAvailable ? "Tersedia" : "Tidak Tersedia")}");
    }
    public void ubahstatus()
    {
        _IsAvailable = !_IsAvailable;
    }

    public virtual double hitungtotal(int jumlahHari)
    {
        return _hargaSewaPerHari * jumlahHari;
    }
}

class Mobil : Kendaraan
{
    private double _biayaAsurani;
    public Mobil(string nama_Kendaraan, double harga_Sewa, string nomer_Polisi) : base(nama_Kendaraan, harga_Sewa, nomer_Polisi)
    {
        _biayaAsurani = 50000;
    }
    public override double hitungtotal(int jumlahHari)
    {
        return base.hitungtotal(jumlahHari) + _biayaAsurani;
    }
}
class MiniBus : Kendaraan
{
    private double _biayaSopir;
    public MiniBus(string nama_Kendaraan, double harga_Sewa, string nomer_Polisi) : base(nama_Kendaraan, harga_Sewa, nomer_Polisi)
    {
        _biayaSopir = 100000;
    }
    public override double hitungtotal(int jumlahHari)
    {
        return base.hitungtotal(jumlahHari) + _biayaSopir;
    }
}