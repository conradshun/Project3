using System;
using System.Data;
using System.Globalization;

namespace EVBreakEven
{
    class Program
    {
        const double Tolerance = 0.000001;
        const int MaxIterations = 100;

        static void Main(string[] args)
        {
            string again;

            do
            {
                Console.WriteLine("Conrad Nestor Mativo & Wmffre Kyle Requieron");
                Console.WriteLine("==============================================");
                Console.WriteLine("     EV CHARGING BREAK-EVEN CALCULATOR");
                Console.WriteLine("            (Bisection Method)");
                Console.WriteLine("==============================================");
                Console.WriteLine("Use x for charging use (kWh or sessions).");
                Console.WriteLine("Operators: + - * /");
                Console.WriteLine();

                string revenue = ReadEquation("Revenue equation        R(x) = ");
                string cost = ReadEquation("Operating-cost equation C(x) = ");
                double lower = ReadNumber("Lower charging-use bound     = ", 0);
                double upper = ReadNumber("Upper charging-use bound     = ", 0);

                while (upper <= lower)
                {
                    Console.WriteLine("Upper bound must be greater than the lower bound.");
                    upper = ReadNumber("Upper charging-use bound     = ", 0);
                }

                try
                {
                    Bisection(revenue, cost, lower, upper);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }

                Console.WriteLine();
                Console.Write("Solve another problem? (y/n): ");
                again = ReadText().ToLower();
                Console.WriteLine();
            }
            while (again == "y");
        }

        // Computes the value of an equation at a given x.
        static double Evaluate(string equation, double x)
        {
            DataTable table = new DataTable();
            table.Locale = CultureInfo.InvariantCulture;
            table.Columns.Add("x", typeof(double));
            table.Columns.Add("y", typeof(double), equation);
            table.Rows.Add(x);

            double y = Convert.ToDouble(table.Rows[0]["y"]);

            if (double.IsNaN(y) || double.IsInfinity(y))
                throw new ArithmeticException("The equation is undefined at x = " + x);

            return y;
        }

        // Finds x where R(x) - C(x) = 0 using the Bisection method.
        static void Bisection(string revenue, string cost, double lower, double upper)
        {
            double fLower = Evaluate(revenue, lower) - Evaluate(cost, lower);
            double fUpper = Evaluate(revenue, upper) - Evaluate(cost, upper);

            // A bound may already be the break-even point.
            if (fLower == 0)
            {
                ShowResult(revenue, cost, lower);
                return;
            }
            if (fUpper == 0)
            {
                ShowResult(revenue, cost, upper);
                return;
            }

            // The signs at the two bounds must be different.
            if (Math.Sign(fLower) == Math.Sign(fUpper))
            {
                Console.WriteLine();
                Console.WriteLine("STATUS: No root found in the selected range.");
                if (fLower > 0)
                    Console.WriteLine("Revenue is higher than cost at both bounds (profit).");
                else
                    Console.WriteLine("Cost is higher than revenue at both bounds (loss).");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("{0,4} {1,15} {2,15} {3,15} {4,15}", "Iter", "Lower", "Upper", "Midpoint", "R - C");

            double mid = lower;

            for (int i = 1; i <= MaxIterations; i++)
            {
                mid = (lower + upper) / 2;
                double fMid = Evaluate(revenue, mid) - Evaluate(cost, mid);

                Console.WriteLine("{0,4} {1,15:F6} {2,15:F6} {3,15:F6} {4,15:F6}", i, lower, upper, mid, fMid);

                // Stop when the root is exact or the interval is small enough.
                if (fMid == 0 || (upper - lower) / 2 < Tolerance)
                    break;

                // Keep the half where the sign changes.
                if (Math.Sign(fMid) == Math.Sign(fLower))
                {
                    lower = mid;
                    fLower = fMid;
                }
                else
                {
                    upper = mid;
                }
            }

            // R - C can change sign by jumping (e.g. division by zero) without being zero.
            if (Math.Abs(Evaluate(revenue, mid) - Evaluate(cost, mid)) > 1)
            {
                Console.WriteLine();
                Console.WriteLine("STATUS: No root found in the selected range.");
                Console.WriteLine("The equations jump near x = " + mid.ToString("F4") + " and never meet there.");
                return;
            }

            ShowResult(revenue, cost, mid);
        }

        static void ShowResult(string revenue, string cost, double x)
        {
            Console.WriteLine();
            Console.WriteLine("STATUS: Break-even point found.");
            Console.WriteLine("Break-even charging use : {0:F4} kWh or sessions", x);
            Console.WriteLine("Revenue at this level   : {0:F2}", Evaluate(revenue, x));
            Console.WriteLine("Cost at this level      : {0:F2}", Evaluate(cost, x));
        }

        // Asks for an equation until a valid one is entered.
        static string ReadEquation(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string equation = ReadText();

                try
                {
                    Evaluate(equation, 1.5);
                    return equation;
                }
                catch (ArithmeticException)
                {
                    return equation;   // valid format, only undefined at the test value
                }
                catch (Exception)
                {
                    Console.WriteLine("Invalid equation. Use x, numbers and + - * / ( ).");
                }
            }
        }

        // Asks for a number until a valid one (not below minimum) is entered.
        static double ReadNumber(string prompt, double minimum)
        {
            while (true)
            {
                Console.Write(prompt);
                double value;

                if (double.TryParse(ReadText(), NumberStyles.Float, CultureInfo.InvariantCulture, out value)
                    && value >= minimum && !double.IsInfinity(value))
                    return value;

                Console.WriteLine("Invalid input. Enter a number that is " + minimum + " or higher.");
            }
        }

        // Reads one line; closes the program if there is no more input.
        static string ReadText()
        {
            string line = Console.ReadLine();

            if (line == null)
                Environment.Exit(0);

            return line.Trim();
        }
    }
}