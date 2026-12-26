using System;
using System.Data;
using System.Data.SqlClient;
namespace DoctorMS
{
    public class UserRepository
    {
        public User Login(string username,string password,out string error)
        {
            error="";
            var t=Db.Query("SELECT UserId,FullName,Role,Status,PasswordHash FROM Users WHERE Username=@p0",username);
            if(t.Rows.Count==0 || (string)t.Rows[0]["PasswordHash"]!=Db.Hash(password))
            { error="Invalid username or password."; return null; }
            var r=t.Rows[0];
            if((string)r["Status"]!="Active")
            { error=(string)r["Status"]=="Pending"?"Account is pending admin approval.":"Account is suspended."; return null; }
            return User.FromRole((string)r["Role"],(int)r["UserId"],(string)r["FullName"]);
        }
        public bool UsernameExists(string username)=>Db.Query("SELECT UserId FROM Users WHERE Username=@p0",username).Rows.Count>0;
        public bool EmailExists(string email)=>Db.Query("SELECT UserId FROM Users WHERE Email=@p0",email).Rows.Count>0;
        public void Register(string name,string email,string username,string password,string role,object spec,string place,decimal fee)
        {
            Db.Execute(@"SET XACT_ABORT ON; BEGIN TRAN;
            INSERT Users(FullName,Email,Username,PasswordHash,Role,Status) VALUES(@p0,@p1,@p2,@p3,@p4,@p5);
            IF @p4='Doctor' INSERT Doctors(DoctorId,SpecialtyId,Location,Fee) VALUES(SCOPE_IDENTITY(),@p6,@p7,@p8);
            COMMIT;",name,email,username,Db.Hash(password),role,role=="Doctor"?"Pending":"Active",spec??DBNull.Value,place,fee);
        }
    }
}
