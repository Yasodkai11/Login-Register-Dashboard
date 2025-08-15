using System;

namespace SkillsInternational
{
    public class Student
    {
        public int RegNo { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int MobilePhone { get; set; }
        public int HomePhone { get; set; }
        public string ParentName { get; set; } = string.Empty;
        public string NIC { get; set; } = string.Empty;
        public int ContactNo { get; set; }

        public Student()
        {
            DateOfBirth = DateTime.Now;
        }

        public Student(int regNo, string firstName, string lastName, DateTime dateOfBirth, string gender, 
                     string address, string email, int mobilePhone, int homePhone, string parentName, 
                     string nic, int contactNo)
        {
            RegNo = regNo;
            FirstName = firstName;
            LastName = lastName;
            DateOfBirth = dateOfBirth;
            Gender = gender;
            Address = address;
            Email = email;
            MobilePhone = mobilePhone;
            HomePhone = homePhone;
            ParentName = parentName;
            NIC = nic;
            ContactNo = contactNo;
        }

        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(FirstName) &&
                   !string.IsNullOrWhiteSpace(LastName) &&
                   !string.IsNullOrWhiteSpace(Gender) &&
                   !string.IsNullOrWhiteSpace(Address) &&
                   !string.IsNullOrWhiteSpace(Email) &&
                   !string.IsNullOrWhiteSpace(ParentName) &&
                   !string.IsNullOrWhiteSpace(NIC) &&
                   RegNo > 0 &&
                   MobilePhone > 0 &&
                   HomePhone > 0 &&
                   ContactNo > 0;
        }
    }
} 