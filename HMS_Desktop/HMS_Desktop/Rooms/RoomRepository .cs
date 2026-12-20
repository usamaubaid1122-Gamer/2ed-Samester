using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS_Desktop
{
    public class RoomRepository
    {
        public static List<Room> rooms = new List<Room>();

        public static void AddRoom(Room room)
        {
            rooms.Add(room);
        }

        public static Room FindByNo(int roomNo)
        {
            for (int i = 0; i < rooms.Count; i++)
            {
                if (rooms[i].roomNo == roomNo)
                {
                    return rooms[i];
                }
            }
            return null;
        }

        public static void LoadFromFile()
        {
            rooms.Clear();
            if (!File.Exists("rooms.txt"))
            {
                return;
            }

            StreamReader reader = new StreamReader("rooms.txt");
            string line = reader.ReadLine();

            while (line != null)
            {
                string[] parts = line.Split('|');

                int roomNo = int.Parse(parts[0]);
                int capacity = int.Parse(parts[1]);
                int occupied = int.Parse(parts[2]);

                float rent = 0;

                if (parts.Length > 3)
                {
                    rent = float.Parse(parts[3]);
                }

                Room room = new Room(roomNo, capacity, occupied , rent);
                rooms.Add(room);

                line = reader.ReadLine();
            }
            reader.Close();
        }
        // ye function rooms.txt file mein se data read karke RoomRepository ke rooms list mein dalta hai
        public static void SaveToFile()
        {
            StreamWriter writer = new StreamWriter("rooms.txt");
            for (int i = 0; i < rooms.Count; i++)
            {
                Room r = rooms[i];

                writer.WriteLine(r.roomNo + "|" + r.capacity + "|" + r.occupied + "|" + r.rent);
            }
            writer.Close();
        }
        // ye function RoomRepository ke rooms list mein se available rooms ko return karta hai
        public static List<Room> GetAvailableRooms()
        {
            List<Room> availableRooms = new List<Room>();
            for (int i = 0; i < rooms.Count; i++)
            {
                if (!rooms[i].IsFull())
                {
                    availableRooms.Add(rooms[i]);
                }
            }
            return availableRooms;
        }
    }
}