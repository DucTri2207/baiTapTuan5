using baiTapTuan5.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace baiTapTuan5.Migrations;

[DbContext(typeof(BookDbContext))]
[Migration("20260525093000_InitialCreate")]
partial class InitialCreate
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
#pragma warning disable 612, 618
        modelBuilder
            .HasAnnotation("ProductVersion", "8.0.11")
            .HasAnnotation("Relational:MaxIdentifierLength", 128);

        SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

        modelBuilder.Entity("baiTapTuan5.Models.Book", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("int");

            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

            b.Property<string>("Author")
                .IsRequired()
                .HasMaxLength(150)
                .HasColumnType("nvarchar(150)");

            b.Property<int>("CategoryId")
                .HasColumnType("int");

            b.Property<string>("Description")
                .IsRequired()
                .HasMaxLength(4000)
                .HasColumnType("nvarchar(4000)");

            b.Property<string>("Image")
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnType("nvarchar(100)");

            b.Property<decimal>("Price")
                .HasPrecision(18, 0)
                .HasColumnType("decimal(18,0)");

            b.Property<string>("Title")
                .IsRequired()
                .HasMaxLength(150)
                .HasColumnType("nvarchar(150)");

            b.HasKey("Id");

            b.HasIndex("CategoryId");

            b.ToTable("Book");
        });

        modelBuilder.Entity("baiTapTuan5.Models.Category", b =>
        {
            b.Property<int>("CategoryId")
                .ValueGeneratedOnAdd()
                .HasColumnType("int");

            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("CategoryId"));

            b.Property<string>("CategoryName")
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnType("nvarchar(100)");

            b.HasKey("CategoryId");

            b.HasIndex("CategoryName")
                .IsUnique();

            b.ToTable("Category");
        });

        modelBuilder.Entity("baiTapTuan5.Models.Book", b =>
        {
            b.HasOne("baiTapTuan5.Models.Category", "Category")
                .WithMany("Books")
                .HasForeignKey("CategoryId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            b.Navigation("Category");
        });

        modelBuilder.Entity("baiTapTuan5.Models.Category", b =>
        {
            b.Navigation("Books");
        });
#pragma warning restore 612, 618
    }
}
