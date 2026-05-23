using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace FinalExam_DuarteNicoleValerieM
{
    class ConsultationRecord
    {
        public int RecordId;
        public string StudentName;
        public string StudentId;
        public string Course;
        public string Concern;
        public string Consultant;

        public DateTime CreatedAt;
        public DateTime UpdatedAt;
        public bool IsActive;
        public string Checksum;
    }

    class Program
    {
        static string folder = "Data";
        static string dataFile = "Data/records.txt";
        static string auditFile = "Data/audit.txt";
        static string reportFile = "Data/report.txt";

        static void Main(string[] args)
        {
            InitializeStorage();

            while (true)
            {
                Console.WriteLine("\n===== STUDENT CONSULTATION SYSTEM =====");
                Console.WriteLine("1. Add Record");
                Console.WriteLine("2. View Records");
                Console.WriteLine("3. Search Records");
                Console.WriteLine("4. Update Record");
                Console.WriteLine("5. Soft Delete (by Name)");
                Console.WriteLine("6. Hard Delete (by Name)");
                Console.WriteLine("7. Generate Report");
                Console.WriteLine("8. Exit");
                Console.Write("Choice: ");

                string choice = Console.ReadLine();

                try
                {
                    if (choice == "1") AddRecord();
                    else if (choice == "2") ViewRecords();
                    else if (choice == "3") SearchRecords();
                    else if (choice == "4") UpdateRecord();
                    else if (choice == "5") DeleteRecord(false);
                    else if (choice == "6") DeleteRecord(true);
                    else if (choice == "7") GenerateReport();
                    else if (choice == "8")
                    {
                        Log("EXIT", "Program closed");
                        break;
                    }
                    else Console.WriteLine("Invalid choice.");
                }
                catch (Exception ex)
                {
                    Log("ERROR", ex.Message);
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        // ================= INIT =================
        static void InitializeStorage()
        {
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            if (!File.Exists(dataFile))
                File.WriteAllText(dataFile, "");

            if (!File.Exists(auditFile))
                File.WriteAllText(auditFile, "");

            if (!File.Exists(reportFile))
                File.WriteAllText(reportFile, "");

            Log("INIT", "Storage initialized");
        }

        static bool IsValid(string input)
        {
            return input != null && input.Trim() != "";
        }

        // ================= ADD =================
        static void AddRecord()
        {
            List<ConsultationRecord> list = Load();

            ConsultationRecord r = new ConsultationRecord();

            Console.Write("Student Name: ");
            r.StudentName = Console.ReadLine();
            if (!IsValid(r.StudentName)) return;

            Console.Write("Student ID: ");
            r.StudentId = Console.ReadLine();
            if (!IsValid(r.StudentId)) return;

            Console.Write("Course: ");
            r.Course = Console.ReadLine();
            if (!IsValid(r.Course)) return;

            Console.Write("Concern: ");
            r.Concern = Console.ReadLine();
            if (!IsValid(r.Concern)) return;

            Console.Write("Consultant: ");
            r.Consultant = Console.ReadLine();
            if (!IsValid(r.Consultant)) return;

            r.CreatedAt = DateTime.Now;
            r.UpdatedAt = DateTime.Now;
            r.IsActive = true;

         
            r.RecordId = 0;
            r.Checksum = ComputeChecksum(r);

            list.Add(r);
            Save(list);

            Console.WriteLine("Record added successfully.");
            Log("ADD", r.StudentName);
        }

        // ================= VIEW RECORDS =================
        static void ViewRecords()
        {
            List<ConsultationRecord> list = Load();

            Console.WriteLine("\n====================== ACTIVE RECORDS ======================");
            Console.WriteLine("ID".PadRight(6) +
                              "NAME".PadRight(20) +
                              "STUDENT ID".PadRight(15) +
                              "COURSE".PadRight(10) +
                              "CONSULTANT".PadRight(15) +
                              "CONCERN");

            Console.WriteLine("-----------------------------------------------------------------------------------------------");

            int currentId = 1; 
            foreach (ConsultationRecord r in list)
            {
                if (r.IsActive)
                {
                    Console.WriteLine(
                        currentId.ToString().PadRight(6) +
                        r.StudentName.PadRight(20) +
                        r.StudentId.PadRight(15) +
                        r.Course.PadRight(10) +
                        r.Consultant.PadRight(15) +
                        r.Concern
                    );
                    currentId++;
                }
            }

            Log("READ", "Viewed records");
        }

        // ================= SEARCH =================
        static void SearchRecords()
        {
            List<ConsultationRecord> list = Load();

            Console.Write("Search Name/ID: ");
            string key = Console.ReadLine().ToLower().Trim();

            int currentId = 1;
            foreach (ConsultationRecord r in list)
            {
                if (r.IsActive)
                {
                    if (r.StudentName.ToLower().Contains(key) || r.StudentId.ToLower().Contains(key))
                    {
                        Console.WriteLine(currentId + " | " + r.StudentName + " | " + r.StudentId + " | " + r.Course + " | " + r.Concern);
                    }
                    currentId++;
                }
            }

            Log("SEARCH", key);
        }

        // ================= UPDATE =================
        static void UpdateRecord()
        {
            Console.Write("Enter Student Name to update: ");
            string name = Console.ReadLine().ToLower().Trim();

            List<ConsultationRecord> list = Load();

            foreach (ConsultationRecord r in list)
            {
                if (r.IsActive && r.StudentName.ToLower().Contains(name))
                {
                    Console.WriteLine("Found: " + r.StudentName);

                    Console.Write("New Concern: ");
                    r.Concern = Console.ReadLine();

                    r.UpdatedAt = DateTime.Now;
                    r.Checksum = ComputeChecksum(r);

                    Save(list);

                    Log("UPDATE", r.StudentName);
                    Console.WriteLine("Updated successfully.");
                    return;
                }
            }

            Console.WriteLine("Record not found.");
        }

        // ================= DELETE =================
        static void DeleteRecord(bool hardDelete)
        {
            Console.Write("Enter Student Name to delete: ");
            string name = Console.ReadLine().ToLower().Trim();

            List<ConsultationRecord> list = Load();
            bool found = false;

            if (hardDelete)
            {
                for (int i = list.Count - 1; i >= 0; i--)
                {
                    if (list[i].StudentName.ToLower().Contains(name))
                    {
                        list.RemoveAt(i);
                        found = true;
                    }
                }

                Console.WriteLine("Hard delete completed.");
                Log("HARD DELETE", name);
            }
            else
            {
                foreach (ConsultationRecord r in list)
                {
                    if (r.IsActive && r.StudentName.ToLower().Contains(name))
                    {
                        r.IsActive = false;
                        r.UpdatedAt = DateTime.Now;
                        found = true;
                    }
                }

                Console.WriteLine("Soft delete completed.");
                Log("SOFT DELETE", name);
            }

            if (!found)
                Console.WriteLine("No matching record found.");

            Save(list); 
        }

        // ================= REPORT =================
        static void GenerateReport()
        {
            List<ConsultationRecord> list = Load();

            int total = list.Count;
            int active = 0;
            int deleted = 0;

            foreach (ConsultationRecord r in list)
            {
                if (r.IsActive) active++;
                else deleted++;
            }

            string report =
                "===== REPORT =====\n" +
                "Total Records: " + total + "\n" +
                "Active: " + active + "\n" +
                "Deleted: " + deleted + "\n" +
                "Generated: " + DateTime.Now;

            File.WriteAllText(reportFile, report);

            Log("REPORT", "Generated");
            Console.WriteLine("Report generated successfully.");
        }

        // ================= LOAD =================
        static List<ConsultationRecord> Load()
        {
            List<ConsultationRecord> list = new List<ConsultationRecord>();

            if (!File.Exists(dataFile)) return list;

            string[] lines = File.ReadAllLines(dataFile);

            foreach (string line in lines)
            {
                if (line.Trim() == "") continue;

                try
                {
                    string[] p = line.Split('|');

                    ConsultationRecord r = new ConsultationRecord();
                    r.RecordId = int.Parse(p[0]);
                    r.StudentName = p[1];
                    r.StudentId = p[2];
                    r.Course = p[3];
                    r.Concern = p[4];
                    r.Consultant = p[5];
                    r.CreatedAt = DateTime.Parse(p[6]);
                    r.UpdatedAt = DateTime.Parse(p[7]);
                    r.IsActive = bool.Parse(p[8]);
                    r.Checksum = p[9];

                    list.Add(r);
                }
                catch
                {
                    Log("ERROR", "Corrupted record skipped");
                }
            }

            return list;
        }

        // ================= SAVE  =================
        static void Save(List<ConsultationRecord> list)
        {
            List<string> lines = new List<string>();

            int activeCounter = 1;
            int inactiveCounter = 9999; 

            foreach (ConsultationRecord r in list)
            {
                
                if (r.IsActive)
                {
                    r.RecordId = activeCounter;
                    activeCounter++;
                }
                else
                {
                    r.RecordId = inactiveCounter;
                    inactiveCounter++;
                }

               
                r.Checksum = ComputeChecksum(r);

                lines.Add(
                    r.RecordId + "|" +
                    r.StudentName + "|" +
                    r.StudentId + "|" +
                    r.Course + "|" +
                    r.Concern + "|" +
                    r.Consultant + "|" +
                    r.CreatedAt + "|" +
                    r.UpdatedAt + "|" +
                    r.IsActive + "|" +
                    r.Checksum
                );
            }

            File.WriteAllLines(dataFile, lines);
        }

        // ================= CHECKSUM =================
        static string ComputeChecksum(ConsultationRecord r)
        {
            string raw = r.RecordId + r.StudentName + r.StudentId +
                         r.Course + r.Concern + r.Consultant;

            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
                return Convert.ToBase64String(bytes);
            }
        }

        // ================= LOG =================
        static void Log(string action, string msg)
        {
            File.AppendAllText(auditFile,
                DateTime.Now + " | " + action + " | " + msg + "\n");
        }
    }
}