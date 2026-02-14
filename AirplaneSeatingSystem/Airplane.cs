using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace AirplaneSeatingSystem
{
    [Serializable]
    public class Airplane
    {
        private const int FIRST_CLASS_ROWS = 6;
        private const int FIRST_CLASS_SEATS_PER_ROW = 4;
        private const int ECONOMY_CLASS_ROWS = 25;
        private const int ECONOMY_CLASS_SEATS_PER_ROW = 6;

        public List<Seat> FirstClassSeats { get; set; }
        public List<Seat> EconomyClassSeats { get; set; }

        private int nextGroupId;

        public Airplane()
        {
            FirstClassSeats = new List<Seat>();
            EconomyClassSeats = new List<Seat>();
            nextGroupId = 1;
            InitializeSeats();
        }

        // Creates all 174 seats (24 first class + 150 economy)
        private void InitializeSeats()
        {
            // First class layout: A B | C D (aisle between B and C)
            string[] firstClassColumns = { "A", "B", "C", "D" };

            for (int row = 1; row <= FIRST_CLASS_ROWS; row++)
            {
                for (int i = 0; i < firstClassColumns.Length; i++)
                {
                    string column = firstClassColumns[i];
                    string seatNumber = $"F{row}{column}";
                    FirstClassSeats.Add(new Seat(seatNumber, "First", row, column));
                }
            }

            // Economy layout: A B C | D E F (aisle between C and D)
            string[] economyColumns = { "A", "B", "C", "D", "E", "F" };

            for (int row = 1; row <= ECONOMY_CLASS_ROWS; row++)
            {
                for (int i = 0; i < economyColumns.Length; i++)
                {
                    string column = economyColumns[i];
                    string seatNumber = $"E{row}{column}";
                    EconomyClassSeats.Add(new Seat(seatNumber, "Economy", row, column));
                }
            }
        }

        public Tuple<bool, string, List<string>> AssignSeats(string seatClass, int numberOfPassengers, List<string> passengerNames)
        {
            // Validate the request
            if (seatClass == "First" && numberOfPassengers > 2)
            {
                return Tuple.Create(false, "First class only allows 1-2 passengers together.", new List<string>());
            }

            if (seatClass == "Economy" && numberOfPassengers > 3)
            {
                return Tuple.Create(false, "Economy class only allows 1-3 passengers together.", new List<string>());
            }

            if (passengerNames.Count != numberOfPassengers)
            {
                return Tuple.Create(false, "Number of names doesn't match number of passengers.", new List<string>());
            }

            List<Seat> targetSeats;
            if (seatClass == "First")
            {
                targetSeats = FirstClassSeats;
            }
            else
            {
                targetSeats = EconomyClassSeats;
            }

            List<Seat> availableSeats = FindAvailableSeats(targetSeats, numberOfPassengers, seatClass);

            if (availableSeats.Count == numberOfPassengers)
            {
                int groupId = nextGroupId;
                nextGroupId++;

                List<string> assignedSeatNumbers = new List<string>();

                for (int i = 0; i < numberOfPassengers; i++)
                {
                    availableSeats[i].AssignSeat(passengerNames[i], groupId);
                    assignedSeatNumbers.Add(availableSeats[i].SeatNumber);
                }

                string message = $"Successfully assigned seats: {string.Join(", ", assignedSeatNumbers)}";
                return Tuple.Create(true, message, assignedSeatNumbers);
            }
            else
            {
                return Tuple.Create(false, $"No available seats found for {numberOfPassengers} passenger(s) in {seatClass} class.", new List<string>());
            }
        }

        // Tries to find seats next to each other first, then any available seats
        private List<Seat> FindAvailableSeats(List<Seat> seats, int count, string seatClass)
        {
            // Strategy 1: Look for adjacent seats in the same row
            var availableSeats = seats.Where(s => !s.IsAssigned).ToList();
            var seatsByRow = availableSeats.GroupBy(s => s.Row).OrderBy(g => g.Key);

            foreach (var rowGroup in seatsByRow)
            {
                var rowSeats = rowGroup.OrderBy(s => s.Column).ToList();

                for (int i = 0; i <= rowSeats.Count - count; i++)
                {
                    List<Seat> potentialSeats = new List<Seat>();

                    for (int j = 0; j < count; j++)
                    {
                        if (i + j < rowSeats.Count)
                        {
                            potentialSeats.Add(rowSeats[i + j]);
                        }
                    }

                    // Check if seats are on the same side of the aisle
                    if (potentialSeats.Count == count && AreSeatsAdjacent(potentialSeats, seatClass))
                    {
                        return potentialSeats;
                    }
                }
            }

            // Strategy 2: If no adjacent seats, grab any available ones
            var anyAvailableSeats = seats.Where(s => !s.IsAssigned)
                                         .OrderBy(s => s.Row)
                                         .ThenBy(s => s.Column)
                                         .Take(count)
                                         .ToList();

            if (anyAvailableSeats.Count == count)
            {
                return anyAvailableSeats;
            }

            return new List<Seat>();
        }

        // Checks if seats are on the same side of the aisle
        private bool AreSeatsAdjacent(List<Seat> seats, string seatClass)
        {
            if (seats.Count <= 1)
            {
                return true;
            }

            if (seatClass == "First")
            {
                // Layout: A B | C D
                string[] leftSide = { "A", "B" };
                string[] rightSide = { "C", "D" };

                bool allOnLeft = true;
                bool allOnRight = true;

                foreach (var seat in seats)
                {
                    if (!leftSide.Contains(seat.Column))
                    {
                        allOnLeft = false;
                    }
                    if (!rightSide.Contains(seat.Column))
                    {
                        allOnRight = false;
                    }
                }

                return allOnLeft || allOnRight;
            }
            else
            {
                // Layout: A B C | D E F
                string[] leftSide = { "A", "B", "C" };
                string[] rightSide = { "D", "E", "F" };

                bool allOnLeft = true;
                bool allOnRight = true;

                foreach (var seat in seats)
                {
                    if (!leftSide.Contains(seat.Column))
                    {
                        allOnLeft = false;
                    }
                    if (!rightSide.Contains(seat.Column))
                    {
                        allOnRight = false;
                    }
                }

                return allOnLeft || allOnRight;
            }
        }

        public List<Seat> GetAllSeats(string sortOrder)
        {
            List<Seat> allSeats = new List<Seat>();
            allSeats.AddRange(FirstClassSeats);
            allSeats.AddRange(EconomyClassSeats);

            if (sortOrder == "seatnumber")
            {
                return allSeats.OrderBy(s => s.SeatClass)
                               .ThenBy(s => s.Row)
                               .ThenBy(s => s.Column)
                               .ToList();
            }
            else if (sortOrder == "passengername")
            {
                return allSeats.OrderBy(s => s.IsAssigned ? 0 : 1)
                               .ThenBy(s => s.PassengerName)
                               .ThenBy(s => s.SeatNumber)
                               .ToList();
            }
            else if (sortOrder == "status")
            {
                return allSeats.OrderBy(s => s.IsAssigned ? 0 : 1)
                               .ThenBy(s => s.SeatNumber)
                               .ToList();
            }
            else
            {
                return allSeats;
            }
        }

        public string GetStatistics()
        {
            int firstAvailable = 0;
            int firstTotal = FirstClassSeats.Count;

            foreach (var seat in FirstClassSeats)
            {
                if (!seat.IsAssigned)
                {
                    firstAvailable++;
                }
            }

            int economyAvailable = 0;
            int economyTotal = EconomyClassSeats.Count;

            foreach (var seat in EconomyClassSeats)
            {
                if (!seat.IsAssigned)
                {
                    economyAvailable++;
                }
            }

            int firstBooked = firstTotal - firstAvailable;
            int economyBooked = economyTotal - economyAvailable;

            return $"First Class: {firstBooked}/{firstTotal} assigned, {firstAvailable} available\n" +
                   $"Economy Class: {economyBooked}/{economyTotal} assigned, {economyAvailable} available";
        }

        public void SaveToFile(string filePath)
        {
            try
            {
                FileStream fs = new FileStream(filePath, FileMode.Create);
                BinaryFormatter formatter = new BinaryFormatter();
                formatter.Serialize(fs, this);
                fs.Close();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error saving data: {ex.Message}");
            }
        }

        public static Airplane LoadFromFile(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    return new Airplane();
                }

                FileStream fs = new FileStream(filePath, FileMode.Open);
                BinaryFormatter formatter = new BinaryFormatter();
                Airplane airplane = (Airplane)formatter.Deserialize(fs);
                fs.Close();

                return airplane;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error loading data: {ex.Message}");
            }
        }
    }
}