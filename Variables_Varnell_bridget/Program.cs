using System;

namespace Variables_Varnell_Bridget
{
    class Program
    {


        static void Main(string[] args)
        {
            int favoriteNumber; //Declares an integer to store a favorite numer
            bool isJumping = false, isRunning = false;  //Booleans initialized to false for jumping and running
            float myFloat;// Declared random float variable
            favoriteNumber = 24;//Assigning the favoritenumer to 24
            myFloat = 24.47f;// Assigning myfloat to 24.47
            const double finalGrade = 99.0;//Initializing constant finalGrade to 99

            Console.WriteLine(favoriteNumber);//Prints all variables to console
            Console.WriteLine(isJumping);
            Console.WriteLine(isRunning);
            Console.WriteLine(myFloat);
            Console.WriteLine(finalGrade);

        }
    }
}