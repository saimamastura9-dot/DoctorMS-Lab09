using System.Windows.Forms;

namespace DoctorMS
{
    public abstract class User
    {
        public int Id { get; }
        public string Name { get; }
        protected User(int id, string name) { Id = id; Name = name; }
        public static User FromRole(string role,int id,string name)
        {
            switch(role)
            {
                case "Admin": return new Admin(id,name);
                case "Doctor": return new Doctor(id,name);
                case "Patient": return new Patient(id,name);
                default: throw new System.InvalidOperationException("Unknown role.");
            }
        }
        public abstract Form CreateDashboard();   // polymorphism
    }
    public class Admin : User
    {
        public Admin(int id, string n) : base(id, n) { }
        public override Form CreateDashboard() => new AdminForm(this);
    }
    public class Doctor : User
    {
        public Doctor(int id, string n) : base(id, n) { }
        public override Form CreateDashboard() => new DoctorForm(this);
    }
    public class Patient : User
    {
        public Patient(int id, string n) : base(id, n) { }
        public override Form CreateDashboard() => new PatientForm(this);
    }
}
