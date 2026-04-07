using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static laba7modules.Subscriber;
using static laba7modules.Strategy;

namespace laba7modules
{
    internal class TemplateMethod
    {
    }

    public abstract class EventHandlerBase
    {
        public abstract string FormatMessage(string type, object data);
        public abstract void SendMessage(string message);
        public abstract void LogResult();
        protected IFormatStrategy _formatStrategy; //текущая стратегия
        protected EventHandlerBase(IFormatStrategy strategy)
        {
            _formatStrategy = strategy;
        }
        //Метод установки стратегии
        public void SetStrategy(IFormatStrategy strategy)
        {
            _formatStrategy = strategy;
        }

        // Данный метод определит последовательность вызовов
        //Обратите внимание на сигнатуру
        public void ProcessEvent(MetricEventArgs e)
        {
            var message = FormatMessage(e.EventType, e.Data); //форматируем по стратегии
            SendMessage(message); //отправляем уведомление
            LogResult(); //логируем результат (опционально)
        }
    }
    // Конкретный обработчик, выводящий сообщение в консоль
    public class ConsoleHandler : EventHandlerBase
    {
        public ConsoleHandler(IFormatStrategy strategy) : base(strategy)
        {
        }

        public override string FormatMessage(string type, object data)
        {
            if (data is MetricData metricData)
            {
                return _formatStrategy.Format(type, metricData.Timestamp);
            }
            else
            {
                return $"Invalid data for event type {type}";
            }
        }

        public override void SendMessage(string message)
        {
            Console.WriteLine(message);
        }

        public override void LogResult()
        {
            Console.WriteLine("Сообщение успешно отправлено и залогировано в консоль.");
        }
    }

    // Конкретный обработчик, записывающий сообщение в файл
    public class FileHandler : EventHandlerBase
    {
        private string _filePath;

        public FileHandler(IFormatStrategy strategy, string filePath) : base(strategy)
        {
            _filePath = filePath;
        }

        public override string FormatMessage(string type, object data)
        {
            if (data is MetricData metricData)
            {
                return _formatStrategy.Format(type, metricData.Timestamp);
            }
            else
            {
                return $"Invalid data for event type {type}";
            }
        }

        public override void SendMessage(string message)
        {
            try
            {
                File.AppendAllText(_filePath, message + Environment.NewLine);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка записи в файл: {ex.Message}");
            }
        }

        public override void LogResult()
        {
            Console.WriteLine($"Сообщение записано в файл: {_filePath}");
        }
    }
}
