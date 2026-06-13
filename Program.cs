// Task 1

// Console.Write("Enter your firstname: ");
// string firstname = Console.ReadLine();
// Console.Write("Enter your lastname: ");
// string lastname = Console.ReadLine();
// Console.Write("Enter your age: ");
// int age = Convert.ToInt32(Console.ReadLine());
// Console.Write("Enter your adress: ");
// string adress = Console.ReadLine();

// var n = new Person()
// {
//   FIrstName = firstname,
//   LastName = lastname,
//   Age = age,
//   Adress = adress  
// };

// System.Console.WriteLine(n.Getfullname());
// System.Console.WriteLine(n.Getbirthyear());

// class Person
// {
//     public string FIrstName;
//     public string LastName;
//     public int Age;
//     public string Adress;

//     public string Getfullname()
//     {
//         return $"My name is {FIrstName} {LastName}";
//     }
//     public string Getbirthyear()
//     {
//         return $"My birth year is {Age}";
//     } 
// }

// Task 2

// using System.Globalization;
// Console.Write("withd: ");
// int w = Convert.ToInt32(Console.ReadLine());
// Console.Write("height: ");
// int h = Convert.ToInt32(Console.ReadLine());

// var n = new Rectangle()
// {
//   width = w,
//   height = h  
// };

// System.Console.WriteLine(n.GetArea());

// class Rectangle
// {
//     public int width;
//     public int height;
//     public string GetArea()
//     {
//         return $"Area = {width*height}";
//     }
// }

// Task 3

// Console.Write("+Name: ");
// string name = Console.ReadLine();
// Console.Write("+Gradelevel: ");
// int gradelevel = Convert.ToInt32(Console.ReadLine());
// Console.Write("+TestScores: ");
// int[] scoress = new int[3];
// for(int i = 0 ; i<3 ; i++)
// {
//     scoress[i] = Convert.ToInt32(Console.ReadLine());
// }

// var m = new Student()
// {
//   Name = name,
//   Gradelevel = gradelevel,
//   Scores = scoress
// };

// System.Console.WriteLine(m.GetAverage());

// class  Student
// {
//     public string Name;
//     public int Gradelevel;
//     public int[] Scores;
//     public double GetAverage()
//     {
//         double sum = 0;
//         int cnt = 0;
//         foreach(var n in Scores)
//         {
//             sum += n;
//             cnt++;
//         }
//         double avarage = sum/cnt; 
//         return avarage;
//     }
// }

// Task 4

// Console.Write("Mark: ");
// string make = Console.ReadLine();
// Console.Write("Model: ");
// string model = Console.ReadLine();
// Console.Write("Year: ");
// int year = Convert.ToInt32(Console.ReadLine());
// Console.Write("Mileage: ");
// double mileage = Convert.ToDouble(Console.ReadLine());
// Console.Write("Fuel: ");
// double fuel = Convert.ToDouble(Console.ReadLine());

// var n = new Car()
// {
//   Make = make,
//   Model = model,
//   Year = year,
//   Mileage = mileage,
//   Fuel = fuel  
// };
// class Car
// {
//     public string Make;
//     public string Model;
//     public int Year;
//     public double Mileage;
//     public double Fuel;

//     public void Drive(double miles)
//     {
//         Mileage+=miles;
//     }   
//     public void Addfuel(double gallons)
//     {
//       Fuel+=gallons;  
//     }
// }
