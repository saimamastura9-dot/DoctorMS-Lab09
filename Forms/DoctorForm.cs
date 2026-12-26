using System.Windows.Forms;

namespace DoctorMS
{
    public class DoctorForm : BaseForm
    {
        public DoctorForm(Doctor me) : base("Doctor - " + me.Name)
        {
            void Refill() => grid.DataSource = Db.Query(@"SELECT a.AppointmentId,u.FullName AS Patient,a.ApptDate,a.Slot,a.Fee,a.Status
                FROM Appointments a JOIN Users u ON u.UserId=a.PatientId WHERE a.DoctorId=@p0", me.Id);
            void Set(string status)
            {
                Db.Execute("UPDATE Appointments SET Status=@p0 WHERE AppointmentId=@p1 AND DoctorId=@p2 AND Status='Booked'", status, SelectedId(), me.Id);
                Refill();
            }
            Button("Complete", () => Set("Completed"));
            Button("Cancel", () => Set("Cancelled"));
            Button("Earnings", () => MessageBox.Show("Total: Tk " + Db.Query(
                "SELECT ISNULL(SUM(Fee),0) FROM Appointments WHERE DoctorId=@p0 AND Status='Completed'", me.Id).Rows[0][0]));
            Button("Logout", Close);
            Load += (s, e) => Try(Refill);
        }
    }
}
