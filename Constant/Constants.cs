//Sql-də olmayan SchoolDB verilənlər bazasını yaratmaq və ona qoşulmaq üçün istifadə olunan connection string sabit olaraq saxlanılır.
namespace DataBaseAndTableCreatedWithEF_Core_ConsolePoject.Constant
{
    public class Constants
    {
        public static readonly string URL =
                                        @"Server=(localdb)\MSSQLLocalDB;
                                        Database=SchoolDB;
                                        Trusted_Connection=True;
                                        TrustServerCertificate=True;";

    }
}
