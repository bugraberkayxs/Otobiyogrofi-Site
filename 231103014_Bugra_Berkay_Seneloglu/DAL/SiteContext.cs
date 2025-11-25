using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace _231103014_Bugra_Berkay_Seneloglu.DAL;

public partial class SiteContext : DbContext
{
    public SiteContext()
    {
    }

    public SiteContext(DbContextOptions<SiteContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Anasayfa> Anasayfas { get; set; }

    public virtual DbSet<Footer> Footers { get; set; }

    public virtual DbSet<Grupsirketleri> Grupsirketleris { get; set; }

    public virtual DbSet<Header> Headers { get; set; }

    public virtual DbSet<Otobiyografi> Otobiyografis { get; set; }

    public virtual DbSet<Ozgecmis> Ozgecmis { get; set; }

    public virtual DbSet<Ozgecmiskitap> Ozgecmiskitaps { get; set; }

    public virtual DbSet<Ziyaretci> Ziyaretcis { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-JPTISJ0\\SQLEXPRESS;Database=site;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Anasayfa>(entity =>
        {
            entity.ToTable("anasayfa");

            entity.Property(e => e.Anasayfafooter).HasColumnName("anasayfafooter");
        });

        modelBuilder.Entity<Footer>(entity =>
        {
            entity.ToTable("footer");

            entity.Property(e => e.Footeralt).HasColumnName("footeralt");
            entity.Property(e => e.Footerust).HasColumnName("footerust");
        });

        modelBuilder.Entity<Grupsirketleri>(entity =>
        {
            entity.ToTable("grupsirketleri");

            entity.Property(e => e.Grupsirketleriacıklama).HasColumnName("grupsirketleriacıklama");
            entity.Property(e => e.Grupsirketlerianabaslik).HasColumnName("grupsirketlerianabaslik");
            entity.Property(e => e.Grupsirketleribaslik).HasColumnName("grupsirketleribaslik");
        });

        modelBuilder.Entity<Header>(entity =>
        {
            entity.ToTable("header");

            entity.Property(e => e.Anasayfa).HasColumnName("anasayfa");
            entity.Property(e => e.Grupsirketleri).HasColumnName("grupsirketleri");
            entity.Property(e => e.Otobiyografi).HasColumnName("otobiyografi");
            entity.Property(e => e.Ozgecmis).HasColumnName("ozgecmis");
            entity.Property(e => e.Ziyaretcidefteri).HasColumnName("ziyaretcidefteri");
        });

        modelBuilder.Entity<Otobiyografi>(entity =>
        {
            entity.ToTable("otobiyografi");

            entity.Property(e => e.Otobiyografibaslik).HasColumnName("otobiyografibaslik");
            entity.Property(e => e.Otobiyografiicerik).HasColumnName("otobiyografiicerik");
        });

        modelBuilder.Entity<Ozgecmis>(entity =>
        {
            entity.ToTable("ozgecmis");

            entity.Property(e => e.Ozgecmisbaslik).HasColumnName("ozgecmisbaslik");
            entity.Property(e => e.Ozgecmiscocuklari).HasColumnName("ozgecmiscocuklari");
            entity.Property(e => e.Ozgecmisicerik).HasColumnName("ozgecmisicerik");
            entity.Property(e => e.Ozgecmistarih).HasColumnName("ozgecmistarih");
        });

        modelBuilder.Entity<Ozgecmiskitap>(entity =>
        {
            entity.ToTable("ozgecmiskitap");

            entity.Property(e => e.Ozgecmisbaslik).HasColumnName("ozgecmisbaslik");
            entity.Property(e => e.Ozgecmiskatiptarihi).HasColumnName("ozgecmiskatiptarihi");
            entity.Property(e => e.Ozgecmiskitapismi).HasColumnName("ozgecmiskitapismi");
        });

        modelBuilder.Entity<Ziyaretci>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ziyaretci");

            entity.Property(e => e.Id)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("Id");
            entity.Property(e => e.Ziyaretciadsoyad).HasColumnName("ziyaretciadsoyad");
            entity.Property(e => e.Ziyaretcimail).HasColumnName("ziyaretcimail");
            entity.Property(e => e.Ziyaretcimesaj).HasColumnName("ziyaretcimesaj");
            entity.Property(e => e.Ziyaretcisehir).HasColumnName("ziyaretcisehir");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
