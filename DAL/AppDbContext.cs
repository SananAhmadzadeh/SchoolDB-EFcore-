//Data Access Layer (DAL) üçün AppDbContext sinfi yaradılır. Bu sinif Entity Framework Core-un DbContext sinfindən törədilir və verilənlər bazası ilə əlaqə qurmaq üçün istifadə olunur. optionsBuilder içərisində UseSqlServer metodu çağırılaraq verilənlər bazasına qoşulma zənciri (connection string) təyin edilir. Bu zəncir Constant.Constant.URL dəyişənindən götürülür ki, bu da layihədə sabit olaraq saxlanılan verilənlər bazası ünvanını ehtiva edir.
using DataBaseAndTableCreatedWithEF_Core_ConsolePoject.Constant;
using DataBaseAndTableCreatedWithEF_Core_ConsolePoject.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace DataBaseAndTableCreatedWithEF_Core_ConsolePoject.DAL
{
    public class AppDbContext : DbContext //DbContext - Microsoft.EntityFrameworkCore paketindəndir
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //UseSqlServer metodu - Microsoft.EntityFrameworkCore SqlServer paketindəndir
            optionsBuilder.UseSqlServer(Constants.URL); //Constants.URL - Verilənlər bazasına qoşulma zənciri
            base.OnConfiguring(optionsBuilder);
        }
        //Migrasiya üçün Microsoft.EntityFrameworkCore Tools paketini yükləmək lazımdır
        //Migrasiya Üçün Package Manager Console açılmalıdır
        //Migrasiya zamanı yaradılacaq cədvəllər üçün DbSet-lər
        //Hər bir DbSet müvafiq model sinfi ilə əlaqələndirilir
        //DbSet nə iş görür?
        //DbSet<T> EF Core-a deyir ki:
        //T modeli üçün database-də bir table var
        //Bu table-ə CRUD(Create, Read, Update, Delete) əməliyyatları etmək olar
        //Məsələn, Students DbSet-i Student model sinfi ilə əlaqələndirilir və bu cədvəl verilənlər bazasında yaradılacaq
        //Add-migration init - bu əmrlə ilkin migrasiya yaradılır
        //Update -database - bu əmrlə verilənlər bazası yaradılır və ya mövcud verilənlər bazası yenilənir
        public DbSet<Student> Students { get; set; } //Students cədvəli üçün DbSet
        public DbSet<Teacher> Teachers { get; set; } //Teachers cədvəli üçün DbSet
        public DbSet<Group> Groups { get; set; } //Groups cədvəli üçün DbSet
    }
}
