using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



public class FitnessTracker
{
    public string DeviceName { get; set; }
    public int BatteryLife { get; set; }
    public int TotalSteps { get; set; }
    public string[] Users { get; protected set; }
    protected int MaxUsers { get; set; }
    protected int MaxSteps { get; set; }
    public Activity CurrentActivity { get; private set; }
    private int userCount;

    public FitnessTracker(string deviceName)
    {
        DeviceName = deviceName;
        BatteryLife = 24;
        TotalSteps = 0;
        MaxUsers = 3;
        MaxSteps = 50000;
        Users = new string[MaxUsers];
        CurrentActivity = null;
        userCount = 0;
    }

    public virtual void TrackSteps(int steps)
    {
        if (steps >= 1 && steps <= MaxSteps)
        {
            TotalSteps += steps;
            Console.WriteLine($"Tracked {steps} steps. Total steps: {TotalSteps}.");
        }
        else
        {
            Console.WriteLine($"Invalid number of steps. Please enter a value between 1 and {MaxSteps}.");
        }
    }

    public void AddUser(string userName)
    {
        if (userCount >= MaxUsers)
        {
            Console.WriteLine($"Cannot add more users. The limit of {MaxUsers} users has been reached.");
        }
        else
        {
            Users[userCount] = userName;
            userCount++;
            Console.WriteLine($"User {userName} has been added.");
        }
    }

    public void DeleteUser(string userName)
    {
        int index = -1;
        for (int i = 0; i < userCount; i++)
        {
            if (Users[i] == userName)
            {
                index = i;
                break;
            }
        }

        if (index != -1)
        {
            for (int i = index; i < userCount - 1; i++)
            {
                Users[i] = Users[i + 1];
            }
            Users[userCount - 1] = null;
            userCount--;
            Console.WriteLine($"User {userName} has been deleted.");
        }
        else
        {
            Console.WriteLine("User not found. No user was deleted.");
        }
    }

    public void SetCurrentActivity(Activity activity)
    {
        CurrentActivity = activity;
    }

    protected int GetUserCount()
    {
        return userCount;
    }

    public virtual void PrintInfo()
    {
        string activityInfo = CurrentActivity != null
            ? $", current activity: {CurrentActivity.ActivityName}"
            : "";

        Console.WriteLine($"FitTrack Pro is called '{DeviceName}', it has {BatteryLife} hours of battery life, {TotalSteps} total steps, and {GetUserCount()} users{activityInfo}.");
    }
}

public class FitTrackPro : FitnessTracker
{
    public FitTrackPro(string deviceName) : base(deviceName)
    {
        BatteryLife = 48;
        MaxUsers = 5;
        MaxSteps = 100000;
        Users = new string[MaxUsers];
    }

    public override void TrackSteps(int steps)
    {
        if (steps >= 1 && steps <= MaxSteps)
        {
            TotalSteps += steps;
            Console.WriteLine($"Tracked {steps} steps. Total steps: {TotalSteps}.");
        }
        else
        {
            Console.WriteLine($"Invalid number of steps. Please enter a value between 1 and {MaxSteps}.");
        }
    }
}

public abstract class Activity
{
    public string ActivityName { get; set; }
    public int Duration { get; set; }
    public int CaloriesBurned { get; protected set; }

    public Activity(string activityName, int duration)
    {
        ActivityName = activityName;
        Duration = duration;
        CaloriesBurned = 0;
    }

    public abstract void CalculateCalories();
}

public class Running : Activity
{
    private const int CaloriesPerMinute = 10;

    public Running(string activityName, int duration) : base(activityName, duration)
    {
    }

    public override void CalculateCalories()
    {
        CaloriesBurned = Duration * CaloriesPerMinute;
        Console.WriteLine($"Running '{ActivityName}' burned {CaloriesBurned} calories in {Duration} minutes.");
    }
}

public class Cycling : Activity
{
    private const int CaloriesPerMinute = 8;

    public Cycling(string activityName, int duration) : base(activityName, duration)
    {
    }

    public override void CalculateCalories()
    {
        CaloriesBurned = Duration * CaloriesPerMinute;
        Console.WriteLine($"Cycling '{ActivityName}' burned {CaloriesBurned} calories in {Duration} minutes.");
    }
}


