using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;


namespace Client_Employee_API
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            string apiBaseUrl = "http://localhost:5032/api/Employee";
            HttpClient client = new HttpClient();
            try
            {
                List<Employee> employees = await client.GetFromJsonAsync<List<Employee>>(apiBaseUrl);
                if (employees != null)
                {
                    Console.WriteLine("List of Employees: ");
                    Console.WriteLine($"{"Id",-3} {"Name",-10} {"Department",-12} {"Mobile No",-12} {"Email"}");
                    foreach (var e in employees)
                    {
                        Console.WriteLine($"{e.Id,-3} {e.Name,-10} {e.Department,-12} {e.MobileNo,-12} {e.Email}");
                    }

                }
                else
                {
                    Console.WriteLine("No records found");
                }
            }
            catch (HttpRequestException e)
            {
                Console.WriteLine("Exception from API:" + e.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

        }
    }
}
