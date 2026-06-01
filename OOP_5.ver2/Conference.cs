using Lab5_Version1;
using System;
using System.Net.NetworkInformation;

namespace Lab5_Version2
{
    public class Conference : ConferenceObject
    {
        public string Location { get; set; }
        public int DirectionsCount { get; set; }
        public int ParticipantsCount { get; set; }

        public Conference(string id, string title, string status, DateTime date, string location, int directionsCount)
            : base(id, title, status, date)
        {
            Location = location;
            DirectionsCount = directionsCount;
            ParticipantsCount = 0;
        }

        public override void UpdateStatus(Service service, string newStatus) { Status = newStatus; }
        public override bool CheckCriteria(Service service) { return true; }
        public override void InitiateCommunication(Service service) { }

        // БІНАРНІ ОПЕРАТОРИ
        public static Conference operator +(Conference c, int count)
        {
            c.ParticipantsCount += count;
            return c;
        }

        public static Conference operator -(Conference c, int count)
        {
            c.ParticipantsCount -= count;
            if (c.ParticipantsCount < 0) c.ParticipantsCount = 0;
            return c;
        }

        public static bool operator >(Conference c1, Conference c2)
        {
            return c1.DirectionsCount > c2.DirectionsCount;
        }

        public static bool operator <(Conference c1, Conference c2)
        {
            return c1.DirectionsCount < c2.DirectionsCount;
        }

        // УНАРНІ ОПЕРАТОРИ
        public static Conference operator ++(Conference c)
        {
            c.DirectionsCount++;
            return c;
        }
    }
}