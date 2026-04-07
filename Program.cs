using static laba7modules.Subscriber;

namespace laba7modules
{
    //TODO: Context реализовать для Strategy и Template Method
    internal class Program
    {
        static void Main(string[] args)
        {
            // Создаем критериальную стратегию форматирования
            var textStrategy = new TextFormatStrategy();
            var jsonStrategy = new JsonFormatStrategy();

            // Создаем обработчики
            var consoleHandler = new ConsoleHandler(textStrategy);
            var fileHandler = new FileHandler(jsonStrategy, "log.txt");

            // Создаем монитор
            var monitor = new EventMonitor();

            // Подписываем обработчиков
            monitor.OnMetricExceeded += consoleHandler.ProcessEvent;
            monitor.OnMetricExceeded += fileHandler.ProcessEvent;

            // Смоделируем события
            monitor.CheckMetric("CPU_Usage", 85, 80);
            monitor.CheckMetric("Memory_Usage", 70, 75);
            monitor.CheckMetric("Disk_Space", 90, 85);
        }
    }
}
