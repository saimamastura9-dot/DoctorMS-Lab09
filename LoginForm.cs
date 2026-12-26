using System;
using System.Windows.Forms;
namespace DoctorMS
{
    public class LoginForm : BaseForm
    {
        readonly TextBox user,pass;
        readonly Button login;
        readonly Label message;
        readonly UserRepository repo=new UserRepository();
        int attempts;
        public LoginForm() : base("Doctor Management System - Login")
        {
            grid.Visible=false;
            user=Add(new TextBox(),"Username");
            pass=Add(new TextBox{UseSystemPasswordChar=true},"Password");
            message=Add(new Label{AutoSize=true},"");
            login=new Button{Text="Login",Width=100,Height=30};
            Add(login);
            login.Click+=(s,e)=>DoLogin();
            Button("Register",()=>new RegisterForm().ShowDialog());
            AcceptButton=login;
        }
        void DoLogin()
        {
            message.Text="";
            if(string.IsNullOrWhiteSpace(user.Text)||string.IsNullOrWhiteSpace(pass.Text))
            {message.Text="Enter username and password.";return;}
            try
            {
                string error;
                User u=repo.Login(user.Text.Trim(),pass.Text,out error);
                if(u==null)
                {
                    attempts++;
                    message.Text=error+" Attempt "+attempts+" of 3.";
                    pass.Clear();pass.Focus();
                    if(attempts>=3){login.Enabled=false;message.Text="Too many failed attempts. Restart application.";}
                    return;
                }
                attempts=0;
                Session.CurrentUser=u;
                var dashboard=u.CreateDashboard();
                dashboard.FormClosed+=(s,e)=>{
                    Session.Clear();user.Clear();pass.Clear();message.Text="";
                    login.Enabled=true;Show();
                };
                Hide();dashboard.Show();
            }
            catch(Exception ex){message.Text=ex.Message;}
        }
    }
}
