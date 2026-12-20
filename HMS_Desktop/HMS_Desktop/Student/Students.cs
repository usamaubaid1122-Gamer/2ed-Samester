using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS_Desktop
{
    public class Student
    {
        public static int nextId = 1001;

        public int id { get; set; }
        public string name { get; set; }
        public int age { get; set; }
        public string phone { get; set; }
        public int roomNo { get; set; }
        public bool feePaid { get; set; }
        public float totalPaid { get; set; }

        public Student()
        {
            id = 0;
            name = "";
            age = 0;
            phone = "";
            roomNo = 0;
            feePaid = false;
            totalPaid = 0;
        }

        public Student(string name, int age, string phone)
        {
            this.id = nextId;
            nextId++;
            this.name = name;
            this.age = age;
            this.phone = phone;
            this.roomNo = 0;
            this.feePaid = false;
            this.totalPaid = 0;
        }

        public Student(int id, string name, int age, string phone, int roomNo, bool feePaid, float totalPaid)
        {
            this.id = id;
            this.name = name;
            this.age = age;
            this.phone = phone;
            this.roomNo = roomNo;
            this.feePaid = feePaid;
            this.totalPaid = totalPaid;
        }

        public Student(Student s)
        {
            this.id = s.id;
            this.name = s.name;
            this.age = s.age;
            this.phone = s.phone;
            this.roomNo = s.roomNo;
            this.feePaid = s.feePaid;
            this.totalPaid = s.totalPaid;
        }

        public bool HasRoom()
        {
            return roomNo != 0;
        }

        public bool PayFee(float amount)
        {
            if (feePaid)
            {
                return false; // Agar pehle se fee pay hai to aur nahi lega
            }
            feePaid = true;
            totalPaid = totalPaid + amount;
            return true;
        }

        public void ResetFee()
        {
            feePaid = false;
        }
    }
}