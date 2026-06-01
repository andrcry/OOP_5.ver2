using Lab5_Version1;
using System;
using System.Net.NetworkInformation;

namespace Lab5_Version2
{
    public class Author : ConferenceObject
    {
        public string Degree { get; set; }
        public double ParticipationCost { get; set; }

        public Author(string id, string name, string status, DateTime date, string degree, double cost)
            : base(id, name, status, date)
        {
            Degree = degree;
            ParticipationCost = cost;
        }

        public override void UpdateStatus(Service service, string newStatus) { Status = newStatus; }
        public override bool CheckCriteria(Service service) { return true; }
        public override void InitiateCommunication(Service service) { }

        // БІНАРНІ ОПЕРАТОРИ
        public static Author operator +(Author a, double amount)
        {
            a.ParticipationCost += amount;
            return a;
        }

        public static Author operator -(Author a, double amount)
        {
            a.ParticipationCost -= amount;
            if (a.ParticipationCost < 0) a.ParticipationCost = 0;
            return a;
        }

        public static bool operator >(Author a1, Author a2)
        {
            return a1.EventDate > a2.EventDate; // Порівняння за датою подачі
        }

        public static bool operator <(Author a1, Author a2)
        {
            return a1.EventDate < a2.EventDate;
        }
    }
}