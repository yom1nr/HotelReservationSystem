namespace HotelApp
{
    /// <summary>
    /// Central database configuration.
    /// แก้ค่าที่นี่ที่เดียว ใช้ได้ทั้งโปรเจกต์!
    /// </summary>
    public static class DBConfig
    {
        public static string ConnectionString =>
            "server=localhost;port=3306;user=root;password=;database=hotel_management;";
    }
}
