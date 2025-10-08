using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace HttpClient_Assignment2
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            string apiBaseUrl = "http://localhost:5041/api/Employee";
            HttpClient client = new HttpClient();   
            try
            {
                List<Employee> employees = await client.GetFromJsonAsync<List<Employee>>(apiBaseUrl);
                foreach (Employee employee in employees)
                {
                    Console.WriteLine(employee.Id);
                    Console.WriteLine(employee.Name);
                    Console.WriteLine(employee.Department);
                    Console.WriteLine(employee.MobileNumber);
                    Console.WriteLine(employee.Email);
                    Console.WriteLine("----------------------------------------------------------");

                }
            }
            catch(Exception ex) 
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
