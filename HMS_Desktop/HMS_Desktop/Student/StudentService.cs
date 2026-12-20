using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS_Desktop
{
    public static class StudentService
    {
        public static string CheckStudent(string name, int age, string phone)
        {
            if (name == "")
            {
                return "Name cannot be empty.";
            }

            if (name.Contains("|"))
            {
                return "Name cannot contain the '|' character.";
            }

            // Age verification (16 se 40)
            if (age < 16 || age > 40)
            {
                return "Age must be between 16 and 40.";
            }

            // Phone verification (11 digits aur sirf numbers)
            if (phone.Length != 11)
            {
                return "Phone number must be exactly 11 digits.";
            }

            for (int i = 0; i < phone.Length; i++)
            {
                if (phone[i] < '0' || phone[i] > '9')
                {
                    return "Phone number can only contain digits.";
                }
            }

            // Same phone number do students ko nahi mil sakta
            for (int i = 0; i < StudentRepository.students.Count; i++)
            {
                if (StudentRepository.students[i].phone == phone)
                {
                    return "A student with this phone number already exists.";
                }
            }

            return "OK";
        }

        public static Student AddStudent(string name, int age, string phone)
        {
            Student student = new Student(name, age, phone);
            StudentRepository.AddStudent(student);
            StudentRepository.SaveToFile();
            return student;
        }

        public static string AllocateRoom(int studentId, int roomNo)
        {
            Student student = StudentRepository.FindById(studentId);
            if (student == null)
            {
                return "Student not found.";
            }

            if (student.HasRoom())
            {
                return "Student already has a room.";
            }

            Room room = RoomRepository.FindByNo(roomNo);
            if (room == null)
            {
                return "Room not found.";
            }

            if (room.IsFull())
            {
                return "Room is full.";
            }

            student.roomNo = roomNo;
            room.AddOccupant();

            StudentRepository.SaveToFile();
            RoomRepository.SaveToFile();

            return "OK";
        }

        public static string PayFee(int studentId)
        {
            Student student = StudentRepository.FindById(studentId);

            if (student == null)
            {
                return "Student not found.";
            }

            if (!student.HasRoom())
            {
                return "Student does not have a room.";
            }

            Room room = RoomRepository.FindByNo(student.roomNo);

            if (room == null)
            {
                return "Room not found.";
            }

            if (!student.PayFee(room.rent))
            {
                return "Fee already paid.";
            }

            StudentRepository.SaveToFile();
            return "OK";
        }

        public static List<Student> GetAllStudents()
        {
            return StudentRepository.students;
        }

        public static Student FindStudent(int id)
        {
            return StudentRepository.FindById(id);
        }

        public static string RemoveStudent(int id)
        {
            Student student = StudentRepository.FindById(id);
            if (student == null)
            {
                return "Student not found.";
            }

            if (student.HasRoom())
            {
                Room room = RoomRepository.FindByNo(student.roomNo);
                if (room != null)
                {
                    room.RemoveOccupant();
                    RoomRepository.SaveToFile();
                }
            }

            StudentRepository.RemoveStudent(student);
            StudentRepository.SaveToFile();
            return "OK";
        }

        public static List<Student> GetPaidStudents()
        {
            List<Student> paidStudents = new List<Student>();
            for (int i = 0; i < StudentRepository.students.Count; i++)
            {
                if (StudentRepository.students[i].feePaid)
                {
                    paidStudents.Add(StudentRepository.students[i]);
                }
            }
            return paidStudents;
        }

        public static List<Student> GetUnpaidStudents()
        {
            List<Student> unpaidStudents = new List<Student>();
            for (int i = 0; i < StudentRepository.students.Count; i++)
            {
                if (!StudentRepository.students[i].feePaid && StudentRepository.students[i].HasRoom())
                {
                    unpaidStudents.Add(StudentRepository.students[i]);
                }
            }
            return unpaidStudents;
        }

        public static float GetTotalFeesReceived()
        {
            float total = 0;
            for (int i = 0; i < StudentRepository.students.Count; i++)
            {
                total = total + StudentRepository.students[i].totalPaid;
            }
            return total;
        }

        public static void StartNewMonth()
        {
            for (int i = 0; i < StudentRepository.students.Count; i++)
            {
                StudentRepository.students[i].ResetFee();
            }
            StudentRepository.SaveToFile();
        }
    }
}