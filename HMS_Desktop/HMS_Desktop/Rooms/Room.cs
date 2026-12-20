using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS_Desktop
{
    public class Room
    {
        public int roomNo { get; set; }
        public int capacity { get; set; }
        public int occupied { get; set; }
        public float rent { get; set; }

        public Room()
        {
            roomNo = 0;
            capacity = 1;
            occupied = 0;
            rent = 0;
        }
        public Room(int roomNumber, int capacity, int occupied, float rent)
        {
            this.roomNo = roomNumber;
            this.capacity = capacity;
            this.occupied = occupied;
            this.rent = rent;
        }
        public Room(Room r)
        {
            this.roomNo = r.roomNo;
            this.capacity = r.capacity;
            this.occupied = r.occupied;
            this.rent = r.rent;
        }

        public int GetSeatsLeft()
        {
            return capacity - occupied;
        }

        public bool IsFull()
        {
            return occupied >= capacity;
        }

        public bool IsEmpty()
        {
            return occupied == 0;
        }
        public void AddOccupant()
        {
            if (!IsFull())
            {
                occupied++;
            }
        }

        public void RemoveOccupant()
        {
            if (!IsEmpty())
            {
                occupied--;
            }
        }
    }
}