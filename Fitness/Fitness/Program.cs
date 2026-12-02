namespace Fitness
{
    internal static class Program
    {
        // Оттук започва изпълнението на приложението.
        [STAThread]
        static void Main()
        {
            // Зареждаме настройките на приложението и отваряме началната форма.
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
