using MySql.Data.MySqlClient;
using Payot_Week08_Work09.Interfaces;
using Payot_Week08_Work09.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Payot_Week08_Work09.DBContext
{
    public class MySQLEmployeeContext : IEmployeeManager
    {
        public Employee GetById(int id)
        {
            throw new NotImplementedException();
        }

        public List<Employee> GetEmployeeList()
        {
            throw new NotImplementedException();
        }

        private string _conStr = 
            Helpers.MySQLHelpers.GetConnectionString();
        public void Save(Employee e)
        {

            using (MySqlConnection conn = new MySqlConnection(_conStr))
            {
                string sqlQry = "INSERT INTO " +
                                "tblemployee (Lname, Mname, Fname," +
                                "Gender, Address, Bday)" + "VALUES" +
                                "(@Lname, @Mname, @Fname, @Gender, @Address, @Bday)";

                using (MySqlCommand cmd = new MySqlCommand(sqlQry, conn))
                {
                    cmd.Parameters.AddWithValue("@Lname", e.Lastname);
                    cmd.Parameters.AddWithValue("@Mname", e.Middlename);
                    cmd.Parameters.AddWithValue("@Fname", e.Firstname);
                    cmd.Parameters.AddWithValue("@Gender", e.Gender);
                    cmd.Parameters.AddWithValue("@Address", e.Address);
                    cmd.Parameters.AddWithValue("@Bday", e.Birthdate);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Employee Added.", "New Employee",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    conn.Close();
                }
            }

        } 
    }
}