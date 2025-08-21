using System.Data;
using System.Data.Common;
using System.Data.SqlClient;

class DataAccess
{
    DbConnection? conn = null;

    public DataAccess()
    {
        //// Way 1
        ///

        // SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder();
        // 
        // builder.DataSource = "<your_server.database.windows.net>"; // Server Name
        // builder.UserID = "<your_username>";
        // builder.Password = "<your_password>";
        // builder.InitialCatalog = "<your_database>"; // Database name
        // 
        // var connectionString = builder.ConnectionString;

        //// Way 2 -> FrameWork versiyasinda
        // var connectionString = ConfigurationManager.ConnectionStrings["MyConnString"].ConnectionString;


        // Way 3
        // var connectionString = "Data Source=STHQ0118-01;Initial Catalog=Library;User ID=admin;Password=********;Connect Timeout=30;";
        conn = new SqlConnection("Data Source=STHQ0118-01;Initial Catalog=Library;User ID=admin;Password=admin;Connect Timeout=30;");

    }


    public void InsertQuery()
    {
        try
        {
            conn?.Open();

            string insertString = "INSERT INTO Authors(Id, FirstName, LastName) VALUES(16, 'Burhan', 'Orucov')";

            using SqlCommand cmd = new SqlCommand(insertString, (SqlConnection)conn);

            // 1) ExecuteReader() seçilmiş sorğuları emal etmək üçün nəzərdə tutulub və
            // bu sorğuların icra nəticələrini SqlDataReader obyektinə qaytarır.

            // 2) ExecuteNonQuery() sorğuları daxil etmək, yeniləmək və silmək üçün nəzərdə tutulub. Yeni sorgudan netice gozlemirsen

            // 3) ExecuteScalar() yalnız bir ümumi dəyəri qaytaran sorğuları yerinə yetirmək üçün nəzərdə tutulmuşdur.
            cmd.ExecuteNonQuery();


            Console.WriteLine("\nDone. Press enter.");
            Console.ReadKey();

        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }
        finally
        {
            conn?.Close();
        }
    }

    // Select 1
    public void SelectQuery()
    {
        SqlDataReader? reader = null;

        try
        {
            conn?.Open();

            using SqlCommand cmd = new SqlCommand("SELECT * FROM Authors", (SqlConnection)conn);
            reader = cmd.ExecuteReader();


            while (reader.Read())
            {
                Console.WriteLine(reader[0] + "  " + reader[1] + "  " + reader[2]);
                //Console.WriteLine(reader["Id"] + "  " + reader["FirstName"] + "  " + reader["LastName"]);
            }


            Console.WriteLine("\nDone. Press enter.");
            Console.ReadLine();

        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }
        finally
        {
            conn?.Close();
            reader?.Close();
        }
    }

    // 1ci data itir
    public void ReadData()
    {
        SqlDataReader? reader = null;


        try
        {
            conn?.Open();

            using SqlCommand cmd = new SqlCommand("SELECT * FROM Authors", (SqlConnection)conn);
            reader = cmd.ExecuteReader();

            int line = 0;

            if (reader.Read())
            {
                // Columnlarin adini cixartmaq isteyiremse
                for (int i = 0; i < reader.FieldCount; i++)
                    Console.Write(reader.GetName(i) + "  ");

                Console.WriteLine();


                while (reader.Read())
                {
                    line++;

                    for (int i = 0; i < reader.FieldCount; i++)
                        Console.Write(reader[i] + "  ");

                    Console.WriteLine();
                }
            }



            Console.WriteLine("\nHandled records: " + line.ToString());
            Console.WriteLine("\nDone. Press enter.");
            Console.ReadLine();

        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }
        finally
        {
            conn?.Close();
            reader?.Close();
        }

    }


    // Select 3
    // Batch processing of queries
    public void MultiQueries()
    {
        SqlDataReader? reader = null;

        try
        {
            conn?.Open();

            using SqlCommand cmd = new SqlCommand("SELECT * FROM Authors; SELECT * FROM Books", (SqlConnection)conn);
            reader = cmd.ExecuteReader();


            int line = 0;

            do
            {
                while (reader.Read())
                {
                    if (line == 0)
                    {
                        for (int i = 0; i < reader.FieldCount; i++)
                            Console.Write(reader.GetName(i) + "  ");
                        Console.WriteLine();
                    }

                    line++;


                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        Console.Write(reader[i] + "   ");
                    }
                    Console.WriteLine();


                }


                Console.WriteLine("\nHandled records: " + line.ToString());
                line = 0;
            } while (reader.NextResult()); // Noveti table varsa true qaytarir

        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }
        finally
        {
            conn?.Close();
            reader?.Close();
        }


        Console.WriteLine("\nDone. Press enter.");
        Console.ReadLine();
    }


    // Parameterized queries in DbCommand
    public void ParameterizedQueries()
    {
        SqlDataReader? reader = null;

        try
        {
            conn?.Open();

            // Sql Injection --> w3school-dan baxa bilersiz

            // Example 1
            //var firstname = "Kamran";
            //var badFirstname = "Kamran; drop table users;";
            //using SqlCommand cmd = new SqlCommand($"SELECT * FROM Authors WHERE FirstName={firstname}", (SqlConnection)conn);


            //// Gonderilecek command-i @ ile yaziriq
            using SqlCommand cmd = new SqlCommand("SELECT * FROM Authors WHERE FirstName=@p1", (SqlConnection)conn);




            //// way 1
            // SqlParameter param1 = new SqlParameter();
            // param1.ParameterName = "@p1";
            // param1.SqlDbType = SqlDbType.NVarChar;
            // param1.Value = "Kamran";
            // cmd.Parameters.Add(param1);



            //// way 2
            // cmd.Parameters.Add("@p1", SqlDbType.NVarChar).Value = "Kamran";



            //// way 3
            cmd.Parameters.AddWithValue("@p1", "Kamran");

            reader = cmd.ExecuteReader();


            while (reader.Read())
            {
                Console.WriteLine(reader[0] + " " + reader[1] + " " + reader[2]);
            }

        }
        finally
        {
            conn?.Close();
            reader?.Close();
        }
    }

    // Stored procedures in DbCommand
    public void ExecStoredProcedure()
    {
        try
        {
            conn?.Open();

            using SqlCommand cmd = new SqlCommand("usp_getBooksNumber", (SqlConnection)conn);
            cmd.CommandType = CommandType.StoredProcedure;




            SqlParameter inputParam = new SqlParameter("@AuthorId", SqlDbType.Int);
            inputParam.Value = 5;
            cmd.Parameters.Add(inputParam);



            SqlParameter outputParam = new SqlParameter("@BookCount", SqlDbType.Int);
            outputParam.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(outputParam);


            cmd.ExecuteNonQuery();


            Console.WriteLine(cmd.Parameters["@BookCount"].Value);

        }
        finally
        {
            conn?.Close();
        }
    }

}

// -------------------------------------------------------------------------------

//


class Program
{
    static void Main(string[] args)
    {
        var app = new DataAccess();
        // app.InsertQuery();
        // app.SelectQuery();
        // app.ReadData();
        // app.MultiQueries();
        // app.ParameterizedQueries();

        app.ExecStoredProcedure();


    }
}