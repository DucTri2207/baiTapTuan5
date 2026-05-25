using baiTapTuan5.Models;
using Microsoft.EntityFrameworkCore;

namespace baiTapTuan5.Data;

public static class SeedData
{
    public static async Task InitializeAsync(BookDbContext context)
    {
        await BaselineExistingDatabaseAsync(context);
        await context.Database.MigrateAsync();

        if (await context.Categories.AnyAsync())
        {
            return;
        }

        var categories = new[]
        {
            new Category { CategoryName = "Cuộc sống" },
            new Category { CategoryName = "Lập trình" },
            new Category { CategoryName = "Sức Khỏe" }
        };

        context.Categories.AddRange(categories);
        await context.SaveChangesAsync();

        var categoryLookup = await context.Categories.ToDictionaryAsync(category => category.CategoryName);

        context.Books.AddRange(
            new Book
            {
                Title = "Cho Tôi Xin Một Vé Đi Tuổi Thơ",
                Author = "Nguyễn Nhật Ánh",
                CategoryId = categoryLookup["Cuộc sống"].CategoryId,
                Price = 61600,
                Image = "cho-toi-xin-mot-ve-di-tuoi-tho.svg",
                Description = "Truyện dài dịu dàng về thế giới trẻ thơ, nơi những ký ức trong veo được kể lại bằng giọng văn hóm hỉnh và nhiều cảm xúc."
            },
            new Book
            {
                Title = "Cuộc Sống Rất Giống Cuộc Đời",
                Author = "Hải Dớ",
                CategoryId = categoryLookup["Cuộc sống"].CategoryId,
                Price = 61000,
                Image = "cuoc-song-rat-giong-cuoc-doi.svg",
                Description = "Đàn ông tuổi 15 mơ ước thành đàn ông tuổi 20, đàn ông tuổi 20 mơ ước thành đàn ông tuổi 30, và đến tuổi 40 lại muốn quay về tuổi 30 với toàn bộ tài sản của mình."
            },
            new Book
            {
                Title = "Lập Trình C",
                Author = "TS. Lê Minh Vỹ",
                CategoryId = categoryLookup["Lập trình"].CategoryId,
                Price = 95000,
                Image = "lap-trinh-c.svg",
                Description = "Giáo trình nhập môn lập trình C, trình bày cú pháp căn bản, kiểu dữ liệu, mảng, con trỏ và bài tập thực hành theo từng chương."
            },
            new Book
            {
                Title = "Core Java Fundamentals, Volume 1",
                Author = "Cay Horstmann",
                CategoryId = categoryLookup["Lập trình"].CategoryId,
                Price = 140000,
                Image = "core-java-fundamentals.svg",
                Description = "Tài liệu nền tảng về Java, tập trung vào cú pháp, hướng đối tượng, lớp, kế thừa, xử lý ngoại lệ và các kỹ thuật lập trình cốt lõi."
            });

        await context.SaveChangesAsync();
    }

    private static async Task BaselineExistingDatabaseAsync(BookDbContext context)
    {
        if (!await context.Database.CanConnectAsync())
        {
            return;
        }

        await context.Database.ExecuteSqlRawAsync("""
            IF OBJECT_ID(N'[dbo].[Book]', N'U') IS NOT NULL
                AND OBJECT_ID(N'[dbo].[Category]', N'U') IS NOT NULL
            BEGIN
                IF OBJECT_ID(N'[dbo].[__EFMigrationsHistory]', N'U') IS NULL
                BEGIN
                    CREATE TABLE [dbo].[__EFMigrationsHistory] (
                        [MigrationId] nvarchar(150) NOT NULL,
                        [ProductVersion] nvarchar(32) NOT NULL,
                        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
                    );
                END;

                IF NOT EXISTS (
                    SELECT 1
                    FROM [dbo].[__EFMigrationsHistory]
                    WHERE [MigrationId] = N'20260525093000_InitialCreate'
                )
                BEGIN
                    INSERT INTO [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
                    VALUES (N'20260525093000_InitialCreate', N'8.0.11');
                END;
            END;
            """);
    }
}
