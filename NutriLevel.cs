using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace NutriLevel
{

    class InvalidInputException : ApplicationException
    {
        public InvalidInputException(string message) : base(message) { }
    }


    class FoodNotFoundException : ApplicationException
    {
        public string Searched;

        public FoodNotFoundException(string word) : base("No food found for \"" + word + "\".")
        {
            Searched = word;
        }
    }

    interface IReportable
    {
        void ShowReport();
    }


    abstract class Person
    {
        private string name;
        private int age;
        private string sex;
        private double height;
        private double weight;

        public string Name
        {
            get { return name; }
            set
            {
                if (value == null || value.Length == 0)
                    throw new InvalidInputException("Name cannot be empty.");
                name = value;
            }
        }

        public int Age
        {
            get { return age; }
            set
            {
                if (value < 18 || value > 100)
                    throw new InvalidInputException("Age must be 18 to 100.");
                age = value;
            }
        }

        public string Sex
        {
            get { return sex; }
            set
            {
                string s = value;
                if (s == "m") s = "M";
                if (s == "f") s = "F";
                if (s != "M" && s != "F")
                    throw new InvalidInputException("Sex must be M or F.");
                sex = s;
            }
        }

        public double Height
        {
            get { return height; }
            set
            {
                if (value < 120 || value > 250)
                    throw new InvalidInputException("Height must be 120 to 250 cm.");
                height = value;
            }
        }

        public double Weight
        {
            get { return weight; }
            set
            {
                if (value < 30 || value > 300)
                    throw new InvalidInputException("Weight must be 30 to 300 kg.");
                weight = value;
            }
        }

        public Person(string name, int age, string sex, double height, double weight)
        {
            Name = name;
            Age = age;
            Sex = sex;
            Height = height;
            Weight = weight;
        }

        public abstract double CalculateMaintenance();

        public virtual void ShowInfo()
        {
            Console.WriteLine("Name: " + Name + " | Age: " + Age + " | Sex: " + Sex);
            Console.WriteLine("Height: {0} cm | Weight: {1:F1} kg", Height, Weight);
        }
    }


    class Feedback
    {
        public string UserName;
        public int Rating;
        public string Comment;

        public Feedback(string userName, int rating, string comment)
        {
            UserName = userName;
            Rating = rating;
            Comment = comment;
        }
    }


    class AppStats
    {
        public static Feedback[] Feedbacks = new Feedback[100];
        public static int FeedbackCount = 0;
        public static int UsersServed = 0;
        public static int UsersBlocked = 0;

        public static string FeedbackFile = "feedback.txt";
        public static string MissingFile = "missing_foods.txt";
        public static string UserFile = "users.txt";


        static string LastUpdate(string[] p)
        {
            if (p.Length < 13) return "-";
            string[] part = p[p.Length - 1].Split('@');
            string[] formats = { "yyyy-MM-dd", "yyyy-MM-dd HH:mm:ss" };
            DateTime t;
            if (part.Length == 2 && DateTime.TryParseExact(part[1].Trim(), formats,
                CultureInfo.InvariantCulture, DateTimeStyles.None, out t))
                return t.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            return "-";
        }

        public static void ShowUsers()
        {
            Console.WriteLine();
            Console.WriteLine("========== SAVED USERS (" + UserFile + ") ==========");
            if (!File.Exists(UserFile))
            {
                Console.WriteLine("No users saved yet.");
                return;
            }
            try
            {
                using (StreamReader reader = File.OpenText(UserFile))
                {
                    string line;
                    int n = 0;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] p = line.Split('|');
                        if (p.Length != 9 && p.Length < 13) continue;
                        if (n == 0)
                        {
                            UserLine();
                            Console.WriteLine("| {0,-3} | {1,-14} | {2,-3} | {3,-3} | {4,6} | {5,6} | {6,-15} | {7,-6} | {8,6} | {9,-7} | {10,-12} |",
                                "#", "Name", "Age", "Sex", "Height", "Weight", "BMI category", "Goal", "Target", "Status", "Last updated");
                            UserLine();
                        }
                        n++;
                        Console.WriteLine("| {0,-3} | {1,-14} | {2,-3} | {3,-3} | {4,6} | {5,6} | {6,-15} | {7,-6} | {8,6} | {9,-7} | {10,-12} |",
                            n, p[0], p[1], p[2], p[3], p[4], p[5], p[6], p[7], p[8].Trim(), LastUpdate(p));
                    }
                    if (n == 0) Console.WriteLine("No users saved yet.");
                    else UserLine();
                }
            }
            catch (IOException)
            {
                Console.WriteLine("Could not read the users file.");
            }
        }

        static void UserLine()
        {
            Console.WriteLine("+-----+----------------+-----+-----+--------+--------+-----------------+--------+--------+---------+--------------+");
        }

        public static void Save(Feedback f)
        {
            string c = f.Comment == null ? "" : f.Comment.Replace("|", " ");
            try
            {
                using (StreamWriter writer = File.AppendText(FeedbackFile))
                {
                    writer.WriteLine(f.UserName.Replace("|", " ") + "|" + f.Rating + "|" + c);
                }
            }
            catch (IOException)
            {
                Console.WriteLine("Could not save your feedback to the file.");
            }
        }

        public static void Load()
        {
            if (!File.Exists(FeedbackFile)) return;
            try
            {
                using (StreamReader reader = File.OpenText(FeedbackFile))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] p = line.Split('|');
                        int r;
                        if (p.Length == 3 && int.TryParse(p[1], out r) && FeedbackCount < Feedbacks.Length)
                        {
                            Feedbacks[FeedbackCount] = new Feedback(p[0], r, p[2]);
                            FeedbackCount++;
                        }
                    }
                }
            }
            catch (IOException)
            {
                Console.WriteLine("Could not read the feedback file.");
            }
        }


        public static void LogMissing(string word)
        {
            try
            {
                using (StreamWriter writer = File.AppendText(MissingFile))
                {
                    writer.WriteLine(word.Replace("|", " "));
                }
            }
            catch (IOException)
            {

            }
        }

        public static void ShowMissing()
        {
            Console.WriteLine("----- Foods users searched but we do not have yet -----");
            if (!File.Exists(MissingFile))
            {
                Console.WriteLine("None yet.");
                return;
            }
            try
            {
                using (StreamReader reader = File.OpenText(MissingFile))
                {
                    string line;
                    int n = 0;
                    while ((line = reader.ReadLine()) != null)
                    {
                        n++;
                        Console.WriteLine("  - " + line);
                    }
                    if (n == 0) Console.WriteLine("None yet.");
                }
            }
            catch (IOException)
            {
                Console.WriteLine("Could not read the missing foods file.");
            }
        }
    }


    class Admin : IReportable
    {
        private string pin = "nutrilevelisthegoat";

        public bool Login(string input)
        {
            return input == pin;
        }

        public void ShowReport()
        {
            Console.WriteLine();
            Console.WriteLine("========== ADMIN: APP FEEDBACK ==========");
            Console.WriteLine("Users served: " + AppStats.UsersServed + " | Users blocked (health/age): " + AppStats.UsersBlocked);
            Console.WriteLine();
            AppStats.ShowMissing();
            Console.WriteLine();

            if (AppStats.FeedbackCount == 0)
            {
                Console.WriteLine("No feedback yet.");
                return;
            }

            double sum = 0;
            for (int i = 0; i < AppStats.FeedbackCount; i++)
                sum = sum + AppStats.Feedbacks[i].Rating;

            double average = sum / AppStats.FeedbackCount;
            Console.WriteLine("Total ratings: {0} | Average: {1:F1} / 5", AppStats.FeedbackCount, average);
            Console.WriteLine("-----------------------------------------");

            for (int i = 0; i < AppStats.FeedbackCount; i++)
            {
                Feedback f = AppStats.Feedbacks[i];
                Console.Write((i + 1) + ". " + f.UserName + " | ");
                for (int s = 0; s < f.Rating; s++) Console.Write("*");
                Console.WriteLine(" (" + f.Rating + "/5)");
                if (f.Comment == null || f.Comment.Length == 0)
                    Console.WriteLine("   (no comment)");
                else
                    Console.WriteLine("   \"" + f.Comment + "\"");
            }
        }
    }






    abstract class GoalPlan
    {
        protected int age;

        public GoalPlan(int age)
        {
            this.age = age;
        }

        public abstract void ShowDiet(double calories);
        protected abstract void ShowStandardExercise();
        protected abstract void ShowLightExercise();
        protected abstract void ShowStandardWeekly(double calories);
        protected abstract void ShowLightWeekly(double calories);

        public void ShowExercise()
        {
            if (age >= 30) ShowLightExercise();
            else ShowStandardExercise();
        }

        public void ShowWeekly(double calories)
        {
            if (age >= 30) ShowLightWeekly(calories);
            else ShowStandardWeekly(calories);
        }

        public string LevelName()
        {
            if (age >= 65) return "Gentle (age 65+)";
            if (age >= 30) return "Light (age 30-64)";
            return "Standard";
        }


        public string WeightsText()
        {
            if (age >= 65) return "Body weight and bands only";
            if (age >= 30) return "Lighter weights (age 30+)";
            return "Standard";
        }

        protected void LighterWeightsTip()
        {
            Console.WriteLine("Lighter weights: pick a dumbbell you can lift 12-15 times with good form, and stop 2-3 reps before you feel you cannot continue.");
        }

        protected string WalkMinutes()
        {
            if (age >= 65) return "20";
            return "30";
        }

        protected string SetsText()
        {
            if (age >= 65) return "1-2 sets x 10-12 reps";
            return "2-3 sets x 12-15 reps";
        }

        protected void MealSplit(double cal)
        {
            Console.WriteLine("+--------------+--------+----------+");
            Console.WriteLine("| {0,-12} | {1,6} | {2,8} |", "Meal", "Share", "kcal");
            Console.WriteLine("+--------------+--------+----------+");
            Console.WriteLine("| {0,-12} | {1,6} | {2,8:F0} |", "Breakfast", "25%", cal * 0.25);
            Console.WriteLine("| {0,-12} | {1,6} | {2,8:F0} |", "Lunch", "35%", cal * 0.35);
            Console.WriteLine("| {0,-12} | {1,6} | {2,8:F0} |", "Dinner", "30%", cal * 0.30);
            Console.WriteLine("| {0,-12} | {1,6} | {2,8:F0} |", "Snacks", "10%", cal * 0.10);
            Console.WriteLine("+--------------+--------+----------+");
        }


        protected void ExLine()
        {
            Console.WriteLine("+----------------------+--------------------------------------------+------------------------+");
        }

        protected void ExHead()
        {
            ExLine();
            Console.WriteLine("| {0,-20} | {1,-42} | {2,-22} |", "Section", "Exercise", "Sets x Reps / Time");
            ExLine();
        }

        protected void ExRow(string section, string exercise, string amount)
        {
            Console.WriteLine("| {0,-20} | {1,-42} | {2,-22} |", section, exercise, amount);
        }


        protected void DayHead(string title, double calories)
        {
            Console.WriteLine(title + " (eat about {0:F0} kcal every day)", calories);
            Console.WriteLine("+-------+------------------------------------------------------+");
            Console.WriteLine("| {0,-5} | {1,-52} |", "Day", "Activity");
            Console.WriteLine("+-------+------------------------------------------------------+");
        }

        protected void DayRow(int day, string activity)
        {
            Console.WriteLine("| {0,-5} | {1,-52} |", day, activity);
        }

        protected void DayEnd()
        {
            Console.WriteLine("+-------+------------------------------------------------------+");
        }

        protected void SafetyNoteOlder()
        {
            Console.WriteLine("Stop and rest if you feel chest pain, dizziness, or sharp joint pain.");
            Console.WriteLine("Avoid heavy lifting, jumping, and holding your breath. Warm up 5 minutes first.");
        }
    }

    class LosePlan : GoalPlan
    {
        public LosePlan(int age) : base(age) { }

        public override void ShowDiet(double calories)
        {
            Console.WriteLine("----- DIET PLAN: WEIGHT LOSS -----");
            MealSplit(calories);
            Console.WriteLine("  - Fill half your plate with vegetables (malunggay, kangkong, pechay, ampalaya).");
            Console.WriteLine("  - Lean protein every meal: chicken breast, fish (bangus, tilapia), eggs, tofu, monggo.");
            Console.WriteLine("  - Lean pork loin or lean beef is fine in a palm-size portion; skip the fatty cuts.");
            Console.WriteLine("  - Carbs: measured rice portions (about 1/2 to 1 cup cooked), camote, oats, whole grains.");
            Console.WriteLine("  - Fruits: banana, papaya, apple. Water instead of soda, juice, or milk tea.");
            Console.WriteLine("  - Limit fried food, sweets, processed meat, and alcohol.");
        }

        protected override void ShowStandardExercise()
        {
            Console.WriteLine("----- EXERCISE PLAN: WEIGHT LOSS -----");
            ExHead();
            ExRow("Cardio", "Brisk walking, cycling, jogging, swimming", "150-300 min/week");
            ExRow("Strength Day A", "Bench press (light) or push-ups", "3 x 8-12");
            ExRow("", "Assisted pull-ups", "3 x 8-12");
            ExRow("", "Dumbbell rows", "3 x 8-12");
            ExRow("", "Plank", "3 x 30 s");
            ExRow("Strength Day B", "Squats", "3 x 8-12");
            ExRow("", "Lunges", "3 x 8-12");
            ExRow("", "Dips (assisted or bench dips)", "3 x 8-12");
            ExRow("", "Glute bridges", "3 x 8-12");
            ExRow("Day C (optional)", "Full body circuit", "30 min, rest 45-60 s");
            ExLine();
            Console.WriteLine("Strength: 2-3 non-consecutive days/week. Rest: at least 1 full rest day per week.");
            Console.WriteLine("Increase weight or reps slowly each week.");
        }

        protected override void ShowLightExercise()
        {
            Console.WriteLine("----- EXERCISE PLAN: WEIGHT LOSS (" + LevelName() + ") -----");
            ExHead();
            if (age >= 65)
            {
                ExRow("Cardio", "Easy walking, swimming or cycling", "20-30 min, 5 days/week");
                ExRow("Strength (2 days)", "Chair sit-to-stand", SetsText());
                ExRow("", "Wall push-ups", SetsText());
                ExRow("", "Resistance-band rows", SetsText());
                ExRow("", "Standing calf raises", SetsText());
                ExRow("Balance", "Heel-to-toe walk", "10 min, 3 days/week");
                ExRow("", "One-leg stand (next to a support)", "10 min, 3 days/week");
            }
            else
            {
                ExRow("Cardio", "Brisk walking, cycling or swimming", "30 min, 5 days/week");
                ExRow("Strength (2-3 days)", "Goblet squat (light dumbbell)", SetsText());
                ExRow("", "Incline push-ups", SetsText());
                ExRow("", "Light dumbbell rows", SetsText());
                ExRow("", "Glute bridges", SetsText());
                ExRow("", "Plank", "3 x 20-30 s");
                ExRow("Flexibility", "Stretching after each session", "10 min");
            }
            ExLine();
            if (age < 65) LighterWeightsTip();
            SafetyNoteOlder();
            Console.WriteLine("Rest: at least 1 full rest day per week. Increase time or reps very slowly.");
        }

        protected override void ShowStandardWeekly(double calories)
        {
            DayHead("----- 7-DAY SCHEDULE: WEIGHT LOSS -----", calories);
            DayRow(1, "Strength Day A + 30 min brisk walk");
            DayRow(2, "Cardio 30-45 min (jogging or cycling)");
            DayRow(3, "Strength Day B + 20 min brisk walk");
            DayRow(4, "Light walk 20-30 min, stretching");
            DayRow(5, "Strength Day C (full body circuit)");
            DayRow(6, "Cardio 45 min (swimming, cycling or brisk walk)");
            DayRow(7, "Full rest day. Prepare your meals for next week.");
            DayEnd();
        }

        protected override void ShowLightWeekly(double calories)
        {
            string w = WalkMinutes();
            DayHead("----- 7-DAY SCHEDULE: WEIGHT LOSS (LIGHT) -----", calories);
            DayRow(1, "Light strength (chair squats, wall push-ups)");
            DayRow(2, "Easy walk " + w + " min (or cycling / swimming)");
            DayRow(3, "Balance and stretching 15 min + short walk");
            DayRow(4, "Light strength (bands or light dumbbells)");
            DayRow(5, "Easy walk " + w + " min (or cycling / swimming)");
            DayRow(6, "Fun activity: dancing, gardening, leisure walk");
            DayRow(7, "Full rest day. Prepare your meals for next week.");
            DayEnd();
        }
    }

    class GainPlan : GoalPlan
    {
        public GainPlan(int age) : base(age) { }

        public override void ShowDiet(double calories)
        {
            Console.WriteLine("----- DIET PLAN: MUSCLE / WEIGHT GAIN -----");
            MealSplit(calories);
            Console.WriteLine("  - Eat 4-5 times a day; do not skip breakfast.");
            Console.WriteLine("  - Protein every meal: eggs, chicken, fish, lean pork/beef, tofu, milk, monggo.");
            Console.WriteLine("  - Carbs for training energy: rice, potato, camote, oats, bread, banana.");
            Console.WriteLine("  - Healthy fats: peanuts, avocado, olive or coconut oil in moderation.");
            Console.WriteLine("  - Eat a protein + carb meal within a few hours after training.");
        }

        protected override void ShowStandardExercise()
        {
            Console.WriteLine("----- EXERCISE PLAN: MUSCLE / WEIGHT GAIN -----");
            ExHead();
            ExRow("Day 1 PUSH", "Bench press", "4 x 6-10");
            ExRow("", "Overhead press", "3 x 8-10");
            ExRow("", "Dips", "3 x 8-12");
            ExRow("", "Triceps pushdown", "3 x 12");
            ExRow("Day 2 PULL", "Pull-ups (assisted if needed)", "4 x max reps");
            ExRow("", "Barbell row", "3 x 8-10");
            ExRow("", "Biceps curl", "3 x 10-12");
            ExRow("Day 3 LEGS", "Squat", "4 x 6-10");
            ExRow("", "Romanian deadlift", "3 x 8-10");
            ExRow("", "Lunges", "3 x 10");
            ExRow("", "Calf raise", "3 x 15");
            ExRow("Day 4 UPPER", "Bench press", "3 x 8");
            ExRow("", "Pull-ups", "3 x max reps");
            ExRow("", "Dips", "3 x max reps");
            ExRow("", "Lateral raise", "3 x 12-15");
            ExRow("Cardio", "Light cardio", "2 x 20-30 min/week");
            ExLine();
            Console.WriteLine("Resistance training 4 days/week. Add weight or reps every week.");
            Console.WriteLine("Sleep 7-9 hours. Rest 60-120 s between sets.");
        }

        protected override void ShowLightExercise()
        {
            Console.WriteLine("----- EXERCISE PLAN: MUSCLE / WEIGHT GAIN (" + LevelName() + ") -----");
            ExHead();
            ExRow("Full body (3 days)", "Chair or goblet squat", SetsText());
            ExRow("", "Wall or incline push-ups", SetsText());
            ExRow("", "Band or dumbbell rows", SetsText());
            ExRow("", "Glute bridge", SetsText());
            ExRow("", "Light overhead press (seated is fine)", SetsText());
            ExRow("Cardio", "Easy walking", "2 x 20-30 min/week");
            ExRow("Balance", "One-leg stand (near a support)", "10 min, 3 days/week");
            ExLine();
            Console.WriteLine("Train 3 days/week with a rest day in between. Add reps first, then add a little weight.");
            LighterWeightsTip();
            Console.WriteLine("Sleep 7-9 hours. Rest 60-90 s between sets.");
            SafetyNoteOlder();
        }

        protected override void ShowStandardWeekly(double calories)
        {
            DayHead("----- 7-DAY SCHEDULE: MUSCLE / WEIGHT GAIN -----", calories);
            DayRow(1, "PUSH (bench press, overhead press, dips, triceps)");
            DayRow(2, "PULL (pull-ups, rows, biceps curl)");
            DayRow(3, "LEGS (squat, Romanian deadlift, lunges, calf raise)");
            DayRow(4, "Rest + light walk 20 min");
            DayRow(5, "UPPER (bench press, pull-ups, dips, lateral raise)");
            DayRow(6, "Light cardio 20-30 min + stretching");
            DayRow(7, "Full rest day. Sleep 7-9 hours and eat on time.");
            DayEnd();
        }

        protected override void ShowLightWeekly(double calories)
        {
            DayHead("----- 7-DAY SCHEDULE: MUSCLE / WEIGHT GAIN (LIGHT) -----", calories);
            DayRow(1, "Full body A (chair squat, rows, wall push-ups)");
            DayRow(2, "Easy walk 20-30 min");
            DayRow(3, "Full body B (glute bridge, band rows, light press)");
            DayRow(4, "Rest + stretching and balance 10 min");
            DayRow(5, "Full body C (light dumbbells, easy effort)");
            DayRow(6, "Easy walk 20-30 min + stretching");
            DayRow(7, "Full rest day. Sleep 7-9 hours and eat on time.");
            DayEnd();
        }
    }


    class PreventionGuide
    {
        public static void Show(int deficit)
        {
            Console.WriteLine("========== PREVENTION TIPS (AGE 30+) ==========");
            Console.WriteLine("Eating habits that may lower the risk of common lifestyle conditions.");
            Console.WriteLine("These are general tips, not a diagnosis or treatment.");
            Console.WriteLine();

            Console.WriteLine("1) HIGH URIC ACID / GOUT");
            Console.WriteLine("  - Limit organ meats (liver, isaw, bituka), sardines, anchovies, and large portions of red meat.");
            Console.WriteLine("  - Skip beer and other alcohol. Avoid soda, milk tea, and sweetened juice.");
            Console.WriteLine("  - Choose lean pork or beef in palm-size portions; add more vegetables and low-fat dairy.");
            Console.WriteLine("  - Drink plenty of water. Lose weight gradually; crash diets can raise uric acid.");
            Console.WriteLine();

            Console.WriteLine("2) FATTY LIVER");
            Console.WriteLine("  - Cut sugary drinks, sweets, and fried or fatty food (lechon, chicharon, deep-fried meat).");
            Console.WriteLine("  - Eat more fiber: vegetables, fruits, legumes, whole grains. Prefer fish and olive oil.");
            Console.WriteLine("  - Keep alcohol low or none. Exercise at least 150 min/week.");
            Console.WriteLine("  - Even a modest weight loss (around 5% of body weight) helps the liver.");
            Console.WriteLine();

            Console.WriteLine("3) GALLBLADDER STONES");
            Console.WriteLine("  - Avoid very fast weight loss and long fasting; do not skip meals.");
            Console.WriteLine("  - Use healthy fats in small amounts (fish, nuts, olive oil); limit fried and fatty food.");
            Console.WriteLine("  - Eat enough fiber from vegetables, fruits, and whole grains.");
            if (deficit >= 750)
            {
                Console.WriteLine("  *** WARNING: your chosen weight loss speed is fast. Fast loss raises gallstone risk.");
                Console.WriteLine("  *** Consider choosing Mild or Moderate intensity instead.");
            }
            Console.WriteLine();

            Console.WriteLine("4) KIDNEY STONES");
            Console.WriteLine("  - Drink enough fluids through the day (about 2.5-3 liters) so your urine stays light yellow.");
            Console.WriteLine("  - Limit salt, patis, soy sauce, instant noodles, and processed meat.");
            Console.WriteLine("  - Do not cut calcium foods; get normal calcium from food. Avoid eating too much animal protein.");
            Console.WriteLine("  - If you ever had stones, eat very high-oxalate foods (spinach, almonds, peanuts) in moderation.");
            Console.WriteLine();
            Console.WriteLine("See a doctor for regular check-ups (blood uric acid, liver and kidney tests) from age 30.");
        }
    }


    class NutriUser : Person, IReportable
    {
        private int activeDays;
        private string goal = "";
        private double target;
        private double goalWeight;
        private double startWeight;
        private bool adjusted = false;
        private int deficit = 0;
        private GoalPlan plan;
        private double[] log = new double[50];
        private DateTime[] logTimes = new DateTime[50];
        private int logCount = 0;

        public NutriUser(string name, int age, string sex, double height, double weight, int activeDays)
            : base(name, age, sex, height, weight)
        {
            this.activeDays = activeDays;
        }


        public double Bmi()
        {
            return Bmi(Weight, Height);
        }

        public double Bmi(double w, double h)
        {
            double m = h / 100;
            return w / (m * m);
        }

        public string Category()
        {
            double b = Bmi();
            if (b < 18.5) return "Underweight";
            if (b < 25) return "Normal weight";
            if (b < 30) return "Overweight";
            if (b < 35) return "Obese Class I";
            if (b < 40) return "Obese Class II";
            return "Obese Class III";
        }

        public double HealthyMinWeight()
        {
            double m = Height / 100;
            return 18.5 * m * m;
        }

        public double HealthyMaxWeight()
        {
            double m = Height / 100;
            return 24.9 * m * m;
        }


        public bool CanLose()
        {
            return Bmi() >= 18.5 && (Weight - HealthyMinWeight()) >= 1;
        }

        public bool CanGain()
        {
            return Bmi() < 25;
        }



        public int MaxDeficit()
        {
            double b = Bmi();
            int max;
            if (b >= 35) max = 1000;
            else if (b >= 30) max = 750;
            else if (b >= 25) max = 500;
            else max = 250;

            if (Age >= 50 && max > 500) max = 500;
            return max;
        }

        public int RecommendedDeficit()
        {
            double b = Bmi();
            int rec;
            if (b >= 30) rec = 750;
            else if (b >= 25) rec = 500;
            else rec = 250;

            if (Age >= 50 && rec > 500) rec = 500;
            return rec;
        }

        public static string IntensityName(int d)
        {
            if (d == 250) return "Mild";
            if (d == 500) return "Moderate";
            if (d == 750) return "Aggressive";
            return "Extreme";
        }


        public int ActivityLevel()
        {
            if (activeDays == 0) return 1;
            if (activeDays <= 2) return 2;
            if (activeDays <= 4) return 3;
            return 4;
        }

        private double Multiplier()
        {
            int level = ActivityLevel();
            if (level == 1) return 1.2;
            if (level == 2) return 1.375;
            if (level == 3) return 1.55;
            return 1.725;
        }

        public override double CalculateMaintenance()
        {
            double bmr = 10 * Weight + 6.25 * Height - 5 * Age;
            if (Sex == "M") bmr += 5; else bmr -= 161;
            return bmr * Multiplier();
        }

        private double ProteinPerKg()
        {
            if (goal == "lose") return 1.4;
            return 1.6;
        }


        public void SetGoal(string g, double goalWeightKg, int deficitKcal)
        {
            if (g == "lose" && !CanLose())
                throw new InvalidInputException("Weight loss is not available for your BMI.");
            if (g == "gain" && !CanGain())
                throw new InvalidInputException("Weight gain is not available for your BMI.");
            if (g == "lose" && deficitKcal > MaxDeficit())
                throw new InvalidInputException("That intensity is not allowed for your BMI and age.");

            goal = g;
            goalWeight = goalWeightKg;
            startWeight = Weight;

            int adjustment;
            if (g == "lose")
            {
                deficit = deficitKcal;
                adjustment = -deficitKcal;
                plan = new LosePlan(Age);
            }
            else
            {
                deficit = 0;
                adjustment = 300;
                plan = new GainPlan(Age);
            }

            target = CalculateMaintenance() + adjustment;

            double floor;
            if (Sex == "M") floor = 1500;
            else floor = 1200;

            adjusted = false;
            if (target < floor)
            {
                target = floor;
                adjusted = true;
            }

            logCount = 0;
            log[0] = Weight;
            logTimes[0] = DateTime.Now;
            logCount = 1;
        }


        public void ShowPrevention()
        {
            if (Age < 30)
            {
                Console.WriteLine("Prevention tips are for users aged 30 and above.");
                return;
            }
            PreventionGuide.Show(deficit);
        }


        public string ToFileLine(string status)
        {
            return Name.Replace("|", " ") + "|" + Age + "|" + Sex + "|"
                + Height.ToString(CultureInfo.InvariantCulture) + "|"
                + Weight.ToString(CultureInfo.InvariantCulture) + "|"
                + Category() + "|" + goal + "|"
                + goalWeight.ToString(CultureInfo.InvariantCulture) + "| " + status + " ";
        }

        public void LogWeight(double w)
        {
            if (logCount >= log.Length)
                throw new InvalidInputException("Tracker is full.");
            Weight = w;
            log[logCount] = w;
            logTimes[logCount] = DateTime.Now;
            logCount++;
        }

        public DateTime LastLogTime()
        {
            return logTimes[logCount - 1];
        }

        public void SetLogTime(int index, DateTime when)
        {
            if (index >= 0 && index < logCount) logTimes[index] = when;
        }


        public static string Stamp(DateTime t)
        {
            if (t == DateTime.MinValue) return "date not recorded";
            return t.ToString("dddd, MMMM dd, yyyy", CultureInfo.InvariantCulture);
        }

        public void ShowProgress()
        {
            Console.WriteLine();
            Console.WriteLine("========== PROGRESS TRACKER ==========");
            Console.WriteLine("Goal: {0} | Start: {1:F1} kg | Target: {2:F1} kg", goal, startWeight, goalWeight);

            for (int i = 0; i < logCount; i++)
            {
                Console.Write("  Log {0}: {1:F1} kg - {2}", i + 1, log[i], Stamp(logTimes[i]));
                if (i > 0)
                {
                    double d = log[i] - log[i - 1];
                    if (d >= 0)
                        Console.Write("  (+{0:F1} kg)", d);
                    else
                        Console.Write("  ({0:F1} kg)", d);
                }
                Console.WriteLine();
            }

            double done;
            if (goal == "lose") done = startWeight - Weight;
            else done = Weight - startWeight;

            double total = goalWeight - startWeight;
            if (total < 0) total = -total;

            double pct = 100;
            if (total > 0) pct = done / total * 100;
            if (pct < 0) pct = 0;
            if (pct > 100) pct = 100;


            Console.Write("Progress: [");
            for (int i = 0; i < 20; i++)
            {
                if ((i + 1) * 5 <= pct) Console.Write("#");
                else Console.Write("-");
            }
            Console.WriteLine("] {0:F0}%", pct);
            Console.WriteLine("Current BMI: {0:F1} ({1})", Bmi(), Category());
            if (pct >= 100) Console.WriteLine("Congratulations! You reached your goal weight.");
        }



        public string ToAccountLine(string password, string status)
        {
            string weights = "";
            for (int i = 0; i < logCount; i++)
            {
                if (i > 0) weights += " | ";
                weights += log[i].ToString(CultureInfo.InvariantCulture);
                if (logTimes[i] != DateTime.MinValue)
                    weights += "@" + logTimes[i].ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            }

            return ToFileLine(status) + "|" + password + "|" + activeDays + "|" + deficit + "|" + weights;
        }

        public static NutriUser FromAccountLine(string[] p)
        {

            string[] weights = string.Join("|", p, 12, p.Length - 12).Split('|', ';');
            for (int i = 0; i < weights.Length; i++)
                weights[i] = weights[i].Trim();


            string[] first = weights[0].Split('@');


            NutriUser user = new NutriUser(p[0], int.Parse(p[1]), p[2],
                double.Parse(p[3], CultureInfo.InvariantCulture),
                double.Parse(first[0], CultureInfo.InvariantCulture),
                int.Parse(p[10]));

            user.SetGoal(p[6], double.Parse(p[7], CultureInfo.InvariantCulture), int.Parse(p[11]));
            user.SetLogTime(0, ParseTime(first));

            for (int i = 1; i < weights.Length; i++)
            {
                string[] part = weights[i].Split('@');
                user.LogWeight(double.Parse(part[0], CultureInfo.InvariantCulture));
                user.SetLogTime(i, ParseTime(part));
            }

            return user;
        }


        private static DateTime ParseTime(string[] part)
        {
            if (part.Length < 2) return DateTime.MinValue;
            string[] formats = { "yyyy-MM-dd", "yyyy-MM-dd HH:mm:ss" };
            return DateTime.ParseExact(part[1].Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None);
        }


        public virtual void ShowReport()
        {
            double protein = ProteinPerKg() * Weight;
            double fat = target * 0.25 / 9;
            double carbs = (target - protein * 4 - fat * 9) / 4;
            if (carbs < 0) carbs = 0;
            double fiber = 14 * target / 1000;
            double maint = CalculateMaintenance();

            double dailyChange = target - maint;
            if (dailyChange < 0) dailyChange = -dailyChange;
            double kgToGo = goalWeight - startWeight;
            if (kgToGo < 0) kgToGo = -kgToGo;

            Console.WriteLine();
            double weeks = 0;
            if (dailyChange > 0)
                weeks = Math.Ceiling(kgToGo * 7700 / (dailyChange * 7));

            double proteinKcal = protein * 4;
            double carbsKcal = carbs * 4;
            double fatKcal = fat * 9;

            Console.WriteLine("========== NUTRILEVEL RESULTS ==========");


            Head2("PROFILE", "DETAILS");
            Row("Name", Name);
            Row("Age", Age, "years");
            if (Sex == "M") Row("Sex", "Male");
            else Row("Sex", "Female");
            Row("Height", Height, "cm");
            Row("Weight", Weight, "kg");
            Row("BMI", Bmi(), "");
            Row("BMI category", Category());
            Row("Healthy min weight", HealthyMinWeight(), "kg");
            Row("Healthy max weight", HealthyMaxWeight(), "kg");
            Row("Activity level", ActivityLevel(), "(1 to 4)");
            Row("Maintenance calories", maint, "kcal/day");
            Line2();
            Console.WriteLine();


            Head2("GOAL", "DETAILS");
            Row("Goal", GoalLabel());
            Row("Starting weight", startWeight, "kg");
            Row("Target weight", goalWeight, "kg");
            if (goal == "lose")
            {
                Row("Intensity", IntensityName(deficit));
                Row("Daily deficit", deficit, "kcal/day");
            }
            Row("Exercise level", plan.LevelName());
            Row("Workout weights", plan.WeightsText());
            Row("Daily calories", target, "kcal/day");
            if (adjusted) Row("Safety note", "Raised to safe minimum");
            if (weeks > 0) Row("Estimated time", weeks, "weeks (estimate)");
            Line2();
            Console.WriteLine();


            Line3();
            Console.WriteLine("| {0,-14} | {1,10} | {2,8} | {3,9} |", "Nutrient", "Grams/day", "kcal", "% of kcal");
            Line3();
            Console.WriteLine("| {0,-14} | {1,10:F0} | {2,8:F0} | {3,8:F0}% |", "Protein", protein, proteinKcal, proteinKcal / target * 100);
            Console.WriteLine("| {0,-14} | {1,10:F0} | {2,8:F0} | {3,8:F0}% |", "Carbohydrates", carbs, carbsKcal, carbsKcal / target * 100);
            Console.WriteLine("| {0,-14} | {1,10:F0} | {2,8:F0} | {3,8:F0}% |", "Fat", fat, fatKcal, fatKcal / target * 100);
            Console.WriteLine("| {0,-14} | {1,10:F0} | {2,8} | {3,9} |", "Fiber", fiber, "-", "-");
            Line3();
            Console.WriteLine();
            Pause();

            plan.ShowDiet(target);
            Pause();
            plan.ShowExercise();
            Pause();
            plan.ShowWeekly(target);
            if (weeks > 0)
                Console.WriteLine("Repeat Day 1 to Day 7 for about {0:F0} weeks until you reach {1:F1} kg.", weeks, goalWeight);
            else
                Console.WriteLine("Repeat Day 1 to Day 7 every week until you reach {0:F1} kg.", goalWeight);
            Console.WriteLine("Log your weight once a week (menu option 2) to track your progress.");
            Pause();

            if (Age >= 30)
            {
                ShowPrevention();
                Pause();
            }

            ShowSources();
            Console.WriteLine("Not medical advice. Consult a doctor or registered dietitian.");
        }


        private void Line2()
        {
            Console.WriteLine("+------------------------+--------------------------------+");
        }

        private void Line3()
        {
            Console.WriteLine("+----------------+------------+----------+-----------+");
        }

        private void Head2(string a, string b)
        {
            Line2();
            Console.WriteLine("| {0,-22} | {1,-30} |", a, b);
            Line2();
        }

        private void Row(string label, string value)
        {
            Console.WriteLine("| {0,-22} | {1,-30} |", label, value);
        }

        private void Row(string label, int value, string unit)
        {
            Console.WriteLine("| {0,-22} | {1,-8} {2,-21} |", label, value, unit);
        }

        private void Row(string label, double value, string unit)
        {
            Console.WriteLine("| {0,-22} | {1,-8:F1} {2,-21} |", label, value, unit);
        }

        private string GoalLabel()
        {
            if (goal == "lose") return "Lose weight";
            return "Gain weight / muscle";
        }

        private void Pause()
        {
            Console.WriteLine();
            Console.Write("-- Press Enter to continue --");
            Console.ReadLine();
            Console.WriteLine();
        }

        private void ShowSources()
        {
            Console.WriteLine("----- SOURCES -----");
            Console.WriteLine("[1] Mifflin MD, et al. (1990). A new predictive equation for resting energy expenditure. Am J Clin Nutr 51(2):241-247. (calorie formula)");
            Console.WriteLine("[2] World Health Organization (2000). Obesity: Preventing and Managing the Global Epidemic. WHO TRS 894. (BMI categories)");
            Console.WriteLine("[3] World Health Organization (2020). Guidelines on Physical Activity and Sedentary Behaviour. (cardio 150-300 min/week, strength 2+ days, balance training for older adults)");
            Console.WriteLine("[4] ACSM (2009). Progression Models in Resistance Training for Healthy Adults. Med Sci Sports Exerc 41(3):687-708. (bench, pull-ups, dips, sets/reps)");
            Console.WriteLine("[5] Schoenfeld BJ, Ogborn D, Krieger JW (2017). Dose-response of weekly resistance training volume and muscle mass. J Sports Sci 35(11):1073-1082.");
            Console.WriteLine("[6] Jager R, et al. (2017). ISSN Position Stand: Protein and Exercise. J Int Soc Sports Nutr 14:20. (protein 1.4-2.0 g/kg)");
            Console.WriteLine("[7] USDA & HHS. Dietary Guidelines for Americans 2020-2025. (fiber 14 g/1000 kcal, fat 20-35%, food groups)");
            Console.WriteLine("[8] Wishnofsky M (1958). Caloric equivalents of gained or lost weight. Am J Clin Nutr 6(5):542-546. (about 7,700 kcal per kg)");
            if (Age >= 30)
            {
                Console.WriteLine("[9] Fitzgerald JD, et al. (2020). 2020 ACR Guideline for the Management of Gout. Arthritis Care Res 72(6):744-760. (uric acid tips)");
                Console.WriteLine("[10] EASL, EASD, EASO (2024). Clinical Practice Guidelines on the management of MASLD. J Hepatol 81(3):492-542. (fatty liver tips)");
                Console.WriteLine("[11] EASL (2016). Clinical Practice Guidelines on the prevention, diagnosis and treatment of gallstones. J Hepatol 65(1):146-181.");
                Console.WriteLine("[12] Pearle MS, et al. (2014). Medical management of kidney stones: AUA guideline. J Urol 192(2):316-324.");
            }
        }
    }


    class AccountStore
    {

        static string Key(string name)
        {
            return name.Replace("|", " ").Trim().ToLower();
        }


        public static List<string[]> Find(string name)
        {
            List<string[]> found = new List<string[]>();
            if (!File.Exists(AppStats.UserFile)) return found;
            try
            {
                using (StreamReader reader = File.OpenText(AppStats.UserFile))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] p = line.Split('|');
                        if ((p.Length == 9 || p.Length >= 13) && Key(p[0]) == Key(name)) found.Add(p);
                    }
                }
            }
            catch (IOException)
            {
                Console.WriteLine("Could not read the users file.");
            }
            return found;
        }


        public static void Save(NutriUser user, string password, string status)
        {
            try
            {
                List<string> lines = new List<string>();
                if (File.Exists(AppStats.UserFile))
                {
                    using (StreamReader reader = File.OpenText(AppStats.UserFile))
                    {
                        string line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            if (Key(line.Split('|')[0]) != Key(user.Name)) lines.Add(line);
                        }
                    }
                }
                lines.Add(user.ToAccountLine(password, status));

                using (StreamWriter writer = File.CreateText(AppStats.UserFile))
                {
                    for (int i = 0; i < lines.Count; i++)
                        writer.WriteLine(lines[i]);
                }
                Console.WriteLine("Your details were saved to " + AppStats.UserFile + ".");
            }
            catch (IOException)
            {
                Console.WriteLine("Could not save your details to the file.");
            }
        }
    }


    class Food
    {
        private string name;
        private string category;
        private string keywords;
        private double servingGrams;
        private double protein100;
        private double carbs100;
        private double fat100;
        private double fiber100;

        public Food(string name, string category, double servingGrams, double protein100, double carbs100, double fat100, double fiber100, string keywords)
        {
            this.name = name;
            this.category = category;
            this.servingGrams = servingGrams;
            this.protein100 = protein100;
            this.carbs100 = carbs100;
            this.fat100 = fat100;
            this.fiber100 = fiber100;
            this.keywords = keywords;
        }

        public string Name { get { return name; } }
        public string Category { get { return category; } }

        public string Keywords { get { return keywords; } }


        public double Value(int nutrient)
        {
            if (nutrient == 1) return protein100;
            if (nutrient == 2) return carbs100;
            if (nutrient == 3) return fat100;
            if (nutrient == 4) return fiber100;
            return protein100 * 4 + carbs100 * 4 + fat100 * 9;
        }


        public static void TableLine()
        {
            Console.WriteLine("+-----+------------------------------------+----------+---------+---------+---------+---------+--------+");
        }

        public static void TableHead()
        {
            TableLine();
            Console.WriteLine("| {0,-3} | {1,-34} | {2,8} | {3,7} | {4,7} | {5,7} | {6,7} | {7,6} |",
                "#", "Food", "Amount", "Protein", "Carbs", "Fat", "Fiber", "kcal");
            TableLine();
        }


        public void TableRow(int number)
        {
            TableRow(number, servingGrams);
        }

        public void TableRow(int number, double grams)
        {
            double f = grams / 100;
            double kcal = protein100 * f * 4 + carbs100 * f * 4 + fat100 * f * 9;
            Console.WriteLine("| {0,-3} | {1,-34} | {2,6:F0} g | {3,7:F1} | {4,7:F1} | {5,7:F1} | {6,7:F1} | {7,6:F0} |",
                number, name, grams, protein100 * f, carbs100 * f, fat100 * f, fiber100 * f, kcal);
        }


        public void ShowInfo()
        {
            ShowInfo(servingGrams);
        }

        public void ShowInfo(double grams)
        {
            double f = grams / 100;
            double kcal = protein100 * f * 4 + carbs100 * f * 4 + fat100 * f * 9;
            Console.WriteLine("  {0}  [{1}]", name, category);
            Console.WriteLine("    Amount: {0:F0} g", grams);
            Console.WriteLine("    Protein: {0:F1} g | Carbs: {1:F1} g | Fat: {2:F1} g | Fiber: {3:F1} g | about {4:F0} kcal",
                protein100 * f, carbs100 * f, fat100 * f, fiber100 * f, kcal);
        }
    }

    class FoodDatabase
    {
        public static string[] Categories = { "Meat, Fish, Eggs and Dairy", "Grains and Starches", "Fruits", "Vegetables", "Legumes and Nuts", "Fats and Oils" };


        static string[] GroupWords = { "animal protein", "grain starch carbs", "fruit", "vegetable veggie greens", "legume nut beans", "fat oil" };

        public static List<Food> Foods = new List<Food>();
        public static string CustomFile = "foods.txt";

        public static int Count
        {
            get { return Foods.Count; }
        }



        static FoodDatabase()
        {

            Add("Chicken breast (cooked, skinless)", 0, 100, 31.0, 0.0, 3.6, 0.0, "chicken manok poultry meat");
            Add("Chicken thigh (cooked, skinless)", 0, 100, 24.8, 0.0, 8.2, 0.0, "chicken manok poultry meat");
            Add("Pork loin (cooked, lean)", 0, 100, 27.0, 0.0, 6.5, 0.0, "pork pig baboy meat");
            Add("Ground pork (cooked)", 0, 100, 25.7, 0.0, 20.8, 0.0, "pork pig baboy meat giniling");
            Add("Beef sirloin (cooked, lean)", 0, 100, 29.0, 0.0, 7.0, 0.0, "beef cow baka cattle meat steak");
            Add("Ground beef 85% lean (cooked)", 0, 100, 25.9, 0.0, 15.4, 0.0, "beef cow baka cattle meat giniling");
            Add("Beef liver (cooked)", 0, 100, 29.1, 5.1, 5.3, 0.0, "beef cow baka liver atay organ meat");
            Add("Egg (boiled)", 0, 50, 12.6, 1.1, 10.6, 0.0, "egg itlog");
            Add("Bangus / milkfish (cooked)", 0, 100, 26.9, 0.0, 6.7, 0.0, "bangus milkfish fish isda");
            Add("Tilapia (cooked)", 0, 100, 26.2, 0.0, 2.7, 0.0, "fish isda");
            Add("Salmon (cooked)", 0, 100, 22.1, 0.0, 12.4, 0.0, "fish isda");
            Add("Tuna (canned in water)", 0, 100, 23.6, 0.0, 1.0, 0.0, "fish isda");
            Add("Tofu (firm)", 0, 100, 8.1, 1.9, 4.8, 0.3, "tokwa soy");
            Add("Milk (whole)", 0, 244, 3.3, 4.8, 3.3, 0.0, "dairy gatas");
            Add("Greek yogurt (plain, nonfat)", 0, 170, 10.0, 3.6, 0.4, 0.0, "dairy yoghurt");
            Add("Shrimp (cooked)", 0, 100, 24.0, 0.2, 0.3, 0.0, "hipon prawn seafood");
            Add("Cheddar cheese", 0, 28, 24.9, 1.3, 33.1, 0.0, "dairy keso");


            Add("White rice (cooked)", 1, 150, 2.7, 28.2, 0.3, 0.4, "kanin bigas");
            Add("Brown rice (cooked)", 1, 150, 2.7, 23.0, 1.0, 1.8, "kanin bigas");
            Add("Oats (rolled, dry)", 1, 40, 13.2, 67.7, 6.5, 10.1, "oatmeal");
            Add("Camote / sweet potato (baked)", 1, 130, 2.0, 20.7, 0.2, 3.3, "kamote");
            Add("Potato (boiled)", 1, 150, 1.9, 20.1, 0.1, 1.8, "patatas");
            Add("White bread", 1, 30, 9.0, 49.0, 3.2, 2.7, "tinapay");
            Add("Whole wheat bread", 1, 30, 12.3, 43.1, 3.5, 6.0, "tinapay");
            Add("Pasta (cooked)", 1, 140, 5.8, 30.9, 0.9, 1.8, "spaghetti noodles");
            Add("Corn kernels (boiled)", 1, 100, 3.4, 21.0, 1.5, 2.4, "mais");
            Add("Quinoa (cooked)", 1, 150, 4.4, 21.3, 1.9, 2.8, "");


            Add("Banana", 2, 118, 1.1, 22.8, 0.3, 2.6, "saging");
            Add("Apple", 2, 182, 0.3, 13.8, 0.2, 2.4, "mansanas");
            Add("Papaya", 2, 140, 0.5, 10.8, 0.3, 1.7, "");
            Add("Mango", 2, 165, 0.8, 15.0, 0.4, 1.6, "mangga");
            Add("Orange", 2, 130, 0.9, 11.8, 0.1, 2.4, "dalandan");
            Add("Avocado", 2, 100, 2.0, 8.5, 14.7, 6.7, "abokado");
            Add("Pineapple", 2, 140, 0.5, 13.1, 0.1, 1.4, "pinya");
            Add("Watermelon", 2, 150, 0.6, 7.6, 0.2, 0.4, "pakwan");


            Add("Malunggay leaves (raw)", 3, 50, 9.4, 8.3, 1.4, 2.0, "moringa");
            Add("Kangkong (raw)", 3, 80, 2.6, 3.1, 0.2, 2.1, "water spinach");
            Add("Pechay / bok choy (raw)", 3, 70, 1.5, 2.2, 0.2, 1.0, "bok choy");
            Add("Ampalaya / bitter melon (raw)", 3, 100, 1.0, 3.7, 0.2, 2.8, "bitter melon");
            Add("Broccoli (raw)", 3, 90, 2.8, 6.6, 0.4, 2.6, "");
            Add("Carrot (raw)", 3, 60, 0.9, 9.6, 0.2, 2.8, "karot");
            Add("Spinach (raw)", 3, 30, 2.9, 3.6, 0.4, 2.2, "");
            Add("Tomato (raw)", 3, 120, 0.9, 3.9, 0.2, 1.2, "kamatis");
            Add("Cabbage (raw)", 3, 70, 1.3, 5.8, 0.1, 2.5, "repolyo");


            Add("Monggo / mung beans (cooked)", 4, 100, 7.0, 19.2, 0.4, 7.6, "munggo mung beans");
            Add("Lentils (cooked)", 4, 100, 9.0, 20.1, 0.4, 7.9, "");
            Add("Black beans (cooked)", 4, 100, 8.9, 23.7, 0.5, 8.7, "");
            Add("Peanuts (raw)", 4, 30, 25.8, 16.1, 49.2, 8.5, "mani");
            Add("Almonds", 4, 28, 21.2, 21.6, 49.9, 12.5, "");
            Add("Chickpeas (cooked)", 4, 100, 8.9, 27.4, 2.6, 7.6, "garbanzos");
            Add("Cashews", 4, 28, 18.2, 30.2, 43.9, 3.3, "kasoy");


            Add("Olive oil", 5, 14, 0.0, 0.0, 100.0, 0.0, "");
            Add("Coconut oil", 5, 14, 0.0, 0.0, 100.0, 0.0, "niyog");
            Add("Butter", 5, 14, 0.9, 0.1, 81.1, 0.0, "mantikilya");
            Add("Peanut butter", 5, 32, 25.1, 22.3, 50.4, 6.0, "mani");
            Add("Canola oil", 5, 14, 0.0, 0.0, 100.0, 0.0, "");
        }

        static void Add(string name, int group, double serving, double protein, double carbs, double fat, double fiber, string keywords)
        {
            string words = keywords + " " + GroupWords[group];
            Foods.Add(new Food(name, Categories[group], serving, protein, carbs, fat, fiber, words));
        }


        public static void LoadCustom()
        {
            if (!File.Exists(CustomFile)) return;
            try
            {
                using (StreamReader reader = File.OpenText(CustomFile))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] p = line.Split('|');
                        int group;
                        double serving, protein, carbs, fat, fiber;
                        if (p.Length == 8
                            && int.TryParse(p[1], out group) && group >= 0 && group < Categories.Length
                            && double.TryParse(p[2], NumberStyles.Float, CultureInfo.InvariantCulture, out serving)
                            && double.TryParse(p[3], NumberStyles.Float, CultureInfo.InvariantCulture, out protein)
                            && double.TryParse(p[4], NumberStyles.Float, CultureInfo.InvariantCulture, out carbs)
                            && double.TryParse(p[5], NumberStyles.Float, CultureInfo.InvariantCulture, out fat)
                            && double.TryParse(p[6], NumberStyles.Float, CultureInfo.InvariantCulture, out fiber))
                        {
                            Add(p[0], group, serving, protein, carbs, fat, fiber, p[7]);
                        }
                    }
                }
            }
            catch (IOException)
            {
                Console.WriteLine("Could not read the custom foods file.");
            }
        }

        public static void AddCustom(string name, int group, double serving, double protein, double carbs, double fat, double fiber, string keywords)
        {
            string cleanName = name.Replace("|", " ");
            string cleanWords = keywords.Replace("|", " ");
            Add(cleanName, group, serving, protein, carbs, fat, fiber, cleanWords);
            try
            {
                using (StreamWriter writer = File.AppendText(CustomFile))
                {
                    writer.WriteLine(cleanName + "|" + group + "|" + Num(serving) + "|" + Num(protein) + "|" + Num(carbs)
                        + "|" + Num(fat) + "|" + Num(fiber) + "|" + cleanWords);
                }
            }
            catch (IOException)
            {
                Console.WriteLine("The food was added for now, but it could not be saved to the file.");
            }
        }

        static string Num(double d)
        {
            return d.ToString(CultureInfo.InvariantCulture);
        }


        static char Lower(char c)
        {
            string upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string lower = "abcdefghijklmnopqrstuvwxyz";
            for (int i = 0; i < 26; i++)
            {
                if (c == upper[i]) return lower[i];
            }
            return c;
        }



        static bool Matches(string text, string word)
        {
            if (text == null || word == null) return false;
            if (word.Length == 0 || word.Length > text.Length) return false;
            for (int start = 0; start <= text.Length - word.Length; start++)
            {
                if (start > 0 && char.IsLetter(text[start - 1])) continue;
                bool same = true;
                for (int k = 0; k < word.Length; k++)
                {
                    if (Lower(text[start + k]) != Lower(word[k]))
                    {
                        same = false;
                        break;
                    }
                }
                if (same) return true;
            }
            return false;
        }


        static bool FoodMatches(Food f, string word)
        {
            return Matches(f.Name, word) || Matches(f.Keywords, word);
        }

        public static void ShowCategory(int index)
        {
            Console.WriteLine();
            Console.WriteLine("===== " + Categories[index] + " =====");
            Console.WriteLine("(protein, carbs, fat and fiber are in grams for the amount shown)");
            Food.TableHead();
            int n = 0;
            for (int i = 0; i < Count; i++)
            {
                if (Foods[i].Category == Categories[index])
                {
                    n++;
                    Foods[i].TableRow(n);
                }
            }
            Food.TableLine();
            ShowSource();
        }


        public static void ShowAllNames()
        {
            Console.WriteLine();
            Console.WriteLine("===== ALL FOODS YOU CAN SEARCH =====");
            for (int c = 0; c < Categories.Length; c++)
            {
                Console.WriteLine();
                Console.WriteLine(Categories[c] + ":");
                for (int i = 0; i < Count; i++)
                {
                    if (Foods[i].Category == Categories[c])
                        Console.WriteLine("  - " + Foods[i].Name);
                }
            }
            Console.WriteLine();
            Console.WriteLine("Total: " + Count + " foods.");
        }

        public static string NutrientName(int nutrient)
        {
            if (nutrient == 1) return "PROTEIN";
            if (nutrient == 2) return "CARBS";
            if (nutrient == 3) return "FAT";
            if (nutrient == 4) return "FIBER";
            return "CALORIES";
        }


        public static void ShowTop(int nutrient, int howMany)
        {
            if (howMany > Count) howMany = Count;
            bool[] shown = new bool[Count];

            Console.WriteLine();
            Console.WriteLine("===== TOP " + howMany + " FOODS HIGHEST IN " + NutrientName(nutrient) + " (per 100 g) =====");
            Food.TableHead();
            for (int rank = 1; rank <= howMany; rank++)
            {

                int best = -1;
                for (int i = 0; i < Count; i++)
                {
                    if (!shown[i] && (best == -1 || Foods[i].Value(nutrient) > Foods[best].Value(nutrient)))
                        best = i;
                }
                shown[best] = true;
                Foods[best].TableRow(rank, 100);
            }
            Food.TableLine();
            ShowSource();
        }


        public static void Search(string word)
        {
            word = CleanWord(word);
            Console.WriteLine();
            int found = 0;
            for (int i = 0; i < Count; i++)
            {
                if (FoodMatches(Foods[i], word))
                {
                    if (found == 0)
                    {
                        Console.WriteLine("(protein, carbs, fat and fiber are in grams for the amount shown)");
                        Food.TableHead();
                    }
                    found++;
                    Foods[i].TableRow(found);
                }
            }
            if (found == 0)
                throw new FoodNotFoundException(word);

            Food.TableLine();
            Console.WriteLine("  " + found + " result(s) found.");
            ShowSource();
        }


        public static void ShowCustomAmount(string word, double grams)
        {
            word = CleanWord(word);
            Console.WriteLine();
            int found = 0;
            for (int i = 0; i < Count; i++)
            {
                if (FoodMatches(Foods[i], word))
                {
                    if (found == 0)
                    {
                        Console.WriteLine("(protein, carbs, fat and fiber are in grams for the amount shown)");
                        Food.TableHead();
                    }
                    found++;
                    Foods[i].TableRow(found, grams);
                }
            }
            if (found == 0)
                throw new FoodNotFoundException(word);
            Food.TableLine();
            ShowSource();
        }

        static string CleanWord(string word)
        {
            if (word == null) word = "";
            word = word.Trim();
            if (word.Length == 0)
                throw new InvalidInputException("Please type a food name.");
            return word;
        }


        public static void ShowSuggestions(string word)
        {
            Console.WriteLine();
            Console.WriteLine("Sorry, we do not have \"" + word + "\" yet.");

            if (word.Length >= 3)
            {
                string start = word.Substring(0, 3);
                int s = 0;
                for (int i = 0; i < Count; i++)
                {
                    if (FoodMatches(Foods[i], start))
                    {
                        if (s == 0) Console.WriteLine("Did you mean:");
                        Console.WriteLine("  - " + Foods[i].Name);
                        s++;
                    }
                }
            }

            Console.WriteLine();
            Console.WriteLine("How to search:");
            Console.WriteLine("  - by food name: rice, egg, banana");
            Console.WriteLine("  - by animal / meat: pork, beef, chicken, fish");
            Console.WriteLine("  - by Filipino name: baboy, baka, manok, isda, kanin, saging");
            Console.WriteLine("  - by group: meat, fruit, vegetable, nut, oil, grain");
            Console.WriteLine("Groups available:");
            for (int i = 0; i < Categories.Length; i++)
                Console.WriteLine("  " + (i + 1) + ") " + Categories[i]);
            Console.WriteLine("Tip: choose option 4 in the menu to see every food, or option 2 to browse a group.");

            AppStats.LogMissing(word);
        }

        public static void ShowSource()
        {
            Console.WriteLine();
            Console.WriteLine("  Source: U.S. Department of Agriculture, FoodData Central (fdc.nal.usda.gov).");
            Console.WriteLine("  Values are rounded averages for the stated amount in grams. Real food varies by brand and cooking method.");
        }
    }


    class Program
    {
        static void FoodMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine();
                Console.WriteLine("========== FOOD NUTRITION SEARCH ==========");
                Console.WriteLine("Tip: search by food (rice), meat or animal (pork, beef), Filipino name (baboy, baka), or group (fruit).");
                Console.WriteLine("1) Search food by name");
                Console.WriteLine("2) Browse by category");
                Console.WriteLine("3) Search food with my own grams");
                Console.WriteLine("4) See all foods I can search");
                Console.WriteLine("5) Top foods rich in a nutrient (protein, fiber, ...)");
                Console.WriteLine("6) Back");
                int c = ReadInt("Choose", 1, 6);

                try
                {
                    if (c == 1)
                    {
                        Console.Write("Food name (e.g. rice, pork, beef, banana): ");
                        FoodDatabase.Search(Console.ReadLine());
                    }
                    else if (c == 2)
                    {
                        for (int i = 0; i < FoodDatabase.Categories.Length; i++)
                            Console.WriteLine("  " + (i + 1) + ") " + FoodDatabase.Categories[i]);
                        int pick = ReadInt("Choose category", 1, FoodDatabase.Categories.Length);
                        FoodDatabase.ShowCategory(pick - 1);
                    }
                    else if (c == 3)
                    {
                        Console.Write("Food name: ");
                        string word = Console.ReadLine();
                        double grams = ReadDouble("Amount in grams", 1, 2000);
                        FoodDatabase.ShowCustomAmount(word, grams);
                    }
                    else if (c == 4)
                    {
                        FoodDatabase.ShowAllNames();
                    }
                    else if (c == 5)
                    {
                        Console.WriteLine("  1) Protein  2) Carbs  3) Fat  4) Fiber  5) Calories");
                        int nutrient = ReadInt("Which nutrient", 1, 5);
                        FoodDatabase.ShowTop(nutrient, 5);
                    }
                    else
                    {
                        back = true;
                    }
                }
                catch (FoodNotFoundException e)
                {
                    FoodDatabase.ShowSuggestions(e.Searched);
                }
                catch (InvalidInputException e)
                {
                    Console.WriteLine("Error: " + e.Message);
                }
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                try
                {
                    Console.Write(prompt + " (" + min + "-" + max + "): ");
                    int v = int.Parse(Console.ReadLine());
                    if (v < min || v > max)
                        throw new InvalidInputException("Value must be " + min + " to " + max + ".");
                    return v;
                }
                catch (InvalidInputException e)
                {
                    Console.WriteLine("Error: " + e.Message);
                }
                catch (Exception)
                {
                    Console.WriteLine("Error: enter a whole number.");
                }
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                try
                {
                    Console.Write(prompt + " (" + min + "-" + max + "): ");
                    double v = double.Parse(Console.ReadLine());
                    if (v < min || v > max)
                        throw new InvalidInputException("Value must be " + min + " to " + max + ".");
                    return v;
                }
                catch (InvalidInputException e)
                {
                    Console.WriteLine("Error: " + e.Message);
                }
                catch (Exception)
                {
                    Console.WriteLine("Error: enter a number.");
                }
            }
        }

        static bool AskYesNo(string prompt)
        {
            string a;
            do
            {
                Console.Write(prompt + " (Y/N): ");
                a = Console.ReadLine();
            } while (a != "Y" && a != "y" && a != "N" && a != "n");
            return a == "Y" || a == "y";
        }

        static string GoalName(string g)
        {
            if (g == "lose") return "Lose weight";
            return "Gain weight / muscle";
        }

        static void ShowBlockWarning(string reason)
        {
            Console.WriteLine();
            Console.WriteLine("################ SAFETY WARNING ################");
            Console.WriteLine(reason);
            Console.WriteLine("NutriLevel is only for healthy adults. You cannot use this app.");
            Console.WriteLine("Please consult a doctor or registered dietitian for a plan made for you.");
            Console.WriteLine("################################################");
            AppStats.UsersBlocked++;
        }

        static bool PassedScreening()
        {
            Console.WriteLine();
            Console.WriteLine("HEALTH SCREENING");
            Console.WriteLine("Do you have ANY medical condition or illness? (e.g. diabetes, heart, kidney or liver disease,");
            Console.WriteLine("high blood pressure, high uric acid/gout, gallstones, thyroid problems, eating disorder,");
            Console.WriteLine("or you are pregnant/breastfeeding)");
            if (AskYesNo("Any condition?"))
            {
                ShowBlockWarning("You reported a medical condition. Diet and exercise changes may be unsafe for you without medical supervision.");
                return false;
            }
            return true;
        }



        static string CreatePassword()
        {
            while (true)
            {
                Console.Write("Create a password or PIN (any length): ");
                string password = ReadPin();
                if (password.Length == 0 || password.IndexOf('|') >= 0)
                {
                    Console.WriteLine("Error: it cannot be empty or contain the | symbol.");
                    continue;
                }

                Console.Write("Type the password again: ");
                if (ReadPin() == password) return password;
                Console.WriteLine("Error: the passwords do not match.");
            }
        }


        static string[] UpgradeOldRecord(List<string[]> records)
        {

            int start = 0;
            for (int i = 0; i < records.Count; i++)
                if (records[i][8].Trim() == "new") start = i;

            string[] first = records[start];
            string[] last = records[records.Count - 1];

            string weights = first[4];
            for (int i = start + 1; i < records.Count; i++)
                weights += "|" + records[i][4];

            Console.WriteLine();
            Console.WriteLine("We found your saved record. Please complete your account.");
            int days = ReadInt("How many days in a week do you exercise ", 0, 7);

            int deficit = 0;
            if (first[6] == "lose")
            {
                NutriUser temp = new NutriUser(first[0], int.Parse(first[1]), first[2],
                    double.Parse(first[3], CultureInfo.InvariantCulture),
                    double.Parse(first[4], CultureInfo.InvariantCulture), days);
                Console.WriteLine("Intensity: 1) -250  2) -500  3) -750  4) -1000 kcal/day");
                deficit = ReadInt("Choose intensity", 1, temp.MaxDeficit() / 250) * 250;
            }

            string password = CreatePassword();

            return new string[] { last[0], last[1], last[2], last[3], last[4], last[5], first[6], first[7],
                "update", password, days.ToString(), deficit.ToString(), weights };
        }

        static void ReturningUser()
        {
            Console.Write("Name: ");
            string name = Console.ReadLine();
            if (name == null) name = "";

            List<string[]> records = AccountStore.Find(name);
            if (records.Count == 0)
            {
                Console.WriteLine("No account found with that name. Choose \"New user\" to register.");
                return;
            }

            string[] account = records[records.Count - 1];
            bool hasPassword = account.Length >= 13;

            if (hasPassword)
            {
                bool loggedIn = false;
                for (int attempt = 1; attempt <= 3 && !loggedIn; attempt++)
                {
                    Console.Write("Password: ");
                    if (ReadPin() == account[9]) loggedIn = true;
                    else Console.WriteLine("Wrong password (" + attempt + "/3).");
                }
                if (!loggedIn)
                {
                    Console.WriteLine("Too many wrong attempts.");
                    return;
                }
            }


            if (!PassedScreening()) return;

            NutriUser user;
            try
            {
                if (!hasPassword) account = UpgradeOldRecord(records);
                user = NutriUser.FromAccountLine(account);
            }
            catch (Exception)
            {
                Console.WriteLine("Your saved record is damaged and could not be loaded.");
                return;
            }

            if (!hasPassword) AccountStore.Save(user, account[9], "update");

            Console.WriteLine();
            Console.WriteLine("Welcome back, " + user.Name + "!");
            Console.WriteLine("Today is " + NutriUser.Stamp(DateTime.Now));
            user.ShowProgress();
            UserSession(user, user, account[9]);
        }

        static void NewProfile()
        {
            string name;
            do
            {
                Console.Write("Name: ");
                name = Console.ReadLine();
                if (name.Length == 0) Console.WriteLine("Error: name cannot be empty.");
            } while (name.Length == 0);

            if (AccountStore.Find(name).Count > 0)
            {
                Console.WriteLine("That name is already registered. Choose \"Returning user\" to log in.");
                return;
            }

            int age = ReadInt("Age", 1, 100);
            if (age < 18)
            {
                ShowBlockWarning("Users under 18 are not allowed.");
                return;
            }


            if (!PassedScreening()) return;

            string sex;
            do
            {
                Console.Write("Sex (M/F): ");
                sex = Console.ReadLine();
            } while (sex != "M" && sex != "F" && sex != "m" && sex != "f");

            double height = ReadDouble("Height in cm", 120, 250);
            double weight = ReadDouble("Weight in kg", 30, 300);
            int days = ReadInt("How many days in a week do you exercise ", 0, 7);

            NutriUser user;
            try
            {
                user = new NutriUser(name, age, sex, height, weight, days);
            }
            catch (InvalidInputException e)
            {
                Console.WriteLine("Error: " + e.Message);
                return;
            }


            Console.WriteLine();
            Console.WriteLine("Your BMI: {0:F1} -> {1}", user.Bmi(), user.Category());
            if (user.Age >= 65)
                Console.WriteLine("Your exercise plan will be GENTLE (shorter sessions, low impact, balance work).");
            else if (user.Age >= 30)
                Console.WriteLine("Filter applied (age 30+): your exercise plan uses LIGHTER WEIGHTS with more reps.");

            string[] options = new string[2];
            int count = 0;
            if (user.CanLose()) { options[count] = "lose"; count++; }
            if (user.CanGain()) { options[count] = "gain"; count++; }

            string chosen;
            if (count == 1)
            {
                chosen = options[0];
                Console.WriteLine("Based on your BMI, your available goal is: " + GoalName(chosen));
            }
            else
            {
                Console.WriteLine("Based on your BMI, you can choose:");
                for (int i = 0; i < count; i++)
                    Console.WriteLine("  " + (i + 1) + ") " + GoalName(options[i]));
                chosen = options[ReadInt("Choose goal", 1, count) - 1];
            }

            double lo, hi;
            if (chosen == "lose")
            {
                lo = Math.Ceiling(user.HealthyMinWeight() * 10) / 10;
                hi = Math.Floor((user.Weight - 0.5) * 10) / 10;
                if (lo > hi) lo = hi;
            }
            else
            {
                lo = Math.Floor((user.Weight + 0.5) * 10) / 10;
                double cap = user.Weight + 10;
                if (user.HealthyMaxWeight() < cap) cap = user.HealthyMaxWeight();
                if (cap < user.Weight + 1) cap = user.Weight + 1;
                hi = Math.Floor(cap * 10) / 10;
            }
            double goalWeight = ReadDouble("Target weight in kg", lo, hi);

            int deficit = 0;
            if (chosen == "lose")
            {
                int levels = user.MaxDeficit() / 250;
                int rec = user.RecommendedDeficit() / 250;
                string[] labels = { "Mild -250", "Moderate -500", "Aggressive -750", "Extreme -1000" };
                Console.WriteLine();
                Console.WriteLine("Choose your intensity (higher = faster loss but harder to follow):");
                for (int i = 0; i < levels; i++)
                {
                    Console.Write("  " + (i + 1) + ") " + labels[i] + " kcal/day");
                    if (i + 1 == rec) Console.Write("  <- recommended for you");
                    if (user.Age >= 30 && (i + 1) * 250 >= 750) Console.Write("  (fast loss raises gallstone risk)");
                    Console.WriteLine();
                }
                bool picked = false;
                while (!picked)
                {
                    deficit = ReadInt("Choose intensity", 1, levels) * 250;
                    picked = true;
                    if (deficit == 1000)
                    {
                        Console.WriteLine("DANGER: extreme deficit. Very hard to sustain and may be unsafe without supervision.");
                        if (!AskYesNo("Continue?")) picked = false;
                    }
                }
            }

            try
            {
                user.SetGoal(chosen, goalWeight, deficit);
            }
            catch (InvalidInputException e)
            {
                Console.WriteLine("Error: " + e.Message);
                return;
            }

            string password = CreatePassword();
            AccountStore.Save(user, password, "new");

            AppStats.UsersServed++;
            IReportable report = user;
            report.ShowReport();
            UserSession(user, report, password);
        }

        static void UserSession(NutriUser user, IReportable report, string password)
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine();
                Console.WriteLine("1) View plan  2) Log weight  3) View progress  4) Rate the app");
                Console.WriteLine("5) Food search  6) Prevention tips (age 30+)  7) Main menu");
                int c = ReadInt("Choose", 1, 7);

                if (c == 1)
                {
                    report.ShowReport();
                }
                else if (c == 2)
                {
                    double w = ReadDouble("Current weight in kg", 30, 300);
                    try
                    {
                        user.LogWeight(w);
                        AccountStore.Save(user, password, "update");
                        Console.WriteLine("Weight updated on " + NutriUser.Stamp(user.LastLogTime()));
                        user.ShowProgress();
                    }
                    catch (InvalidInputException e)
                    {
                        Console.WriteLine("Error: " + e.Message);
                    }
                }
                else if (c == 3)
                {
                    user.ShowProgress();
                }
                else if (c == 4)
                {
                    if (AppStats.FeedbackCount >= AppStats.Feedbacks.Length)
                    {
                        Console.WriteLine("Feedback list is full.");
                    }
                    else
                    {
                        int rating = ReadInt("Rate the app (1 = poor, 5 = excellent)", 1, 5);
                        Console.Write("Comment (optional): ");
                        string comment = Console.ReadLine();
                        AppStats.Feedbacks[AppStats.FeedbackCount] = new Feedback(user.Name, rating, comment);
                        AppStats.FeedbackCount++;
                        AppStats.Save(AppStats.Feedbacks[AppStats.FeedbackCount - 1]);
                        Console.WriteLine("Thank you for your feedback!");
                    }
                }
                else if (c == 5)
                {
                    FoodMenu();
                }
                else if (c == 6)
                {
                    user.ShowPrevention();
                }
                else
                {
                    back = true;
                }
            }
        }


        static void AddFoodByAdmin()
        {
            string name;
            do
            {
                Console.Write("Food name: ");
                name = Console.ReadLine();
                if (name == null) name = "";
                name = name.Trim();
                if (name.Length == 0) Console.WriteLine("Error: name cannot be empty.");
            } while (name.Length == 0);

            for (int i = 0; i < FoodDatabase.Categories.Length; i++)
                Console.WriteLine("  " + (i + 1) + ") " + FoodDatabase.Categories[i]);
            int group = ReadInt("Choose category", 1, FoodDatabase.Categories.Length) - 1;

            double serving = ReadDouble("Serving size in grams", 1, 2000);
            double protein = ReadDouble("Protein per 100 g", 0, 100);
            double carbs = ReadDouble("Carbs per 100 g", 0, 100);
            double fat = ReadDouble("Fat per 100 g", 0, 100);
            double fiber = ReadDouble("Fiber per 100 g", 0, 100);

            if (protein + carbs + fat > 100)
            {
                Console.WriteLine("Error: protein + carbs + fat cannot be more than 100 g per 100 g of food.");
                return;
            }

            Console.Write("Other names people may search (e.g. baboy, pig) - optional: ");
            string words = Console.ReadLine();
            if (words == null) words = "";

            FoodDatabase.AddCustom(name, group, serving, protein, carbs, fat, fiber, words);
            Console.WriteLine("Food added: " + name);
        }


        static string ReadPin()
        {
            string pin = "";
            ConsoleKeyInfo key = Console.ReadKey(true);

            while (key.Key != ConsoleKey.Enter)
            {
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (pin.Length > 0)
                    {
                        pin = pin.Substring(0, pin.Length - 1);
                        Console.Write("\b \b");
                    }
                }
                else if (key.KeyChar >= ' ')
                {
                    pin = pin + key.KeyChar;
                    Console.Write("*");
                }
                key = Console.ReadKey(true);
            }

            Console.WriteLine();
            return pin;
        }

        static void AdminMenu()
        {
            Admin admin = new Admin();
            bool loggedIn = false;
            for (int attempt = 1; attempt <= 3 && !loggedIn; attempt++)
            {
                Console.Write("Admin PIN: ");
                if (admin.Login(ReadPin()))
                {
                    loggedIn = true;
                }
                else
                {
                    Console.WriteLine("Wrong PIN (" + attempt + "/3).");
                }
            }

            if (!loggedIn)
            {
                Console.WriteLine("Too many wrong attempts.");
                return;
            }

            IReportable r = admin;
            bool back = false;
            while (!back)
            {
                Console.WriteLine();
                Console.WriteLine("ADMIN: 1) Feedback and missed food searches  2) Add a food  3) View saved users  4) Back");
                int c = ReadInt("Choose", 1, 4);
                if (c == 1) r.ShowReport();
                else if (c == 2) AddFoodByAdmin();
                else if (c == 3) AppStats.ShowUsers();
                else back = true;
            }
        }

        static void Main()
        {
            AppStats.Load();
            FoodDatabase.LoadCustom();
            Console.WriteLine("NutriLevel: Wellness Odyssey");
            Console.WriteLine("Not medical advice. Consult a doctor or registered dietitian.");
            bool running = true;
            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("1) New user  2) Returning user (log in)  3) Admin  4) Food search  5) Exit");
                int choice = ReadInt("Choose", 1, 5);

                if (choice == 1) NewProfile();
                else if (choice == 2) ReturningUser();
                else if (choice == 3) AdminMenu();
                else if (choice == 4) FoodMenu();
                else running = false;
            }
        }
    }
}
