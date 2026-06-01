using System;

namespace Lab5_Version1
{
    public abstract class ConferenceObject
    {
        public string ID { get; set; }
        public string Title { get; set; }
        public string Status { get; set; }
        public DateTime EventDate { get; set; }

        public ConferenceObject(string id, string title, string status, DateTime date)
        {
            ID = id;
            Title = title;
            Status = status;
            EventDate = date;
        }

        // ВІРТУАЛЬНІ МЕТОДИ - дозволяємо нащадкам змінити їхню поведінку
        public virtual void UpdateStatus(Service service, string newStatus)
        {
            Status = newStatus;
            service.PrintAndLog($"[Базовий об'єкт] Статус об'єкта '{Title}' оновлено на: {Status}");
        }

        public virtual bool CheckCriteria(Service service)
        {
            service.PrintAndLog($"[Базовий об'єкт] Перевірка базових критеріїв для '{Title}'...");
            return true;
        }

        public virtual void InitiateCommunication(Service service)
        {
            service.PrintAndLog($"[Базовий об'єкт] Початок комунікації з об'єктом '{Title}'");
        }
    }
}