// See https://aka.ms/new-console-template for more information

using System;

class Program
{
    static void Main(string[] args)
    {

        FitnessTracker baseTracker = new FitnessTracker("John's Tracker");

        baseTracker.AddUser("John");
        baseTracker.AddUser("Alice");
        baseTracker.AddUser("Bob");
        baseTracker.AddUser("Charlie");

        Console.WriteLine();

        baseTracker.TrackSteps(10000);
        baseTracker.TrackSteps(5000);
        baseTracker.TrackSteps(-100);
        baseTracker.TrackSteps(60000);

        Console.WriteLine();

        baseTracker.PrintInfo();

       

        FitTrackPro proTracker = new FitTrackPro("Sarah's Pro Tracker");

        proTracker.AddUser("Sarah");
        proTracker.AddUser("Mike");
        proTracker.AddUser("Emma");
        proTracker.AddUser("David");
        proTracker.AddUser("Lisa");
        proTracker.AddUser("Tom");

        Console.WriteLine();

        proTracker.TrackSteps(75000);
        proTracker.TrackSteps(20000);
        proTracker.TrackSteps(150000);

        Console.WriteLine();

        proTracker.PrintInfo();

        

        Running morningRun = new Running("Morning Run", 30);
        Cycling eveningRide = new Cycling("Evening Ride", 45);

        Activity activity1 = morningRun;
        Activity activity2 = eveningRide;

        activity1.CalculateCalories();
        activity2.CalculateCalories();

       //Bonus

        proTracker.SetCurrentActivity(morningRun);
        proTracker.PrintInfo();

        Console.WriteLine();

        proTracker.DeleteUser("Mike");
        proTracker.DeleteUser("NonExistent");

        Console.WriteLine();
        proTracker.PrintInfo();


        Running sprint = new Running("Sprint Training", 15);
        Cycling mountainBike = new Cycling("Mountain Trail", 60);

        sprint.CalculateCalories();
        mountainBike.CalculateCalories();

        proTracker.SetCurrentActivity(mountainBike);
        Console.WriteLine();
        proTracker.PrintInfo();

        

        Activity[] activities = new Activity[3];
        activities[0] = new Running("Evening Jog", 20);
        activities[1] = new Cycling("City Ride", 30);
        activities[2] = new Running("Hill Climb", 40);

        foreach (Activity act in activities)
        {
            act.CalculateCalories();
        }

        Console.WriteLine("\n=== Test Completed ===");
    }
}