
using System.Data;
using System.Data.SqlClient;

namespace core_mvc_project_turfmate_.Models
{
    public class Turfdb
    {
        SqlConnection con = new SqlConnection(
            @"server=LAPTOP-1HM6SRVO\SQLEXPRESS;database=core_mvc_turfproject;Integrated Security=True;TrustServerCertificate=True"
        );

        public int addturffn(Turfcls obj)
        {
            int turfId = 0;

            try
            {
                SqlCommand cmd = new SqlCommand("sp_AddTurf", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@OwnerId", obj.OwnerId);
                cmd.Parameters.AddWithValue("@TurfName", obj.TurfName);
                cmd.Parameters.AddWithValue("@SportType", obj.SportType);
                cmd.Parameters.AddWithValue("@Description", (object?)obj.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Location", obj.Location);
                cmd.Parameters.AddWithValue("@PricePerHour", obj.PricePerHour);

                con.Open();

                turfId = Convert.ToInt32(cmd.ExecuteScalar());

                con.Close();
            }
            catch
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }

                throw;
            }

            return turfId;
        }

        public void addturfimagefn(int turfid, string imagepath, bool isprimary)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_AddTurfImage", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@TurfId", turfid);
                cmd.Parameters.AddWithValue("@ImagePath", imagepath);
                cmd.Parameters.AddWithValue("@IsPrimary", isprimary);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }

                throw;
            }
        }

        public List<Turfcls> viewownerturfsfn(int ownerid)
        {
            List<Turfcls> lst = new List<Turfcls>();

            try
            {
                SqlCommand cmd = new SqlCommand("sp_ViewOwnerTurfs", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@OwnerId", ownerid);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    Turfcls obj = new Turfcls();

                    obj.TurfId = Convert.ToInt32(dr["TurfId"]);
                    obj.OwnerId = Convert.ToInt32(dr["OwnerId"]);
                    obj.TurfName = dr["TurfName"].ToString();
                    obj.SportType = dr["SportType"].ToString();
                    obj.Description = dr["Description"].ToString();
                    obj.Location = dr["Location"].ToString();
                    obj.PricePerHour = Convert.ToDecimal(dr["PricePerHour"]);
                    obj.IsActive = Convert.ToBoolean(dr["IsActive"]);
                    obj.CreatedOn = Convert.ToDateTime(dr["CreatedOn"]);
                    obj.PrimaryImage = dr["PrimaryImage"] == DBNull.Value
                        ? null
                        : dr["PrimaryImage"].ToString();

                    lst.Add(obj);
                }

                dr.Close();
                con.Close();
            }
            catch
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }

                throw;
            }

            return lst;
        }
        public void updateturffn(Turfcls obj)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_UpdateTurf", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@TurfId", obj.TurfId);
                cmd.Parameters.AddWithValue("@OwnerId", obj.OwnerId);
                cmd.Parameters.AddWithValue("@TurfName", obj.TurfName);
                cmd.Parameters.AddWithValue("@SportType", obj.SportType);
                cmd.Parameters.AddWithValue("@Description", (object?)obj.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Location", obj.Location);
                cmd.Parameters.AddWithValue("@PricePerHour", obj.PricePerHour);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                throw;
            }
        }
        public Turfcls viewturfbyidfn(int turfid, int ownerid)
        {
            Turfcls obj = new Turfcls();

            try
            {
                SqlCommand cmd = new SqlCommand("sp_ViewTurfById", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@TurfId", turfid);
                cmd.Parameters.AddWithValue("@OwnerId", ownerid);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    obj.TurfId = Convert.ToInt32(dr["TurfId"]);
                    obj.OwnerId = Convert.ToInt32(dr["OwnerId"]);
                    obj.TurfName = dr["TurfName"].ToString();
                    obj.SportType = dr["SportType"].ToString();
                    obj.Description = dr["Description"].ToString();
                    obj.Location = dr["Location"].ToString();
                    obj.PricePerHour = Convert.ToDecimal(dr["PricePerHour"]);
                    obj.IsActive = Convert.ToBoolean(dr["IsActive"]);
                    obj.CreatedOn = Convert.ToDateTime(dr["CreatedOn"]);
                }
                else
                {
                    obj = null;
                }

                dr.Close();
                con.Close();
            }
            catch
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                throw;
            }

            return obj;
        }
        public void deleteturffn(int turfid, int ownerid)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_DeleteTurf", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@TurfId", turfid);
                cmd.Parameters.AddWithValue("@OwnerId", ownerid);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                throw;
            }
        }
        public List<Bookingcls> viewownerbookingsfn(int ownerid)
        {
            List<Bookingcls> lst = new List<Bookingcls>();

            try
            {
                SqlCommand cmd = new SqlCommand("sp_ViewOwnerBookings", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@OwnerId", ownerid);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    Bookingcls obj = new Bookingcls();

                    obj.BookingId = Convert.ToInt32(dr["BookingId"]);
                    obj.TurfId = Convert.ToInt32(dr["TurfId"]);
                    obj.CustomerId = Convert.ToInt32(dr["CustomerId"]);
                    obj.BookingDate = Convert.ToDateTime(dr["BookingDate"]);
                    obj.StartTime = TimeSpan.Parse(dr["StartTime"].ToString());
                    obj.EndTime = TimeSpan.Parse(dr["EndTime"].ToString());
                    obj.TotalAmount = Convert.ToDecimal(dr["TotalAmount"]);
                    obj.BookingStatus = dr["BookingStatus"].ToString();
                    obj.BookedOn = Convert.ToDateTime(dr["BookedOn"]);

                    obj.TurfName = dr["TurfName"].ToString();
                    obj.CustomerName = dr["CustomerName"].ToString();
                    obj.Phone = dr["Phone"].ToString();

                    lst.Add(obj);
                }

                dr.Close();
                con.Close();
            }
            catch
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                throw;
            }

            return lst;
        }
        public List<Turfcls> viewallturfsfn()
        {
            List<Turfcls> lst = new List<Turfcls>();

            try
            {
                SqlCommand cmd = new SqlCommand("sp_ViewAllTurfs", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    Turfcls obj = new Turfcls();

                    obj.TurfId = Convert.ToInt32(dr["TurfId"]);
                    obj.OwnerId = Convert.ToInt32(dr["OwnerId"]);
                    obj.TurfName = dr["TurfName"].ToString();
                    obj.SportType = dr["SportType"].ToString();
                    obj.Description = dr["Description"].ToString();
                    obj.Location = dr["Location"].ToString();
                    obj.PricePerHour = Convert.ToDecimal(dr["PricePerHour"]);
                    obj.IsActive = Convert.ToBoolean(dr["IsActive"]);
                    obj.CreatedOn = Convert.ToDateTime(dr["CreatedOn"]);

                    obj.PrimaryImage = dr["PrimaryImage"] == DBNull.Value
                        ? null
                        : dr["PrimaryImage"].ToString();

                    lst.Add(obj);
                }

                dr.Close();
                con.Close();
            }
            catch
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                throw;
            }

            return lst;
        }
        public TurfDetailscls? viewturfdetaillfn(int turfid)
        {
            TurfDetailscls? obj = null;

            // Get turf and owner details
            SqlCommand cmd = new SqlCommand("sp_ViewTurfDetails", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TurfId", turfid);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                obj = new TurfDetailscls();

                obj.TurfId = Convert.ToInt32(dr["TurfId"]);
                obj.OwnerId = Convert.ToInt32(dr["OwnerId"]);
                obj.TurfName = dr["TurfName"].ToString();
                obj.SportType = dr["SportType"].ToString();
                obj.Description = dr["Description"].ToString();
                obj.Location = dr["Location"].ToString();
                obj.PricePerHour = Convert.ToDecimal(dr["PricePerHour"]);
                obj.OwnerName = dr["OwnerName"].ToString();
                obj.OwnerPhone = dr["OwnerPhone"].ToString();
            }

            dr.Close();
            con.Close();

            // Get all turf images
            if (obj != null)
            {
                SqlCommand cmd2 = new SqlCommand("sp_ViewTurfImages", con);
                cmd2.CommandType = CommandType.StoredProcedure;
                cmd2.Parameters.AddWithValue("@TurfId", turfid);

                con.Open();

                SqlDataReader dr2 = cmd2.ExecuteReader();

                while (dr2.Read())
                {
                    obj.Images.Add(dr2["ImagePath"].ToString()!);
                }

                dr2.Close();
                con.Close();
            }

            return obj;
        }
        public List<Availabilitycls> viewavailabilityfn(int turfid)
        {
            List<Availabilitycls> lst = new List<Availabilitycls>();

            SqlCommand cmd = new SqlCommand("sp_ViewAvailability", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TurfId", turfid);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Availabilitycls obj = new Availabilitycls();

                obj.AvailabilityId = Convert.ToInt32(dr["AvailabilityId"]);
                obj.TurfId = Convert.ToInt32(dr["TurfId"]);
                obj.DayOfWeek = Convert.ToByte(dr["DayOfWeek"]);
                obj.StartTime = (TimeSpan)dr["StartTime"];
                obj.EndTime = (TimeSpan)dr["EndTime"];
                obj.SlotDuration = Convert.ToInt32(dr["SlotDuration"]);
                obj.IsAvailable = Convert.ToBoolean(dr["IsAvailable"]);

                lst.Add(obj);
            }

            dr.Close();
            con.Close();

            return lst;
        }
        public List<BlockedDatecls> viewblockeddatesfn(int turfid)
        {
            List<BlockedDatecls> lst = new List<BlockedDatecls>();

            SqlCommand cmd = new SqlCommand("sp_ViewBlockedDates", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TurfId", turfid);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                BlockedDatecls obj = new BlockedDatecls();

                obj.BlockId = Convert.ToInt32(dr["BlockId"]);
                obj.TurfId = Convert.ToInt32(dr["TurfId"]);
                obj.BlockDate = Convert.ToDateTime(dr["BlockDate"]);
                obj.Reason = dr["Reason"].ToString();

                lst.Add(obj);
            }

            dr.Close();
            con.Close();

            return lst;
        }
        public bool checkbookingoverlapfn(int turfid, DateTime bookingdate, TimeSpan starttime, TimeSpan endtime)
        {
            SqlCommand cmd = new SqlCommand("sp_CheckBookingOverlap", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@TurfId", turfid);
            cmd.Parameters.AddWithValue("@BookingDate", bookingdate);
            cmd.Parameters.AddWithValue("@StartTime", starttime);
            cmd.Parameters.AddWithValue("@EndTime", endtime);

            con.Open();

            int count = Convert.ToInt32(cmd.ExecuteScalar());

            con.Close();

            if (count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public void addbookingfn(Bookingcls obj, int customerid)
        {
            SqlCommand cmd = new SqlCommand("sp_AddBooking", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@TurfId", obj.TurfId);
            cmd.Parameters.AddWithValue("@CustomerId", customerid);
            cmd.Parameters.AddWithValue("@BookingDate", obj.BookingDate);
            cmd.Parameters.AddWithValue("@StartTime", obj.StartTime);
            cmd.Parameters.AddWithValue("@EndTime", obj.EndTime);
            cmd.Parameters.AddWithValue("@TotalAmount", obj.TotalAmount);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }
        public List<Bookingcls> viewcustomerbookingsfn(int customerid)
        {
            List<Bookingcls> lst = new List<Bookingcls>();

            SqlCommand cmd = new SqlCommand("sp_ViewCustomerBookings", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@CustomerId", customerid);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Bookingcls obj = new Bookingcls();

                obj.BookingId = Convert.ToInt32(dr["BookingId"]);
                obj.TurfId = Convert.ToInt32(dr["TurfId"]);
                obj.CustomerId = Convert.ToInt32(dr["CustomerId"]);
                obj.BookingDate = Convert.ToDateTime(dr["BookingDate"]);
                obj.StartTime = (TimeSpan)dr["StartTime"];
                obj.EndTime = (TimeSpan)dr["EndTime"];
                obj.TotalAmount = Convert.ToDecimal(dr["TotalAmount"]);
                obj.BookingStatus = dr["BookingStatus"].ToString();
                obj.BookedOn = Convert.ToDateTime(dr["BookedOn"]);
                obj.TurfName = dr["TurfName"].ToString();
                obj.Location = dr["Location"].ToString();

                lst.Add(obj);
            }

            dr.Close();
            con.Close();

            return lst;
        }
        public void addavailabilityfn(Availabilitycls obj)
        {
            SqlCommand cmd = new SqlCommand("sp_AddAvailability", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@TurfId", obj.TurfId);
            cmd.Parameters.AddWithValue("@DayOfWeek", obj.DayOfWeek);
            cmd.Parameters.AddWithValue("@StartTime", obj.StartTime);
            cmd.Parameters.AddWithValue("@EndTime", obj.EndTime);
            cmd.Parameters.AddWithValue("@SlotDuration", obj.SlotDuration);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }
        public void updatebookingstatusfn(int bookingid, int ownerid, string bookingstatus)
        {
            SqlCommand cmd = new SqlCommand("sp_UpdateBookingStatus", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@BookingId", bookingid);
            cmd.Parameters.AddWithValue("@OwnerId", ownerid);
            cmd.Parameters.AddWithValue("@BookingStatus", bookingstatus);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }
        public void addreviewfn(Reviewcls obj)
        {
            SqlCommand cmd = new SqlCommand("sp_AddReview", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@BookingId", obj.BookingId);
            cmd.Parameters.AddWithValue("@TurfId", obj.TurfId);
            cmd.Parameters.AddWithValue("@CustomerId", obj.CustomerId);
            cmd.Parameters.AddWithValue("@Rating", obj.Rating);
            cmd.Parameters.AddWithValue("@Comment",
                string.IsNullOrEmpty(obj.Comment) ? DBNull.Value : obj.Comment);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }
        public List<Reviewcls> viewturfreviewsfn(int turfid)
        {
            List<Reviewcls> lst = new List<Reviewcls>();

            SqlCommand cmd = new SqlCommand("sp_ViewTurfReviews", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@TurfId", turfid);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Reviewcls obj = new Reviewcls();

                obj.ReviewId = Convert.ToInt32(dr["ReviewId"]);
                obj.BookingId = Convert.ToInt32(dr["BookingId"]);
                obj.TurfId = Convert.ToInt32(dr["TurfId"]);
                obj.CustomerId = Convert.ToInt32(dr["CustomerId"]);
                obj.Rating = Convert.ToInt32(dr["Rating"]);
                obj.Comment = dr["Comment"] == DBNull.Value
                    ? null
                    : dr["Comment"].ToString();
                obj.CreatedOn = Convert.ToDateTime(dr["CreatedOn"]);
                obj.CustomerName = dr["CustomerName"].ToString();

                lst.Add(obj);
            }

            dr.Close();
            con.Close();

            return lst;
        }
        public List<Reviewcls> viewbookingsforreviewfn(int customerid)
        {
            List<Reviewcls> lst = new List<Reviewcls>();

            SqlCommand cmd = new SqlCommand("sp_ViewBookingsForReview", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@CustomerId", customerid);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Reviewcls obj = new Reviewcls();

                obj.BookingId = Convert.ToInt32(dr["BookingId"]);
                obj.TurfId = Convert.ToInt32(dr["TurfId"]);
                obj.TurfName = dr["TurfName"].ToString();

                lst.Add(obj);
            }

            dr.Close();
            con.Close();

            return lst;
        }
        public List<Reviewcls> viewownerreviewsfn(int ownerid)
        {
            List<Reviewcls> lst = new List<Reviewcls>();

            SqlCommand cmd = new SqlCommand("sp_ViewOwnerReviews", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@OwnerId", ownerid);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Reviewcls obj = new Reviewcls();

                obj.ReviewId = Convert.ToInt32(dr["ReviewId"]);
                obj.BookingId = Convert.ToInt32(dr["BookingId"]);
                obj.TurfId = Convert.ToInt32(dr["TurfId"]);
                obj.CustomerId = Convert.ToInt32(dr["CustomerId"]);
                obj.Rating = Convert.ToInt32(dr["Rating"]);

                obj.Comment = dr["Comment"] == DBNull.Value
                    ? null
                    : dr["Comment"].ToString();

                obj.CreatedOn = Convert.ToDateTime(dr["CreatedOn"]);
                obj.CustomerName = dr["CustomerName"].ToString();
                obj.TurfName = dr["TurfName"].ToString();

                lst.Add(obj);
            }

            dr.Close();
            con.Close();

            return lst;
        }

    }
}
