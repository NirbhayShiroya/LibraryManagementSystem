using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MVC.Models;
using Npgsql;

namespace MVC.BAL
{
    public class UserServices
    {
        private readonly NpgsqlConnection con;

        public UserServices(NpgsqlConnection connection)
        {
            con = connection;
        }

        public UserModel Login(LoginModel login)
        {
            try
            {
                using var cmd = new NpgsqlCommand("SELECT * FROM t_library_user WHERE c_email = @email AND c_password=@pass", con);
                cmd.Parameters.AddWithValue("@email", login.c_email);
                cmd.Parameters.AddWithValue("@pass", login.c_password);

                con.Open();
                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new UserModel
                    {
                        c_user_id = Convert.ToInt32(reader["c_user_id"]),
                        c_name = reader["c_name"].ToString(),
                        c_email = reader["c_email"].ToString(),
                        c_password = reader["c_password"].ToString(),
                        c_gender = reader["c_gender"].ToString(),
                        c_mobile = reader["c_mobile"].ToString(),
                        c_department = reader["c_department"].ToString(),
                        c_state = reader["c_state"].ToString(),
                        c_city = reader["c_city"].ToString(),
                        c_hobby = reader["c_hobby"].ToString(),
                        c_role = reader["c_role"].ToString(),
                        c_image = reader["c_image"].ToString(),
                        c_status = reader["c_status"].ToString(),
                        c_terms = Convert.ToBoolean(reader["c_terms"])
                    };
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in login : " + ex.Message);
                return null;
            }
            finally
            {
                con.Close();
            }
        }

        public int Register(UserModel user)
        {
            try
            {
                using var selectcmd = new NpgsqlCommand("SELECT * FROM t_library_user WHERE c_email=@email AND c_password=@pass", con);
                selectcmd.Parameters.AddWithValue("@email", user.c_email);
                selectcmd.Parameters.AddWithValue("@pass", user.c_password);

                con.Open();
                var res = selectcmd.ExecuteScalar();

                if (res != null)
                {
                    return 0;
                }

                using var insertcmd = new NpgsqlCommand(@"INSERT INTO public.t_library_user(
                c_name, c_email, c_password, c_gender, c_mobile, c_department, c_state, c_city, c_hobby, c_role, c_image, c_status,c_terms)
                VALUES (@name, @email, @pass, @gender, @mobile, @department, @state, @city, @hobby, @role, @image, @status,@terms)", con);

                insertcmd.Parameters.AddWithValue("@name", user.c_name);
                insertcmd.Parameters.AddWithValue("@email", user.c_email);
                insertcmd.Parameters.AddWithValue("@pass", user.c_password);
                insertcmd.Parameters.AddWithValue("@gender", user.c_gender);
                insertcmd.Parameters.AddWithValue("@mobile", user.c_mobile);
                insertcmd.Parameters.AddWithValue("@department", user.c_department);
                insertcmd.Parameters.AddWithValue("@state", user.c_state);
                insertcmd.Parameters.AddWithValue("@city", user.c_city);
                insertcmd.Parameters.AddWithValue("@hobby", user.c_hobby);
                insertcmd.Parameters.AddWithValue("@role", user.c_role);
                insertcmd.Parameters.AddWithValue("@image", user.c_image);
                insertcmd.Parameters.AddWithValue("@status", user.c_status);
                insertcmd.Parameters.AddWithValue("@terms", user.c_terms);

                insertcmd.ExecuteNonQuery();

                return 1;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in Register : " + ex.Message);
                return -1;
            }
            finally
            {
                con.Close();
            }
        }

        public UserModel GetUserDetailsById(int uid)
        {
            try
            {
                using var cmd = new NpgsqlCommand(@"SELECT * FROM t_library_user WHERE c_user_id = @id", con);
                cmd.Parameters.AddWithValue("@id", uid);

                con.Open();
                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new UserModel
                    {
                        c_user_id = Convert.ToInt32(reader["c_user_id"]),
                        c_name = reader["c_name"].ToString(),
                        c_email = reader["c_email"].ToString(),
                        c_password = reader["c_password"].ToString(),
                        c_gender = reader["c_gender"].ToString(),
                        c_mobile = reader["c_mobile"].ToString(),
                        c_department = reader["c_department"].ToString(),
                        c_state = reader["c_state"].ToString(),
                        c_city = reader["c_city"].ToString(),
                        c_hobby = reader["c_hobby"].ToString(),
                        c_role = reader["c_role"].ToString(),
                        c_image = reader["c_image"].ToString(),
                        c_status = reader["c_status"].ToString(),
                        c_terms = Convert.ToBoolean(reader["c_terms"])
                    };
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in GetAllIssueBookById : " + ex.Message);
                return null;
            }
            finally
            {
                con.Close();
            }
        }

        public int UpdateProfile(UserModel user)
        {
            try
            {
                using var cmd = new NpgsqlCommand(@"UPDATE t_library_user
                SET 
                    c_name=@name, c_gender=@gender, 
                    c_mobile=@mobile, c_department=@department, 
                    c_state=@state, c_city=@city, c_hobby=@hobby, 
                    c_image=@image, c_terms=@terms
                WHERE 
                    c_user_id=@id", con);

                cmd.Parameters.AddWithValue("@name", user.c_name);
                cmd.Parameters.AddWithValue("@gender", user.c_gender);
                cmd.Parameters.AddWithValue("@mobile", user.c_mobile);
                cmd.Parameters.AddWithValue("@department", user.c_department);
                cmd.Parameters.AddWithValue("@state", user.c_state);
                cmd.Parameters.AddWithValue("@city", user.c_city);
                cmd.Parameters.AddWithValue("@hobby", user.c_hobby);
                cmd.Parameters.AddWithValue("@image", user.c_image);
                cmd.Parameters.AddWithValue("@terms", user.c_terms);
                cmd.Parameters.AddWithValue("@id", user.c_user_id);

                con.Open();
                return cmd.ExecuteNonQuery() > 0 ? 1 : 0;

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in UpdateProfile : " + ex.Message);
                return 0;
            }
            finally
            {
                con.Close();
            }
        }

        public int IssueBook(BookIssueModel bookIssue)
        {
            try
            {
                using var selectcmd = new NpgsqlCommand(@"SELECT * FROM t_library_book_issue WHERE c_book_id = @bid AND c_user_id = @uid AND c_status = 'Issue'", con);
                selectcmd.Parameters.AddWithValue("@bid", bookIssue.c_book_id);
                selectcmd.Parameters.AddWithValue("@uid", bookIssue.c_user_id);

                con.Open();
                using (var reader = selectcmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        con.Close();
                        return -1;
                    }
                }


                using var cmd = new NpgsqlCommand(@"INSERT INTO public.t_library_book_issue(
                    c_book_id, c_user_id, c_issue_date, c_due_date, c_status)
                    VALUES (@bid,@uid,@issuedate,@duedate,@status)", con);

                cmd.Parameters.AddWithValue("@bid", bookIssue.c_book_id);
                cmd.Parameters.AddWithValue("@uid", bookIssue.c_user_id);
                cmd.Parameters.AddWithValue("@issuedate", bookIssue.c_issue_date);
                cmd.Parameters.AddWithValue("@duedate", bookIssue.c_due_date);
                cmd.Parameters.AddWithValue("@status", bookIssue.c_status);

                return cmd.ExecuteNonQuery() > 0 ? 1 : 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in IssueBook : " + ex.Message);
                return 0;
            }
            finally
            {
                con.Close();
            }
        }

        public List<BookIssueModel> GetAllIssueBookById(int uid)
        {
            var bookissue = new List<BookIssueModel>();
            try
            {
                using var cmd = new NpgsqlCommand(@"SELECT b.c_book_name AS c_book_name,i.* 
                                                    FROM t_library_book b JOIN
                                                    t_library_book_issue i ON b.c_book_id = i.c_book_id 
                                                    WHERE c_user_id = @id
                                                    ORDER BY c_issue_id ", con);
                cmd.Parameters.AddWithValue("@id", uid);

                con.Open();
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    bookissue.Add(new BookIssueModel
                    {
                        c_book_id = Convert.ToInt32(reader["c_book_id"]),
                        c_issue_id = Convert.ToInt32(reader["c_issue_id"]),
                        c_user_id = Convert.ToInt32(reader["c_user_id"]),
                        c_issue_date = Convert.ToDateTime(reader["c_issue_date"]),
                        c_due_date = Convert.ToDateTime(reader["c_due_date"]),
                        c_status = reader["c_status"].ToString(),
                        c_book_name = reader["c_book_name"].ToString()

                    });
                }
            }
            catch (Exception Ex)
            {
                Console.WriteLine("Error in GetAllIssueBookById : " + Ex.Message);
            }
            finally
            {
                con.Close();
            }
            return bookissue;
        }

        public int ReturnBook(BookReturnModel bookReturnModel)
        {
            try
            {
                using var cmd = new NpgsqlCommand(@"INSERT INTO t_library_book_return(
                                        c_user_id, c_issue_id, c_return_date, c_fine)
                                        VALUES (@uid, @issueid, @date, @fine)", con);

                cmd.Parameters.AddWithValue("@uid", bookReturnModel.c_user_id);
                cmd.Parameters.AddWithValue("@issueid", bookReturnModel.c_issue_id);
                cmd.Parameters.AddWithValue("@date", bookReturnModel.c_return_date);
                cmd.Parameters.AddWithValue("@fine", bookReturnModel.c_fine);

                con.Open();
                return cmd.ExecuteNonQuery() > 0 ? 1 : 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in ReturnBook : " + ex.Message);
                return 0;
            }
            finally
            {
                con.Close();
            }
        }

        public int UpdateIssueStatus(int issueid)
        {
            try
            {
                using var cmd = new NpgsqlCommand("UPDATE t_library_book_issue SET c_status = 'Return' WHERE c_issue_id = @id", con);
                cmd.Parameters.AddWithValue("@id", issueid);

                con.Open();
                return cmd.ExecuteNonQuery() > 0 ? 1 : 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in UpdateIssueStatus : " + ex.Message);
                return 0;
            }
            finally
            {
                con.Close();
            }
        }

        public int GetFineByIssueId(int issueid)
        {
            int fine = 0;
            try
            {
                using var cmd = new NpgsqlCommand(@"SELECT r.c_fine FROM 
                        t_library_book_return r JOIN t_library_book_issue i ON 
                        r.c_issue_id = i.c_issue_id WHERE 
                        i.c_status = 'Return' AND r.c_issue_id = @id", con);

                cmd.Parameters.AddWithValue("@id", issueid);

                con.Open();
                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    fine = Convert.ToInt32(reader["c_fine"]);
                }

                return fine;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in GetFineByIssueId : " + ex.Message);
                return 0;
            }
            finally
            {
                con.Close();
            }
        }

        public int ChangePassword(int uid,string Currentpass,string Newpass){
            try
            {
                using var selectcmd = new NpgsqlCommand("SELECT COUNT(*) FROM t_library_user WHERE c_password = @pass AND c_user_id = @id",con);

                selectcmd.Parameters.AddWithValue("@pass",Currentpass);
                selectcmd.Parameters.AddWithValue("@id",uid);

                con.Open();
                var result = Convert.ToInt32(selectcmd.ExecuteScalar());

                if(result == 0)
                {
                    con.Close();
                    return 0;
                }

                using var cmd = new NpgsqlCommand("UPDATE t_library_user SET c_password = @newpass WHERE c_user_id = @id",con);
                cmd.Parameters.AddWithValue("@newpass",Newpass);
                cmd.Parameters.AddWithValue("@id",uid);

                return cmd.ExecuteNonQuery() > 0 ? 1 : 0; 
            }
            catch(Exception ex)
            {
                Console.WriteLine("Error in ChangePassword : " + ex.Message);
                return -1;
            }
            finally
            {
                con.Close();
            }
        }
    }
}