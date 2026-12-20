using System;
using System.Collections.Generic;
using System.IO;

namespace HMS_Desktop
{
    public static class StudentRepository
    {
        public static List<Student> students = new List<Student>();

        public static void LoadFromFile()
        {
            students.Clear();
            int maxId = 1000;
            if (File.Exists("students.txt"))
            {
                StreamReader reader = new StreamReader("students.txt");
                string line = reader.ReadLine();

                while (line != null)
                {
                    string[] parts = line.Split('|');

                    int id = int.Parse(parts[0]);
                    string name = parts[1];
                    int age = int.Parse(parts[2]);
                    string phone = parts[3];
                    int roomNo = int.Parse(parts[4]);
                    bool feePaid = bool.Parse(parts[5]);
                    float totalPaid = float.Parse(parts[6]);

                    Student s = new Student(id, name, age, phone, roomNo, feePaid, totalPaid);
                    students.Add(s);

                    if (id > maxId)
                    {
                        maxId = id;
                    }
                    line = reader.ReadLine();
                }
                reader.Close();
            }
            Student.nextId = maxId + 1;
        }

        public static void RemoveStudent(Student student)
        {
            int index = -1;
            for (int i = 0; i < students.Count; i++)
            {
                if (students[i].id == student.id)
                {
                    index = i;
                }
            }
            if (index != -1)
            {
                students.RemoveAt(index);
            }
        }

        public static void AddStudent(Student student)
        {
            students.Add(student);
        }

        public static Student FindById(int id)
        {
            for (int i = 0; i < students.Count; i++)
            {
                if (students[i].id == id)
                {
                    return students[i];
                }
            }
            return null;
        }

        public static void SaveToFile()
        {
            StreamWriter writer = new StreamWriter("students.txt");
            for (int i = 0; i < students.Count; i++)
            {
                Student s = students[i];
                writer.WriteLine(s.id + "|" + s.name + "|" + s.age + "|" + s.phone + "|" + s.roomNo + "|" + s.feePaid + "|" + s.totalPaid);
            }
            writer.Close();
        }
    }
}