
using System.Data;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Identity;

namespace core_mvc_project_turfmate_.Models
{
    public class Userdb
    {
        SqlConnection con = new SqlConnection(
            @"server=LAPTOP-1HM6SRVO\SQLEXPRESS;database=core_mvc_turfproject;Integrated Security=True;TrustServerCertificate=True");

        PasswordHasher<Usercls> hasher = new PasswordHasher<Usercls>();

        // REGISTRATION

        public string registerfn(Usercls obj)
        {
            try
            {
                if (obj.UserType != "Owner" && obj.UserType != "Customer")
                {
                    return "Invalid User Type";
                }

                // Hash the password
                obj.PasswordHash = hasher.HashPassword(obj, obj.Password!);

                SqlCommand cmd = new SqlCommand("sp_RegisterUser", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Name", obj.Name);
                cmd.Parameters.AddWithValue("@Email", obj.Email);
                cmd.Parameters.AddWithValue("@Phone", obj.Phone);
                cmd.Parameters.AddWithValue("@Username", obj.Username);
                cmd.Parameters.AddWithValue("@PasswordHash", obj.PasswordHash);
                cmd.Parameters.AddWithValue("@UserType", obj.UserType);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                return "Registered Successfully";
            }
            catch (SqlException ex)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }

                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    return "Username already exists. Please choose another username.";
                }

                return "Registration failed. Please try again.";
            }
        }

        // LOGIN

        public Usercls? loginfn(Usercls obj)
        {
            Usercls? u = null;

            try
            {
                SqlCommand cmd = new SqlCommand("sp_UserLogin", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Username", obj.Username);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    u = new Usercls()
                    {
                        UserId = Convert.ToInt32(dr["UserId"]),
                        Name = dr["Name"].ToString(),
                        Email = dr["Email"].ToString(),
                        Phone = dr["Phone"].ToString(),
                        Username = dr["Username"].ToString(),
                        PasswordHash = dr["PasswordHash"].ToString(),
                        UserType = dr["UserType"].ToString(),
                        IsActive = Convert.ToBoolean(dr["IsActive"]),
                        CreatedOn = Convert.ToDateTime(dr["CreatedOn"])
                    };
                }

                dr.Close();
                con.Close();

                if (u != null)
                {
                    var result = hasher.VerifyHashedPassword(
                        u, u.PasswordHash!, obj.Password!);

                    if (result == PasswordVerificationResult.Success ||
                        result == PasswordVerificationResult.SuccessRehashNeeded)
                    {
                        u.PasswordHash = null;
                        return u;
                    }
                }

                return null;
            }
            catch (Exception)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }

                throw;
            }
        }

        public List<Usercls> viewownersfn()
        {
            List<Usercls> lst = new List<Usercls>();

            SqlCommand cmd = new SqlCommand("sp_ViewOwners", con);
            cmd.CommandType = CommandType.StoredProcedure;

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                lst.Add(new Usercls()
                {
                    UserId = Convert.ToInt32(dr["UserId"]),
                    Name = dr["Name"].ToString(),
                    Email = dr["Email"].ToString(),
                    Phone = dr["Phone"].ToString(),
                    CreatedOn = Convert.ToDateTime(dr["CreatedOn"]),
                    IsActive = Convert.ToBoolean(dr["IsActive"])
                });
            }

            dr.Close();
            con.Close();

            return lst;
        }

        public List<Usercls> viewcustomersfn()
        {
            List<Usercls> lst = new List<Usercls>();

            SqlCommand cmd = new SqlCommand("sp_ViewCustomers", con);
            cmd.CommandType = CommandType.StoredProcedure;

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                lst.Add(new Usercls()
                {
                    UserId = Convert.ToInt32(dr["UserId"]),
                    Name = dr["Name"].ToString(),
                    Email = dr["Email"].ToString(),
                    Phone = dr["Phone"].ToString(),
                    CreatedOn = Convert.ToDateTime(dr["CreatedOn"]),
                    IsActive = Convert.ToBoolean(dr["IsActive"])
                });
            }

            dr.Close();
            con.Close();

            return lst;
        }
        public void updateuserstatusfn(int userid, bool isactive)
        {
            SqlCommand cmd = new SqlCommand("sp_UpdateUserStatus", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserId", userid);
            cmd.Parameters.AddWithValue("@IsActive", isactive);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }
        //public void createadminfn()
        //{
        //    Usercls obj = new Usercls();

        //    obj.PasswordHash = hasher.HashPassword(obj, "Admin@123");

        //    SqlCommand cmd = new SqlCommand(
        //        "INSERT INTO Users (Name, Email, Phone, Username, PasswordHash, UserType, IsActive, CreatedOn) VALUES (@Name, @Email, @Phone, @Username, @PasswordHash, @UserType, @IsActive, GETDATE())",
        //        con);

        //    cmd.Parameters.AddWithValue("@Name", "TurfMate Admin");
        //    cmd.Parameters.AddWithValue("@Email", "admin@turfmate.com");
        //    cmd.Parameters.AddWithValue("@Phone", "9999999999");
        //    cmd.Parameters.AddWithValue("@Username", "admin");
        //    cmd.Parameters.AddWithValue("@PasswordHash", obj.PasswordHash);
        //    cmd.Parameters.AddWithValue("@UserType", "Admin");
        //    cmd.Parameters.AddWithValue("@IsActive", true);

        //    con.Open();
        //    cmd.ExecuteNonQuery();
        //    con.Close();
        //}


    }
}
