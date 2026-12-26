using System;
using System.Windows.Forms;

namespace DoctorMS
{
    public class PatientForm : BaseForm
    {
        public PatientForm(Patient me) : base("Patient - " + me.Name)
        {
            var search = Add(new TextBox(), "Doctor name");
            var spec = Combo("Specialty", "All");
            Try(() => { foreach (System.Data.DataRow r in Db.Query("SELECT Name FROM Specialties").Rows) spec.Items.Add(r[0]); });
            var place = Combo("Location", "All", "Dhaka", "Chattogram", "Sylhet");
            var max = Combo("Max fee", "All", "500", "1000", "2000");
            var date = Add(new DateTimePicker { Format = DateTimePickerFormat.Short, MinDate = DateTime.Today }, "Date");
            var slot = Combo("Slot", "10:00 AM", "11:00 AM", "05:00 PM", "06:00 PM");
            bool mine = false;
            void Doctors()
            {
                mine = false;
                grid.DataSource = Db.Query(@"SELECT d.DoctorId,u.FullName,s.Name AS Specialty,d.Location,d.Fee
                    FROM Doctors d JOIN Users u ON u.UserId=d.DoctorId JOIN Specialties s ON s.SpecialtyId=d.SpecialtyId
                    WHERE u.Status='Active' AND u.FullName LIKE @p0 AND (@p1='All' OR s.Name=@p1)
                    AND (@p2='All' OR d.Location=@p2) AND d.Fee<=@p3",
                    "%" + search.Text + "%", spec.Text, place.Text, max.Text == "All" ? 100000 : int.Parse(max.Text));
            }
            void Mine()
            {
                mine = true;
                grid.DataSource = Db.Query(@"SELECT a.AppointmentId,u.FullName AS Doctor,a.ApptDate,a.Slot,a.Fee,a.Status
                    FROM Appointments a JOIN Users u ON u.UserId=a.DoctorId WHERE a.PatientId=@p0", me.Id);
            }
            Button("Search", Doctors);
            Button("Book", () =>
            {
                if (mine) throw new Exception("Click Search and select a doctor.");
                Db.Execute(@"INSERT Appointments(PatientId,DoctorId,ApptDate,Slot,Fee)
                    SELECT @p0,DoctorId,@p2,@p3,Fee FROM Doctors WHERE DoctorId=@p1", me.Id, SelectedId(), date.Value.Date, slot.Text);
                Mine();
            });
            Button("My appointments", Mine);
            Button("Cancel appointment", () =>
            {
                if (!mine) throw new Exception("Open My appointments first.");
                Db.Execute("UPDATE Appointments SET Status='Cancelled' WHERE AppointmentId=@p0 AND PatientId=@p1 AND Status='Booked'", SelectedId(), me.Id);
                Mine();
            });
            Button("Save invoice", () =>
            {
                if (!mine) throw new Exception("Open My appointments first.");
                SelectedId();
                var c = grid.CurrentRow.Cells;
                if ((string)c["Status"].Value == "Cancelled") throw new Exception("Cancelled appointment.");
                using (var d = new SaveFileDialog { Filter = "Text|*.txt", FileName = "Invoice.txt" })
                    if (d.ShowDialog() == DialogResult.OK)
                        System.IO.File.WriteAllText(d.FileName, $"INVOICE #{c[0].Value}\r\nPatient: {me.Name}\r\nDoctor: {c["Doctor"].Value}\r\n"
                            + $"Date: {c["ApptDate"].Value:dd-MMM-yyyy} {c["Slot"].Value}\r\nFee: Tk {c["Fee"].Value}\r\nStatus: {c["Status"].Value}");
            });
            Button("Logout", Close);
            Load += (s, e) => Try(Doctors);
        }
    }
}
