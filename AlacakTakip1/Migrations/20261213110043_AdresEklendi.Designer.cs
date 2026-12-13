using System;
using AlacakTakip1.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AlacakTakip1.Migrations
{
    [DbContext(typeof(AppDbContext))]
    [Migration("20261213110043_AdresEklendi")]
    partial class AdresEklendi
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "8.0.10")
                .HasAnnotation("Relational:MaxIdentifierLength", 63);

            NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns(modelBuilder);

            modelBuilder.Entity("AlacakTakip1.Models.Alacak", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("integer");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<int>("Id"));

                    b.Property<string>("Aciklama")
                        .IsRequired()
                        .HasMaxLength(250)
                        .HasColumnType("character varying(250)");

                    b.Property<int>("MusteriId")
                        .HasColumnType("integer");

                    b.Property<DateTime>("OlusturmaTarihi")
                        .HasColumnType("timestamp with time zone");

                    b.Property<decimal>("Tutar")
                        .HasPrecision(18, 2)
                        .HasColumnType("numeric(18,2)");

                    b.Property<DateOnly>("VadeTarihi")
                        .HasColumnType("date");

                    b.HasKey("Id");

                    b.HasIndex("MusteriId");

                    b.HasIndex("VadeTarihi");

                    b.ToTable("Alacaklar");
                });

            modelBuilder.Entity("AlacakTakip1.Models.Musteri", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("integer");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<int>("Id"));

                    b.Property<string>("AdSoyad")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("character varying(150)");

                    b.Property<string>("Adres")
                        .HasMaxLength(250)
                        .HasColumnType("character varying(250)");

                    b.Property<string>("Eposta")
                        .HasMaxLength(150)
                        .HasColumnType("character varying(150)");

                    b.Property<string>("Notlar")
                        .HasColumnType("text");

                    b.Property<DateTime>("OlusturmaTarihi")
                        .HasColumnType("timestamp with time zone");

                    b.Property<string>("Telefon")
                        .HasMaxLength(20)
                        .HasColumnType("character varying(20)");

                    b.HasKey("Id");

                    b.HasIndex("AdSoyad");

                    b.ToTable("Musteriler");
                });

            modelBuilder.Entity("AlacakTakip1.Models.Tahsilat", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("integer");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<int>("Id"));

                    b.Property<string>("Aciklama")
                        .HasMaxLength(250)
                        .HasColumnType("character varying(250)");

                    b.Property<int>("AlacakId")
                        .HasColumnType("integer");

                    b.Property<DateOnly>("Tarih")
                        .HasColumnType("date");

                    b.Property<decimal>("Tutar")
                        .HasPrecision(18, 2)
                        .HasColumnType("numeric(18,2)");

                    b.HasKey("Id");

                    b.HasIndex("AlacakId");

                    b.ToTable("Tahsilatlar");
                });

            modelBuilder.Entity("AlacakTakip1.Models.Alacak", b =>
                {
                    b.HasOne("AlacakTakip1.Models.Musteri", "Musteri")
                        .WithMany("Alacaklar")
                        .HasForeignKey("MusteriId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Musteri");
                });

            modelBuilder.Entity("AlacakTakip1.Models.Tahsilat", b =>
                {
                    b.HasOne("AlacakTakip1.Models.Alacak", "Alacak")
                        .WithMany("Tahsilatlar")
                        .HasForeignKey("AlacakId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Alacak");
                });

            modelBuilder.Entity("AlacakTakip1.Models.Alacak", b =>
                {
                    b.Navigation("Tahsilatlar");
                });

            modelBuilder.Entity("AlacakTakip1.Models.Musteri", b =>
                {
                    b.Navigation("Alacaklar");
                });
#pragma warning restore 612, 618
        }
    }
}
