using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using WaiteringSystem.Business;
using WaiteringSystem.Properties;
using System.Data;
using System.Security.Cryptography.X509Certificates;
using System.Windows.Forms;
using System.Drawing.Text;



namespace WaiteringSystem.Data
{
    public class DB
    {
        private string strConn = Settings.Default.EmployeeDatabaseConnectionString;
        private SqlConnection cnMain;
        private DataSet dsMain;
        private SqlDataAdapter daMain;


        public DB()
        {
            try { 
                cnMain = new SqlConnection(strConn);
                cnMain.Open();
                dsMain = new DataSet();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error connecting to database: " + ex.Message);
                throw;
            }
           
          

            
            
            
        }

        public void  FillDataset(string aSQLstring , string aTable)
        {
            try
            {
                daMain = new SqlDataAdapter(aSQLstring, cnMain);
                cnMain.Open();  // Open the connection before filling the dataset
                dsMain.Clear(); // Clear the dataset before filling it
                daMain.Fill(dsMain, aTable);
                cnMain.Close(); // Close the connection after filling the dataset
            }
            catch (Exception erroObj)
            {
                MessageBox.Show(erroObj.Message + " " + erroObj.StackTrace);

            }
        }


        public void UpdateDataSource( string sqLocal,string table)
        {
            bool success = false;
            try
            {
                cnMain.Open();// Ensure the connection is open
               daMain.Update(dsMain, table); // Update the dataset to the database
                cnMain.Close();
                FillDataset(sqLocal, table); // Refresh the dataset after update
                success = true;

            }
            catch (Exception erroObj)
            {
                MessageBox.Show(erroObj.Message + " " + erroObj.StackTrace);
                success = false;
            }
            finally
            {
                if (success)
                {
                    MessageBox.Show("Update successful!");
                }
                else
                {
                    MessageBox.Show("Update failed.");

                }
            }
        }


    }
}
