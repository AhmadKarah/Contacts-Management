using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ContactsBuinessLayer;
using CountriesBusinessLayer;

namespace ContactsConsoleApp
{
    internal class Program
    {
        static void TestFindContact(int ID)
        {
            clsContact Contact1 = clsContact.Find(ID);
            if (Contact1 != null)
            {
                Console.WriteLine(Contact1.FirstName + " " + Contact1.LastName);
                Console.WriteLine(Contact1.Email);
                Console.WriteLine(Contact1.Phone);
                Console.WriteLine(Contact1.Address);
                Console.WriteLine(Contact1.DateOfBirth);
                Console.WriteLine(Contact1.CountryID);
                Console.WriteLine(Contact1.ImagePath);
            }
            else
            {
                Console.WriteLine("Contact [" + ID + "] Not found!");
            }
        }
        
        static void TestFindCountryByID(int ID)
        {
            clsCountry Country = clsCountry.Find(ID);
            if (Country != null)
            {
                Console.WriteLine(Country.CountryName);
            }
            else
            {
                Console.WriteLine("Country [" + ID + "] Not found!");
            }
        }

        static void TestFindCountryByName(string CountryName)
        {
            clsCountry Country = clsCountry.FindByName(CountryName);
            if (Country != null)
            {
                Console.WriteLine(Country.CountryID);
            }
            else
            {
                Console.WriteLine("Country [" + CountryName + "] Not found!");
            }
        }

        static void TestAddNewContact()
        {
            clsContact Contact1 = new clsContact();
            Contact1.FirstName = "Ahmad";
            Contact1.LastName = "Karah";
            Contact1.Email = "a@gmail.com";
            Contact1.Phone = "0985";
            Contact1.Address = "Syria";
            Contact1.DateOfBirth = new DateTime(2005, 12, 12);
            Contact1.CountryID = 1;
            Contact1.ImagePath = "";



            if(Contact1.Save())
            {
                Console.WriteLine("Added with ID: " + Contact1.ID);
            }
            else
            {
                Console.WriteLine("Error");
            }
        }

        static void TestAddNewCountry()
        {
            clsCountry Country1 = new clsCountry();
            Country1.CountryName = "syria";
            Country1.Code = "syr";
            Country1.PhoneCode = "963";

            if (Country1.Save())
            {
                Console.WriteLine("Added with ID: " + Country1.CountryID);
            }
            else
            {
                Console.WriteLine("Error");
            }
        }

        static void TestUpdateContact(int ID)
        {
            clsContact Contact1 = clsContact.Find(ID);

            if (Contact1 != null)
            {
                Contact1.FirstName = "Ahmad";
                Contact1.LastName = "Karah";
                Contact1.Email = "a1@gmail.com";
                Contact1.Phone = "0965";
                Contact1.Address = "Damascus";
                Contact1.DateOfBirth = new DateTime(2005, 12, 12);
                Contact1.CountryID = 1;
                Contact1.ImagePath = "";

                if(Contact1.Save())
                {
                    Console.WriteLine("Updated");
                }
                else
                {
                    Console.WriteLine("Error");
                }
            }
        }


        static void TestUpdateCountry(int ID)
        {
            clsCountry Country1 = clsCountry.Find(ID);

            if (Country1 != null)
            {
                Country1.CountryName = "BLABLA";
                Country1.Code = "BLA";
                Country1.PhoneCode = "123";

                if (Country1.Save())
                {
                    Console.WriteLine("Updated");
                }
                else
                {
                    Console.WriteLine("Error");
                }
            }
        }


        static void TestDeleteContact(int ID)
        {
            if (clsContact.IsContactExist(ID))
            {
                if (clsContact.DeleteContact(ID))
                {
                    Console.WriteLine("Deleted");
                }
                else
                {
                    Console.WriteLine("Error");
                }
            }
            else
            {
                Console.WriteLine("Not Found");
            }
        }

        static void TestDeleteCountry(int ID)
        {
            if (clsCountry.isCountryExistByID(ID))
            {
                if (clsCountry.DeleteCountry(ID))
                {
                    Console.WriteLine("Deleted");
                }
                else
                {
                    Console.WriteLine("Error");
                }
            }
            else
            {
                Console.WriteLine("Not Found");
            }
        }

        static void ListContacts()
        {
            DataTable dataTable = clsContact.GetAllContacts();

            Console.WriteLine("Contacts Data:");

            foreach (DataRow row in dataTable.Rows)
            {
                Console.WriteLine($"{row["ContactID"]}. {row["FirstName"]} {row["LastName"]}");
            }
        }

        static void ListCountries()
        {
            DataTable dataTable = clsCountry.GetAllCountries();

            Console.WriteLine("Countries Data:");

            foreach (DataRow row in dataTable.Rows)
            {
                Console.WriteLine($"{row["CountryID"]}. {row["CountryName"]}, {row["Code"]}, {row["PhoneCode"]}");
            }
        }

        static void TestIsContactExist(int ID)
        {
            if (clsContact.IsContactExist(ID))
            {
                Console.WriteLine("Exist");
            }
            else
            {
                Console.WriteLine("Not Found"); 
            }
        }

        static void TestIsCountryExistByID(int ID)
        {
            if (clsCountry.isCountryExistByID(ID))
            {
                Console.WriteLine("Exist");
            }
            else
            {
                Console.WriteLine("Not Found");
            }
        }

        static void TestIsCountryExistByName(string CountryName)
        {
            if (clsCountry.isCountryExistByName(CountryName))
            {
                Console.WriteLine("Exist");
            }
            else
            {
                Console.WriteLine("Not Found");
            }
        }

        static void Main(string[] args)
        {
            ListCountries();
        }
    }
}
