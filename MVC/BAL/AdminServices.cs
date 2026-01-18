using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MVC.Models;
using Npgsql;

namespace MVC.BAL
{
    public class AdminServices
    {
        private readonly NpgsqlConnection con;

        private readonly string _connectionString;

        public AdminServices(NpgsqlConnection connection, IConfiguration configuration)
        {
            con = connection;
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(_connectionString);
        }

        public int AddBook(BookModel book)
        {
            try
            {
                using var cmd = new NpgsqlCommand(@"INSERT INTO t_library_book(
                            c_book_name, c_author, c_category, c_quantity)
                            VALUES (@name, @author, @category, @quantity)", con);

                cmd.Parameters.AddWithValue("@name", book.c_book_name);
                cmd.Parameters.AddWithValue("@author", book.c_author);
                cmd.Parameters.AddWithValue("@category", book.c_category);
                cmd.Parameters.AddWithValue("@quantity", book.c_quantity);

                con.Open();
                return cmd.ExecuteNonQuery() > 0 ? 1 : 0;

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in AddBook : " + ex.Message);
                return 0;
            }
            finally
            {
                con.Close();
            }
        }

        public List<BookModel> GetAllBooks()
        {
            var books = new List<BookModel>();
            try
            {
                var con = GetConnection();
                using var cmd = new NpgsqlCommand("SELECT * FROM t_library_book ORDER BY c_book_id", con);
                con.Open();
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    int bookid = Convert.ToInt32(reader["c_book_id"]);
                    int avail = AvailableQty(bookid);
                    books.Add(new BookModel
                    {
                        c_book_id = Convert.ToInt32(reader["c_book_id"]),
                        c_book_name = reader["c_book_name"].ToString(),
                        c_author = reader["c_author"].ToString(),
                        c_category = reader["c_category"].ToString(),
                        c_quantity = Convert.ToInt32(reader["c_quantity"]),
                        c_availableqty = avail
                    });
                }



            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in GetAllBooks : " + ex.Message);
            }
            finally
            {
                con.Close();
            }
            return books;
        }

        public int UpdateBookDetails(BookModel book)
        {
            try
            {
                using var cmd = new NpgsqlCommand("UPDATE t_library_book SET c_book_name=@bname,c_author=@name,c_category=@category,c_quantity=@quantity WHERE c_book_id = @id", con);
                cmd.Parameters.AddWithValue("@bname", book.c_book_name);
                cmd.Parameters.AddWithValue("@name", book.c_author);
                cmd.Parameters.AddWithValue("@category", book.c_category);
                cmd.Parameters.AddWithValue("@quantity", book.c_quantity);
                cmd.Parameters.AddWithValue("@id", book.c_book_id);

                con.Open();
                return cmd.ExecuteNonQuery() > 0 ? 1 : 0;

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in UpdateBookDetails : " + ex.Message);
                return 0;
            }
            finally
            {
                con.Close();
            }
        }

        public int DeleteBook(int bookid)
        {
            try
            {
                using var cmd = new NpgsqlCommand("DELETE FROM t_library_book WHERE c_book_id = @id", con);
                cmd.Parameters.AddWithValue("@id", bookid);

                con.Open();
                return cmd.ExecuteNonQuery() > 0 ? 1 : 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in DeleteBook : " + ex.Message);
                return 0;
            }
            finally
            {
                con.Close();
            }
        }

        public int AvailableQty(int bookid)
        {
            int AvailableQty = 0;
            try
            {
                var con = GetConnection();
                using var cmd = new NpgsqlCommand(@"
                SELECT 
                    b.c_quantity AS TotalQty,
                    COALESCE(COUNT(i.c_book_id), 0) AS TotalIssue
                FROM t_library_book b
                LEFT JOIN t_library_book_issue i 
                    ON b.c_book_id = i.c_book_id
                    AND i.c_status = 'Issue'
                WHERE b.c_book_id = @id
                GROUP BY b.c_quantity", con);

                cmd.Parameters.AddWithValue("@id", bookid);

                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        AvailableQty = Convert.ToInt32(reader["TotalQty"]) - Convert.ToInt32(reader["TotalIssue"]);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in AvailableQty : " + ex.Message);
            }
            finally
            {
                con.Close();
            }
            return AvailableQty;
        }

        public int TotalFine()
        {
            try
            {
                using var cmd = new NpgsqlCommand("SELECT COALESCE(SUM(r.c_fine),0) AS totalfine FROM t_library_book_return r JOIN t_library_book_issue i ON r.c_issue_id = i.c_issue_id",con);
                con.Open();

                var result = cmd.ExecuteScalar();

                var totalFine = Convert.ToInt32(result);
                return totalFine;
            }
            catch(Exception ex)
            {
                Console.WriteLine("Error in TotalFine : " + ex.Message);
                return 0;
            }
            finally
            {
                con.Close();
            }
        }

        // Event booking Availabelseat calculate

        //  public List<EventModel> GetAllEvent()
        // {
        //     try
        //     {
        //         List<EventModel> events = new List<EventModel>();

        //         using var con = GetConnection();

        //         using NpgsqlCommand cmd = new NpgsqlCommand(@"SELECT e.*,
        //             e.c_total_seat - COALESCE(SUM(CASE WHEN b.c_status = 'Confirmed' THEN b.c_seat_Booked END), 0) AS Availabelseat FROM t_event_exam e
        //             LEFT JOIN t_booking_exam b ON e.c_event_id = b.c_event_id
        //             GROUP BY e.c_event_id", con);

        //         con.Open();

        //         var reader = cmd.ExecuteReader();

        //         while (reader.Read())
        //         {
        //             events.Add(new EventModel
        //             {
        //                 Eventid = Convert.ToInt32(reader["c_event_id"]),
        //                 Ename = reader["c_event_name"].ToString(),
        //                 Edate = Convert.ToDateTime(reader["c_event_date"]),
        //                 Ticketprice = Convert.ToInt32(reader["c_ticket_price"]),
        //                 Totalseats = Convert.ToInt32(reader["c_total_seat"]),
        //                 Eaddress = reader["c_address"].ToString(),
        //                 Availabelseat = Convert.ToInt32(reader["Availabelseat"])
        //             });
        //         }
        //         return events;
        //     }
        //     catch (Exception ex)
        //     {
        //         Console.WriteLine("Error in GetAllEvent : " + ex.Message);
        //         return null;
        //     }
        // }


        // Event booking report calculate

        // public ReportModel Report(int eventid)
        // {
        //     try
        //     {
        //         using var con = GetConnection();

        //         using var cmd = new NpgsqlCommand(@"SELECT 
        //             e.c_event_id,
        //             e.c_total_seat,
        //             COALESCE(SUM(b.c_seat_booked), 0) AS seatbooked,
        //             COALESCE(SUM(b.c_total_amt), 0) AS total_revenue
        //         FROM t_event_exam e
        //         LEFT JOIN t_booking_exam b 
        //             ON e.c_event_id = b.c_event_id
        //             AND b.c_status = 'Confirmed'
        //         WHERE e.c_event_id = @id
        //         GROUP BY e.c_event_id, e.c_total_seat;
        //         ", con);
        //         cmd.Parameters.AddWithValue("@id", eventid);

        //         con.Open();
        //         var reader = cmd.ExecuteReader();

        //         if (reader.Read())
        //         {
        //             int booked = Convert.ToInt32(reader["seatbooked"]);
        //             int total = Convert.ToInt32(reader["c_total_seat"]);

        //             return new ReportModel
        //             {
        //                 Eventid = Convert.ToInt32(reader["c_event_id"]),
        //                 Totalseatsbooked = Convert.ToInt32(reader["seatbooked"]),
        //                 Totalrevenue = Convert.ToInt32(reader["total_revenue"]),
        //                 Remaningseats = total - booked
        //             };
        //         }
        //         return null;
        //     }
        //     catch (Exception ex)
        //     {
        //         Console.WriteLine("Error in Report : " + ex.Message);
        //         return null;
        //     }
        // }


        // IncomeTaxBuddy tax report calculate

        //   public ReportModel GenerateReport()
        // {
        //     decimal total_income = 0;
        //     decimal total_Non_Taxable_Expenses = 0;
        //     decimal total_expense = 0;
        //     decimal taxable_income = 0;
        //     decimal tax = 0;
        //     decimal saving = 0;
        //     try
        //     {
        //         con.Open();

        //         using var totalincomecmd = new NpgsqlCommand("select sum(c_amount) as total_income from t_income_transaction where c_type = 'Income'", con);

        //         using (var reader = totalincomecmd.ExecuteReader())
        //         {
        //             if (reader.Read())
        //             {
        //                 total_income = reader["total_income"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["total_income"]);
        //             }
        //         }

        //         using var totalNonTaxableExpensescmd = new NpgsqlCommand("select sum(c_amount) as total_Non_Taxable_Expenses from t_income_transaction where c_type = 'Expense' AND c_taxable = false", con);

        //         using (var reader = totalNonTaxableExpensescmd.ExecuteReader())
        //         {
        //             if (reader.Read())
        //             {
        //                 total_Non_Taxable_Expenses = reader["total_Non_Taxable_Expenses"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["total_Non_Taxable_Expenses"]);
        //             }
        //         }

        //         using var totalexpensecmd = new NpgsqlCommand("select sum(c_amount) as total_expense from t_income_transaction where c_type = 'Expense'", con);

        //         using (var reader = totalexpensecmd.ExecuteReader())
        //         {
        //             if (reader.Read())
        //             {
        //                 total_expense = reader["total_expense"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["total_expense"]);
        //             }
        //         }
        //         Console.WriteLine("total_income : " + total_income);

        //         taxable_income = total_income - total_Non_Taxable_Expenses;

        //         if (taxable_income <= 400000)
        //         {
        //             tax = 0;
        //         }
        //         else if (taxable_income > 400000 && taxable_income <= 800000)
        //         {
        //             tax = taxable_income * 5 / 100;
        //         }
        //         else if (taxable_income > 800000 && taxable_income <= 1200000)
        //         {
        //             tax = taxable_income * 10 / 100;
        //         }
        //         else if (taxable_income > 1200000 && taxable_income <= 1600000)
        //         {
        //             tax = taxable_income * 15 / 100;
        //         }
        //         else if (taxable_income > 1600000)
        //         {
        //             tax = taxable_income * 30 / 100;
        //         }

        //         saving = total_income - total_expense - tax;

        //         return new ReportModel
        //         {
        //             TaxableIncome = taxable_income,
        //             Savings = saving,
        //             TaxAmount = tax
        //         };

        //     }
        //     catch (Exception ex)
        //     {
        //         Console.WriteLine("Error in GenerateReport : " + ex.Message);
        //         return null;
        //     }
        //     finally
        //     {
        //         con.Close();
        //     }
        // }


        // RoRo ferry status chnag as per date

        //   public IActionResult GetAllBookingById()
        // {
        //     var cid = HttpContext.Session.GetInt32("cid") ?? 0;

        //     if (cid == 0)
        //     {
        //         return RedirectToAction("Login", "Home");
        //     }

        //     var dataa = customerServices.GetAllBookingById(cid);

        //     var todaydate = DateTime.Now;

        //     var status = "";

        //     foreach (var booking in dataa)
        //     {
        //         if (booking.Date < todaydate)
        //         {
        //             status = "Departed";

        //         }

        //         if (booking.Date > todaydate)
        //         {
        //             status = "Scheduled";
        //         }

        //         if (booking.Status == "Cancel")
        //         {
        //             status = "Cancel";
        //         }

        //         customerServices.UpdateStatus(status, booking.Bookingid);
        //     }

        //     var data = customerServices.GetAllBookingById(cid);

        //     return Json(new
        //     {
        //         data = data,
        //         total = data.Count
        //     });
        // }

        
        // Tour booking profit calculate

        //   public ProfitModel CalculateProfit(int Tourid)
        // {
        //     int income = 0;
        //     int expense = 0;
        //     try
        //     {
        //         using (var incomecmd = new NpgsqlCommand(@"SELECT
        //                 COUNT(b.c_booking_id) AS totalbooking,
        //                 t.c_price AS tourprice FROM 
        //                 t_tour_booking b JOIN 
        //                 t_tours_details t ON 
        //                 b.c_tour_id = t.c_tour_id WHERE 
        //                 b.c_tour_id = @id GROUP BY(t.c_price);", con))
        //         {
        //             incomecmd.Parameters.AddWithValue("@id", Tourid);

        //             con.Open();
        //             using (var reader = incomecmd.ExecuteReader())
        //             {
        //                 if (reader.Read())
        //                 {
        //                     income = Convert.ToInt32(reader["totalbooking"]) * Convert.ToInt32(reader["tourprice"]);
        //                 }
        //             }


        //         }

        //         using (var expensecmd = new NpgsqlCommand(@"SELECT SUM(c_amount) AS totalexpense FROM t_tour_expense WHERE c_tour_id = @id;", con))
        //         {
        //             expensecmd.Parameters.AddWithValue("@id", Tourid);

        //             using (var reader = expensecmd.ExecuteReader())
        //             {
        //                 if (reader.Read())
        //                 {
        //                     expense = Convert.ToInt32(reader["totalexpense"]);
        //                 }
        //             }

        //         }


        //         return new ProfitModel
        //         {
        //             Income = income,
        //             Expense = expense,
        //             Profit = income - expense
        //         };

        //     }
        //     catch (Exception ex)
        //     {
        //         Console.WriteLine("Error in CalculateProfit : " + ex.Message);
        //         return null;
        //     }
        //     finally
        //     {
        //         con.Close();
        //     }
        // }
    }
}