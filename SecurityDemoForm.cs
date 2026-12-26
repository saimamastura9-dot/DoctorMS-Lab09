using System;
using System.Windows.Forms;
namespace DoctorMS
{
    public class SecurityDemoForm:BaseForm
    {
        public SecurityDemoForm():base("SQL security - parameterized login")
        {
            grid.Visible=false;
            var input=Add(new TextBox(),"Username");
            Button("Test parameterized lookup",()=>{
                var t=Db.Query("SELECT UserId,Username FROM Users WHERE Username=@p0",input.Text);
                MessageBox.Show("Input treated as text. Matching rows: "+t.Rows.Count);
            });
            Button("Close",Close);
        }
    }
}
