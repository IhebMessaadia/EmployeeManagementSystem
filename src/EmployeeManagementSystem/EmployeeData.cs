using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace EmployeeManagementSystem
{
    public class EmployeeData
    {
        

        public int ID { get; set; } // 0
        public string EmployeeID { get; set; } // 1 
        public string Name { get; set; } // 2
        public string Gender { get; set; } // 3
        public string Contact { get; set; } // 4
        public string Position { get; set; } // 5
        public string Image { get; set; }  // 6
        public decimal Salary { get; set; } // 7
        public string Status { get; set; } // 8



        SqlConnection connect = new SqlConnection(
    @"Server=localhost\MSSQLSERVER01;Database=EmployeeDB;Trusted_Connection=True;TrustServerCertificate=True");


        public List<EmployeeData> employeeListData()
        {
            List<EmployeeData> listData = new List<EmployeeData>();

            string selectData = "SELECT * FROM employees WHERE delete_date IS NULL";

            using (SqlCommand cmd = new SqlCommand(selectData, connect))
            {
                if (connect.State == ConnectionState.Closed)
                    connect.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    EmployeeData employee = new EmployeeData();

                    // نصوص عادية
                    employee.EmployeeID = reader["employee_id"].ToString();
                    employee.Name = reader["full_name"].ToString();
                    employee.Gender = reader["gender"].ToString();
                    employee.Contact = reader["contact_number"].ToString();
                    employee.Position = reader["position"].ToString();
                    employee.Image = reader["image"].ToString();
                    employee.Status = reader["status"].ToString();

                    // الراتب من نوع DECIMAL في SQL
                    employee.Salary = reader["salary"] != DBNull.Value
                        ? Convert.ToDecimal(reader["salary"])
                        : 0m;

                    // لو عندك خاصية ID في EmployeeData
                    if (reader["id"] != DBNull.Value)
                        employee.ID = Convert.ToInt32(reader["id"]);

                    listData.Add(employee);
                }

                reader.Close();
                connect.Close();
            }

            return listData;
        }


        public List<EmployeeData> salaryEmployeeListData()
        {
            List<EmployeeData> listData = new List<EmployeeData>();

            if (connect.State != ConnectionState.Open)
            {
                try
                {
                    connect.Open();

                    string selectData = "SELECT * FROM employees WHERE delete_date IS NULL";

                    using(SqlCommand cmd = new SqlCommand(selectData, connect))
                    {
                        SqlDataReader reader = cmd.ExecuteReader();
                        while (reader.Read())
                        {
                            EmployeeData employeeData = new EmployeeData();
                            employeeData.EmployeeID = reader["employee_id"].ToString();
                            employeeData.Name = reader["full_name"].ToString();
                            employeeData.Position = reader["position"].ToString();
                            employeeData.Salary = (int)reader["salary"];

                            listData.Add(employeeData);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error:{ex}", "Error Message"
                        , MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    connect.Close();
                }
            }
            return listData;
        }
    }
}
