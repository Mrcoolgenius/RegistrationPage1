using RegistrationPage1.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace RegistrationPage1.Controllers
{
    public class AuthController : Controller
    {
        public string connString = ConfigurationManager.ConnectionStrings["LoginDBConnection"].ConnectionString;



        // GET: Auth
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Register(RegistrationData user)
        {
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(connString))
                    {
                        con.Open();


                        //string checkQuery = "SELECT COUNT(1) FROM userinfo WHERE email = @Email";
                        //using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                        //{
                        //    checkCmd.Parameters.AddWithValue("@Email", Email);
                        //    int exists = Convert.ToInt32(checkCmd.ExecuteScalar());
                        //    if (exists > 0)
                        //    {
                        //        ViewBag.Message = "Email already registered.";
                        //        return View();
                        //    }
                        //}

                        string insertQuery = "INSERT INTO users (name, email, CreatePassword, ConfirmPassword) VALUES (@Name, @Email, @CreatePassword, @ConfirmPassword)";
                        using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                        {
                            cmd.Parameters.AddWithValue("@Name", user.name);
                            cmd.Parameters.AddWithValue("@Email", user.email);
                            cmd.Parameters.AddWithValue("@CreatePassword", user.CreatePassword);
                            cmd.Parameters.AddWithValue("@ConfirmPassword", user.ConfirmPassword);

                            int rows = cmd.ExecuteNonQuery();

                            if (rows > 0)
                            {
                                //TempData["Success"] = "Registration successful. You can now log in.";
                                //return RedirectToAction("/Login");

                                return Json(new { message = "useer registered successfully" });
                            }
                            else
                            {
                                //ViewBag.Message = "Registration failed, try again.";

                                //return View();

                                return Json(new { message = "useer registration failed" });

                            }
                        }
                    }
                }
                catch (Exception ex)
                {

                    ViewBag.Message = "Error: " + ex.Message;
                    return View();
                }
            

            }

        }
        public ActionResult Login() 
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string Email, string Password)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connString))
                {
                    con.Open();

                    string query = "SELECT * FROM user WHERE Email=@eEmail AND Password =@Password";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Email", Email);
                        cmd.Parameters.AddWithValue("@Password", Password);

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            //TempData["Success"] = "Registration successful. You can now log in.";
                            //return RedirectToAction("/Login");

                            return Json(new { message = "user logged successfully" });
                        }
                        else
                        {
                            //ViewBag.Message = "Registration failed, try again.";

                            //return View();

                            return Json(new { message = "useer logged failed" });

                        }
                    }
                }
            }
            catch (Exception ex)
            {

                ViewBag.Message = "Error: " + ex.Message;
                return View();
            }
        }
    }
}