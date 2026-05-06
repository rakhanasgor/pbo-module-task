using System;
using System.Collections.Generic;

class Item
{
    public string Judul { get; set; }
    public int Tahun { get; set; }

    public Item(string judul, int tahun)
    {
        Judul = judul;
        Tahun = tahun;
    }

    public virtual void Deskripsi()
    {
        Console.WriteLine($"Item berjudul {Judul} dirilis pada tahun {Tahun}");
    }

    public void InfoItem()
    {
        Console.WriteLine("==========================================");
        Deskripsi();
        Console.WriteLine("==========================================");
    }
}

class Buku : Item
{
    public string Penulis { get; set; }

    public Buku(string judul, int tahun, string penulis) : base(judul, tahun)
    {
        Penulis = penulis;
    }

    public override void Deskripsi()
    {
        Console.WriteLine($"[Buku] Judul: {Judul}, Tahun: {Tahun}, Penulis: {Penulis}");
    }

    public void CekPenulis()
    {
        Console.WriteLine($"  Penulis buku {Judul} adalah: {Penulis}");
    }
}

class Majalah : Item
{
    public int Edisi { get; set; }

    public Majalah(string judul, int tahun, int edisi) : base(judul, tahun)
    {
        Edisi = edisi;
    }

    public override void Deskripsi()
    {
        Console.WriteLine($"[Majalah] Judul: {Judul}, Tahun: {Tahun}, Edisi: {Edisi}");
    }

    public void InfoEdisi()
    {
        Console.WriteLine($"  Majalah {Judul} - Edisi ke-{Edisi}, Tahun {Tahun}");
    }
}

class Novel : Buku
{
    public Novel(string judul, int tahun, string penulis) : base(judul, tahun, penulis) { }

    public override void Deskripsi()
    {
        Console.WriteLine($"[Novel] Judul: {Judul}, Tahun: {Tahun}, Penulis: {Penulis}");
    }

    public void BacaSinopsis()
    {
        Console.WriteLine("  Sinopsis tidak tersedia, silakan baca buku aslinya!");
    }
}

class Komik : Buku
{
    public Komik(string judul, int tahun, string penulis) : base(judul, tahun, penulis) { }

    public override void Deskripsi()
    {
        Console.WriteLine($"[Komik] Judul: {Judul}, Tahun: {Tahun}, Penulis/Ilustrator: {Penulis}");
    }

    public void TampilkanIlustrasi()
    {
        Console.WriteLine("  [===  GAMBAR ILUSTRASI KOMIK  ===]");
    }
}

class MajalahAnak : Majalah
{
    public MajalahAnak(string judul, int tahun, int edisi) : base(judul, tahun, edisi) { }

    public override void Deskripsi()
    {
        Console.WriteLine($"[Majalah Anak] Judul: {Judul}, Tahun: {Tahun}, Edisi: {Edisi}");
    }

    public void KategoriAnak()
    {
        Console.WriteLine($"  {Judul} adalah majalah kategori ANAK-ANAK.");
        Console.WriteLine("  Konten: Cerita bergambar, teka-teki, dan aktivitas edukatif.");
    }
}

class MajalahTeknologi : Majalah
{
    public MajalahTeknologi(string judul, int tahun, int edisi) : base(judul, tahun, edisi) { }

    public override void Deskripsi()
    {
        Console.WriteLine($"[Majalah Teknologi] Judul: {Judul}, Tahun: {Tahun}, Edisi: {Edisi}");
    }

    public void TopikTeknologi()
    {
        Console.WriteLine($"  {Judul} adalah majalah kategori TEKNOLOGI.");
        Console.WriteLine("  Topik: AI, Pemrograman, Gadget terbaru, dan Inovasi Digital.");
    }
}

class Perpustakaan
{
    private List<Item> koleksi = new List<Item>();

    public void TambahItem(Item item)
    {
        koleksi.Add(item);
        Console.WriteLine($"  Item {item.Judul} berhasil ditambahkan ke perpustakaan.");
    }

    public void DaftarItem()
    {
        Console.WriteLine("\n========== DAFTAR KOLEKSI PERPUSTAKAAN ==========");
        if (koleksi.Count == 0)
        {
            Console.WriteLine("  Perpustakaan masih kosong.");
            return;
        }

        for (int i = 0; i < koleksi.Count; i++)
        {
            Console.Write($"  {i + 1}. ");
            koleksi[i].Deskripsi();
        }

        Console.WriteLine("=================================================");
        Console.WriteLine();
    }
}

class Program
{
    static void Main(string[] args)
    {
        Perpustakaan perpustakaan = new Perpustakaan();

        Novel novel1 = new Novel("Laskar Pelangi", 2005, "Andrea Hirata");
        Novel novel2 = new Novel("Bumi Manusia", 1980, "Pramoedya Ananta Toer");
        Komik komik1 = new Komik("Naruto", 1999, "Masashi Kishimoto");
        Komik komik2 = new Komik("One Piece", 1997, "Eiichiro Oda");
        MajalahAnak majanak = new MajalahAnak("Bobo", 2024, 52);
        MajalahTeknologi majteknologi = new MajalahTeknologi("InfoKomputer", 2024, 11);

        Console.WriteLine("Menambahkan item ke perpustakaan:");
        perpustakaan.TambahItem(novel1);
        perpustakaan.TambahItem(novel2);
        perpustakaan.TambahItem(komik1);
        perpustakaan.TambahItem(komik2);
        perpustakaan.TambahItem(majanak);
        perpustakaan.TambahItem(majteknologi);

        perpustakaan.DaftarItem();

        Console.WriteLine("Demonstrasi Polymorphism (method deskripsi):");
        Item[] semuaItem = { novel1, novel2, komik1, komik2, majanak, majteknologi };
        foreach (Item item in semuaItem)
        {
            Console.Write("  ");
            item.Deskripsi();
        }
        Console.WriteLine();
        Console.WriteLine("Memanggil Method Khusus Tiap Kelas:");

        Console.WriteLine("-- InfoItem() dari Novel --");
        novel1.InfoItem();
        Console.WriteLine();

        Console.WriteLine("-- Deskripsi() dari Novel dan Majalah --");
        novel1.Deskripsi();
        majanak.Deskripsi();
        Console.WriteLine();

        Console.WriteLine("-- CekPenulis() dari Buku/Novel --");
        novel1.CekPenulis();
        novel2.CekPenulis();
        Console.WriteLine();

        Console.WriteLine("-- BacaSinopsis() dari Novel --");
        novel1.BacaSinopsis();
        Console.WriteLine();

        Console.WriteLine("-- Info Lengkap dari Novel --");
        Console.WriteLine($"  Judul  : {novel1.Judul}");
        Console.WriteLine($"  Tahun  : {novel1.Tahun}");
        Console.WriteLine($"  Penulis: {novel1.Penulis}");
        Console.WriteLine();

        Console.WriteLine("-- TopikTeknologi() dari MajalahTeknologi --");
        majteknologi.TopikTeknologi();
        Console.WriteLine();

        Console.WriteLine("-- Membuat objek komik dengan variabel item --");
        Item KomikBaru = new Komik("Sri Asih", 1954, "R.A. Kosasih");

        Console.WriteLine("\n-- TampilkanIlustrasi() dari Komik --");
        komik1.TampilkanIlustrasi();

        Console.WriteLine("\n-- InfoEdisi() dari Majalah --");
        majanak.InfoEdisi();
        majteknologi.InfoEdisi();

        Console.WriteLine("\n-- KategoriAnak() dari MajalahAnak --");
        majanak.KategoriAnak();
    }
}