namespace laba7modules
{
    //TODO: Context реализовать для Strategy и Template Method
    internal class Program
    {
        static void Main(string[] args)
        {
            EventMonitor monitor = new();
            monitor.OnMetricExceeded += e => Console.WriteLine($"Метрика {e.Data.MetricName} превышена!!!");
        }

        /// <summary>
        /// Класс, представляющий данные о событии мониторинга
        /// </summary>
        public class MetricData(string metricName, double value, double threshold, DateTime
        timestamp)
        {
            // Название метрики
            public string MetricName { get; } = metricName ?? throw new
            ArgumentNullException(nameof(metricName));
            // Зарегистрированное значение
            public double Value { get; } = value;
            // Критический порог
            public double Threshold { get; } = threshold;
            public DateTime Timestamp { get; } = timestamp;
            public override string ToString()
            {
                return $"Metric: {MetricName}, Value: {Value} (Threshold: {Threshold})";
            }
        }

        public class MetricEventArgs(string eventType, MetricData data) :
EventArgs
        {

            public string EventType { get; } = eventType ?? throw new
            ArgumentNullException(nameof(eventType));
            public MetricData Data { get; } = data ?? throw new
            ArgumentNullException(nameof(data));
        }





        public delegate void MetricEventHandler(MetricEventArgs e);
        /// <summary>
        /// Субъект (Subject). Вместо интерфейса ISubject и методов Attach/Detach
        /// использует стандартное событие .NET.
        /// </summary>
        /// 

        // Класс для хранения данных события метрики
        //public class MetricEventData
        //{
        //    public string MetricName { get; }
        //    public double Value { get; }
        //    public double Threshold { get; }

        //    public MetricEventData(string metricName, double value, double threshold)
        //    {
        //        MetricName = metricName;
        //        Value = value;
        //        Threshold = threshold;
        //    }
        //}

        public class EventMonitor
        {

            // Событие (Event) — это ключевой элемент паттерна Observer в C#
            public event MetricEventHandler? OnMetricExceeded;
            public void CheckMetric(string metricName, double value, double threshold)
            {
                Console.WriteLine($"[Monitor]: Checking {metricName} ({value} vs {threshold})");
                if (value > threshold)
                {
                    //ЗДЕСЬ ВАМ НУЖНО СОЗДАТЬ ДАННЫЕ МЕТРИКИ (eventData)
                    // Вместо цикла foreach в методе Notify, мы просто вызываем событие.
                    // ?.Invoke проверяет, есть ли подписчики.
                    var eventData = new MetricData(metricName, value, threshold, DateTime.Now);
                    OnMetricExceeded?.Invoke(new MetricEventArgs(eventType: metricName +
                    "_Exceeded", data: eventData));
                }
            }
        }


    }
}
