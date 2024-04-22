using DatabaseCommunication.Interfaces;
using DatabaseCommunication.Methods;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;

namespace DatabaseCommunication.Controllers //use server=ls-4d948f657b2b098eb64f63fbe0a0a866cde68d7c.csozwguafcz0.eu-central-1.rds.amazonaws.com;uid=dbmasteruser;pwd=Ogiorgouleinaimiapapia;database=mydb
{


    //or use :
    //string username = "dbmasteruser";
    //string password = "Ogiorgouleinaimiapapia";
    //string hostname = "ls-4d948f657b2b098eb64f63fbe0a0a866cde68d7c.csozwguafcz0.eu-central-1.rds.amazonaws.com";
    //string port = "3306";
    //string name1 = "dbmaster";
    [ApiController]
    [Route("/openConnectionManually")]
    public class OpenConnectionManually : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> ConnectManually(string username, string password, string hostname, string port)
        {
            try
            {
                IDatabaseConnectService newConnection = new DatabaseConnectService(username, password, hostname, port);
                await newConnection.OpenConnection();
                return Ok(true);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(false);
            }
        }
    }


    [ApiController]
    [Route("/openConnection")]
    public class OpenConnection : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> OpenConnectionWithString(string connectionString)
        {
            try
            {
                DatabaseConnectService connectService = new DatabaseConnectService(connectionString);
                MySqlConnection newConnection = await connectService.OpenConnection();
                if (newConnection != null)
                {

                    string sqlQuery = "SELECT * from user";

                    // Create a MySqlCommand object with the query and connection
                    using (MySqlCommand command = new MySqlCommand(sqlQuery, newConnection))
                    {
                        // Execute the command and obtain a data reader
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            // Check if the reader has rows
                            if (reader.HasRows)
                            {
                                Console.WriteLine("not empty db.user");
                            }
                            else
                            {
                                Console.WriteLine("Attention Empty User");
                            }

                            return Ok(JsonConvert.SerializeObject(newConnection));
                        }
                    }
                }
                else
                {

                    return BadRequest("failed opening connection, check connection params");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex.Message.ToString());
            }
        }
    }

   

}