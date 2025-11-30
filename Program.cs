using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Authentication
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //A program is to be written to authenticate a username and password entered by the box user.
            //Figure 9 shows the only two pairs of valid usernames and passwords.
            //Figure 9
            //Username Password
            //Yusuf5 33kk
            //Mary80 af5r
            //Write a C# program to authenticate a username and password.
            //The program should:
            //  • get the user to enter a username
            //  • get the user to enter a password
            //  • display the message Access denied if the username and password pair entered is not valid
            //  • display the message Access granted if the username and password pair entered is valid
            //  • repeat until a valid username and password pair is entered.
            //You should use meaningful variable name(s) and C# syntax in your answer.
            //The answer grid below contains vertical lines to help you indent your code accurately.

            string username = "";
            string password = "";
            bool access = false;
            while (access == false)
            {
                Console.WriteLine("Enter a username");
                username = Console.ReadLine();
                Console.WriteLine("Enter a password");
                password = Console.ReadLine();
                if ((username == "Mary80" && password == "af5r") || (username == "Yusuf5" && password == "33kk"))
                {
                    access = true;
                    Console.WriteLine("Access granted");
                }
                else
                {
                    Console.WriteLine("Access Denied");
                }
            }
            
            
        }
    }
}
