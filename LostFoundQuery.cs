using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace TP
{
    public class LostFoundQuery
    {
        private readonly string connectionString;
        public DataTable dataTable { get; private set; }
        public BindingSource bindingSource { get; private set; }

        public LostFoundQuery()
        {
            connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\Champion\TP\LostFoundDB.mdf;Integrated Security=True";
            dataTable = new DataTable();
            bindingSource = new BindingSource();
        }
        public bool DisplayClaimedItems()
        {
            try
            {
                dataTable.Clear();

                using (SqlConnection sqlConnect = new SqlConnection(connectionString))
                using (SqlCommand sqlCommand = new SqlCommand(
                    @"SELECT 
                        ClaimID,
                        LostID,
                        ClaimantName AS ClaimantName,
                        ClaimDate
                      FROM ClaimedItems",
                    sqlConnect))
                using (SqlDataAdapter sqlAdapter = new SqlDataAdapter(sqlCommand))
                {
                    sqlAdapter.Fill(dataTable);
                    bindingSource.DataSource = dataTable;
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error fetching claimed items: " + ex.Message);
                return false;
            }
        }

        public bool DisplayLostItems()
        {
            try
            {
                dataTable.Clear();

                using (SqlConnection sqlConnect = new SqlConnection(connectionString))
                using (SqlCommand sqlCommand = new SqlCommand(
                    @"SELECT LostID, ItemName, Description, 
                             DateFound, LocationFound, Status 
                      FROM LostItems", sqlConnect))
                using (SqlDataAdapter sqlAdapter = new SqlDataAdapter(sqlCommand))
                {
                    sqlAdapter.Fill(dataTable);
                    bindingSource.DataSource = dataTable;
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error fetching data: " + ex.Message);
                return false;
            }
        }
        public void AddLostItem(string itemName, string description, DateTime dateFound, string location, byte[] photoData)
        {
            try
            {
                using (SqlConnection sqlConnect = new SqlConnection(connectionString))
                using (SqlCommand sqlCommand = new SqlCommand(
                    @"INSERT INTO LostItems 
                      (ItemName, Description, DateFound, LocationFound, Status, Photo) 
                      VALUES 
                      (@ItemName, @Description, @DateFound, @LocationFound, 'Unclaimed', @Photo)",
                    sqlConnect))
                {
                    sqlCommand.Parameters.AddWithValue("@ItemName", itemName);
                    sqlCommand.Parameters.AddWithValue("@Description", description);
                    sqlCommand.Parameters.AddWithValue("@DateFound", dateFound);
                    sqlCommand.Parameters.AddWithValue("@LocationFound", location);
                    sqlCommand.Parameters.AddWithValue("@Photo", photoData);

                    sqlConnect.Open();
                    sqlCommand.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding item: " + ex.Message);
            }
        }

        public bool ClaimLostItem(int lostID, string claimantName, DateTime claimDate)
        {
            try
            {
                using (SqlConnection sqlConnect = new SqlConnection(connectionString))
                {
                    sqlConnect.Open();
                    SqlTransaction transaction = sqlConnect.BeginTransaction();

                    try
                    {
                        SqlCommand insertCmd = new SqlCommand(
                            @"INSERT INTO ClaimedItems 
                              (LostID, ClaimantName, ClaimDate) 
                              VALUES 
                              (@LostID, @ClaimantName, @ClaimDate)",
                            sqlConnect, transaction);

                        insertCmd.Parameters.AddWithValue("@LostID", lostID);
                        insertCmd.Parameters.AddWithValue("@ClaimantName", claimantName);
                        insertCmd.Parameters.AddWithValue("@ClaimDate", claimDate);
                        insertCmd.ExecuteNonQuery();

                        SqlCommand updateCmd = new SqlCommand(
                            @"UPDATE LostItems 
                              SET Status = 'Claimed' 
                              WHERE LostID = @LostID",
                            sqlConnect, transaction);

                        updateCmd.Parameters.AddWithValue("@LostID", lostID);
                        updateCmd.ExecuteNonQuery();

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error claiming item: " + ex.Message);
                return false;
            }
        }

        public byte[] GetPhotoByLostID(int lostId)
        {
            try
            {
                using (SqlConnection sqlConnect = new SqlConnection(connectionString))
                {
                    string query = "SELECT Photo FROM LostItems WHERE LostID = @LostID";

                    using (SqlCommand cmd = new SqlCommand(query, sqlConnect))
                    {
                        cmd.Parameters.AddWithValue("@LostID", lostId);

                        sqlConnect.Open();
                        object result = cmd.ExecuteScalar();

                        return result as byte[];
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading photo: " + ex.Message);
                return null;
            }
        }
    }
}