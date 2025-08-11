namespace Pattern2_Piece_jointe_D.Z_18._07._25
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("\n=== Задание 1 ===\n");

            HomeTheaterFacade theater = new HomeTheaterFacade(
                new Projector(),
                new SoundSystem(),
                new StreamingService()
            );


            theater.StartMovie("Inception");
            theater.StopMovie();


            Console.WriteLine("\n=== Задание 2 ===\n");

            // Создаём заказ
            DeliveryOrder order = new DeliveryOrder("Order №4578");

            // Создаём подписчиков (клиентов)
            Customer customer1 = new Customer("John");
            Customer customer2 = new Customer("Emma");

            // Подписываем клиентов на уведомления
            order.AddObserver(customer1);
            order.AddObserver(customer2);

            // Меняем статус — все подписчики получат уведомление
            order.Status = "Shipped";

            // Можно проверить и другие статусы
            order.Status = "Delivered";


            Console.WriteLine("\n=== Задание 3 ===\n");

            ITextFormatter upperCase = new UpperCaseFormatter();
            ITextFormatter lowerCase = new LowerCaseFormatter();
            ITextFormatter titleCase = new TitleCaseFormatter();

            TextEditor editor = new TextEditor(upperCase);
            Console.WriteLine(editor.FormatText("hello world")); // HELLO WORLD

            editor.SetFormatter(lowerCase);
            Console.WriteLine(editor.FormatText("HELLO WORLD")); // hello world

            editor.SetFormatter(titleCase);
            Console.WriteLine(editor.FormatText("hello world")); // Hello World
        }
    }
}
