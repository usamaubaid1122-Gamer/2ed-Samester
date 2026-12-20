using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS_Desktop
{
    public class RoomService
    {
        public static string AddRoom(int roomNo, int capacity, float rent)
        {
            // room number positive hona chahiye, agar negative hai to error message return karo
            if (roomNo <= 0)
            {
                return "Room number must be positive.";
            }
            // ager room number already exist karta hai to error message return karo
            if (RoomRepository.FindByNo(roomNo) != null)
            {
                return "This room already exists.";
            }
            // capacity 1 se 6 ke beech mein hona chahiye, agar nahi hai to error message return karo
            if (capacity < 1 || capacity > 6)
            {
                return "Capacity must be from 1 to 6.";
            }
            // rent 0 se zyada hona chahiye, agar nahi hai to error message return karo
            if (rent <= 0)
            {
                return "Rent must be greater than 0.";
            }
            // ager sab kuch sahi hai to naya room create karo aur usko RoomRepository mein add karo
            Room room = new Room(roomNo, capacity, 0, rent);

            // RoomRepository ke rooms list mein naya room add karo aur usko file mein save karo
            RoomRepository.AddRoom(room);
            RoomRepository.SaveToFile();

            return "OK";
        }

        public static Room GetHighestRentRoom()
        {
            if (RoomRepository.rooms.Count == 0)
            {
                return null;
            }

            Room best = RoomRepository.rooms[0];

            for (int i = 1; i < RoomRepository.rooms.Count; i++)
            {
                if (RoomRepository.rooms[i].rent > best.rent)
                {
                    best = RoomRepository.rooms[i];
                }
            }

            return best;
        }
        
        public static int GetSeatsAllocated()
        {
            int total = 0;

            for (int i = 0; i < RoomRepository.rooms.Count; i++)
            {
                total = total + RoomRepository.rooms[i].occupied; // ye line har room ke occupied seats ko total mein add kar rahi hai
            }

            return total;
        }


        public static List<Room> GetAllRooms()
        {
            return RoomRepository.rooms;// ye function RoomRepository ke rooms list ko return karta hai
        }

        public static List<Room> GetAvailableRooms()
        {
            return RoomRepository.GetAvailableRooms();// ye function RoomRepository ke GetAvailableRooms
                                                      // function ko call karke available rooms ko return karta hai
        }

        public static Room FindRoom(int roomNo)
        {
            return RoomRepository.FindByNo(roomNo);
        }

        public static int GetTotalSeats()
        {
            int total = 0;

            for (int i = 0; i < RoomRepository.rooms.Count; i++)
            {
                total = total + RoomRepository.rooms[i].capacity; // ye line har room ke capacity ko total mein add kar rahi hai
            }

            return total;
        }

        public static List<Room> GetRoomsInUse()
        {
            List<Room> roomsInUse = new List<Room>();

            for (int i = 0; i < RoomRepository.rooms.Count; i++)
            {
                if (RoomRepository.rooms[i].occupied > 0) // ager room ma 1 bacha bhi hai to usko roomsInUse list mein add karo
                {
                    roomsInUse.Add(RoomRepository.rooms[i]);
                }
            }

            return roomsInUse; 
        }
    }
    
}