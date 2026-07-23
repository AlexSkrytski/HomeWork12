namespace HomeWork12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            var user = new UserRecord
            {
                Username = "JohnDoe",
                Age = 30,
                PasswordHash = "super_secret_hash" // Не попадет в результат
            };

            var serializer = new CustomCsvSerializer();
            string csvResult = serializer.Serialize(user);

            Console.WriteLine($"Сериализованные данные: {csvResult}");
            // Вывод: JohnDoe,30 
        }
    }
}
