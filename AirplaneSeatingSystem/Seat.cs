using System;

namespace AirplaneSeatingSystem
{
    // Represents a single seat on the airplane
    [Serializable]
    public class Seat
    {
        public string SeatNumber { get; set; }
        public string SeatClass { get; set; }
        public bool IsAssigned { get; set; }
        public string PassengerName { get; set; }
        public int Row { get; set; }
        public string Column { get; set; }

        // Links passengers traveling together
        public int GroupId { get; set; }

        public Seat()
        {
            IsAssigned = false;
            PassengerName = string.Empty;
            GroupId = -1;
        }

        public Seat(string seatNumber, string seatClass, int row, string column)
        {
            SeatNumber = seatNumber;
            SeatClass = seatClass;
            Row = row;
            Column = column;
            IsAssigned = false;
            PassengerName = string.Empty;
            GroupId = -1;
        }

        public void AssignSeat(string passengerName, int groupId)
        {
            IsAssigned = true;
            PassengerName = passengerName;
            GroupId = groupId;
        }

        public void ClearSeat()
        {
            IsAssigned = false;
            PassengerName = string.Empty;
            GroupId = -1;
        }

        public override string ToString()
        {
            if (IsAssigned)
            {
                return $"{SeatNumber} - {PassengerName}";
            }
            else
            {
                return $"{SeatNumber} - Available";
            }
        }
    }
}