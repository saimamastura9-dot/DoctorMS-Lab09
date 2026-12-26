using System;
using System.Net.Mail;
using System.Windows.Forms;
namespace DoctorMS
{
    public class RegisterForm : BaseForm
    {
        public RegisterForm():base("Register")
        {
            grid.Visible=false;
            var errors=new ErrorProvider(this){BlinkStyle=ErrorBlinkStyle.NeverBlink};
            var name=Add(new TextBox(),"Full name");
            var email=Add(new TextBox(),"Email");
            var user=Add(new TextBox(),"Username");
            var pass=Add(new TextBox{UseSystemPasswordChar=true},"Password");
            var confirm=Add(new TextBox{UseSystemPasswordChar=true},"Confirm password");
            var role=Combo("Role","Patient","Doctor");
            var spec=Combo("Specialty");
            var place=Combo("Location","Dhaka","Chattogram","Sylhet");
            var fee=Add(new NumericUpDown{Minimum=100,Maximum=10000,Value=500},"Fee");
            Action update=()=>{bool d=role.Text=="Doctor";spec.Enabled=d;place.Enabled=d;fee.Enabled=d;};
            role.SelectedIndexChanged+=(s,e)=>update();update();
            Load+=(s,e)=>Try(()=>{
                spec.DisplayMember="Name";spec.ValueMember="SpecialtyId";
                spec.DataSource=Db.Query("SELECT SpecialtyId,Name FROM Specialties");
            });
            Button("Register",()=>{
                errors.Clear();bool valid=true;
                Action<Control,string> fail=(c,m)=>{errors.SetError(c,m);valid=false;};
                if(name.Text.Trim().Length<3)fail(name,"Enter at least 3 characters.");
                try{var a=new MailAddress(email.Text.Trim());if(a.Address!=email.Text.Trim())throw new Exception();}
                catch{fail(email,"Enter a valid email.");}
                if(user.Text.Trim().Length<4||user.Text.Trim().Length>20)fail(user,"Username must be 4-20 characters.");
                if(pass.Text.Length<4)fail(pass,"Password must be at least 4 characters.");
                if(pass.Text!=confirm.Text)fail(confirm,"Passwords do not match.");
                if(role.Text=="Doctor"&&spec.SelectedValue==null)fail(spec,"Choose a specialty.");
                if(!valid)return;
                var repo=new UserRepository();
                if(repo.UsernameExists(user.Text.Trim()))fail(user,"Username already exists.");
                if(repo.EmailExists(email.Text.Trim()))fail(email,"Email already exists.");
                if(!valid)return;
                repo.Register(name.Text.Trim(),email.Text.Trim(),user.Text.Trim(),pass.Text,role.Text,
                    role.Text=="Doctor"?spec.SelectedValue:null,place.Text,fee.Value);
                MessageBox.Show(role.Text=="Doctor"?"Registered. Wait for admin approval.":"Registered. You can log in.");
                name.Clear();email.Clear();user.Clear();pass.Clear();confirm.Clear();
            });
            Button("Close",Close);
        }
    }
}
