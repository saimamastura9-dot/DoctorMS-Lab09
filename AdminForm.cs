using System;
using System.Windows.Forms;

namespace DoctorMS
{
    public class AdminForm : BaseForm
    {
        public AdminForm(Admin admin) : base("Admin - " + admin.Name)
        {
            var spec = Add(new TextBox { MaxLength = 50 }, "Specialty");
            bool specs = false;
            void Specs() { specs = true; grid.DataSource = Db.Query("SELECT SpecialtyId,Name FROM Specialties"); }
            string SpecName() => specs && spec.Text.Trim().Length >= 3 ? spec.Text.Trim()
                : throw new Exception("Show specialties and type a name (3+ letters).");
            var search=Add(new TextBox(),"Search name");
            var filter=Combo("Role filter","All","Admin","Doctor","Patient");
            void Refill() { specs=false; grid.DataSource=Db.Query(@"SELECT UserId,FullName,Email,Username,Role,Status FROM Users WHERE (@p0='All' OR Role=@p0) AND FullName LIKE @p1",filter.Text,"%"+search.Text.Trim()+"%"); }
            search.TextChanged+=(s,e)=>Try(Refill);
            filter.SelectedIndexChanged+=(s,e)=>Try(Refill);
            void Set(string status) {
                if(specs) throw new Exception("Show users first.");
                if(grid.CurrentRow==null)throw new Exception("Select a user first.");
                if(grid.CurrentRow.Cells["Role"].Value.ToString()=="Admin")throw new Exception("Admin cannot be changed.");
                if(MessageBox.Show("Change selected user to "+status+"?","Confirm",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
                Db.Execute("UPDATE Users SET Status=@p0 WHERE UserId=@p1 AND Role<>'Admin'",status,SelectedId());Refill();
            }
            Button("Approve", () => Set("Active"));
            Button("Suspend", () => Set("Suspended"));
            Button("Users", Refill);
            Button("Specialties", Specs);
            Button("Add", () => { Db.Execute("INSERT Specialties VALUES(@p0)", SpecName()); Specs(); });
            Button("Update", () => { Db.Execute("UPDATE Specialties SET Name=@p0 WHERE SpecialtyId=@p1", SpecName(), SelectedId()); Specs(); });
            Button("Delete", () =>
            {
                if (!specs) throw new Exception("Show specialties first.");
                if (MessageBox.Show("Delete?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                if (Db.Execute("DELETE FROM Specialties WHERE SpecialtyId=@p0 AND SpecialtyId NOT IN (SELECT SpecialtyId FROM Doctors)", SelectedId()) == 0)
                    throw new Exception("A doctor uses this specialty.");
                Specs();
            });
            Button("Sales report", () => { specs = false; grid.DataSource = Db.Query(@"SELECT u.UserId,u.FullName,COUNT(*) AS Visits,SUM(a.Fee) AS Total
                FROM Appointments a JOIN Users u ON u.UserId=a.DoctorId WHERE a.Status='Completed' GROUP BY u.UserId,u.FullName"); });
            Button("Security demo",()=>new SecurityDemoForm().ShowDialog());
            Button("Logout", Close);
            Load += (s, e) => Try(Refill);
        }
    }
}
