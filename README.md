# IntroToCSharp_Maningo

Name: Gabriel C. Maningo
Program & Block: BSIT 3.2


Task Description:
  This activity focuses on developing a console-based C# program for Codac Logistics. The system tracks a driver’s weekly fuel expenses and delivery performance for a 5-day work week. 
  It collects driver information, validates distance input, calculates total and average fuel costs, evaluates efficiency, and generates a formatted audit report. The goal of this task is to apply core C# concepts such as data types, arrays, loops, conditional statements, and input validation in one complete and functional program.

Features:
• Collects driver profile information (name and weekly fuel budget)
• Validates total distance traveled using range checking
• Stores 5-day fuel expenses using an array
• Automatically computes total and average fuel cost
• Calculates fuel efficiency based on distance and fuel spent
• Classifies efficiency using decision logic
• Checks if the driver stayed within the weekly budget
• Displays a clear and formatted weekly audit report

Technical Details:

Data Types Used:
string - for driver’s name
decimal - for fuel budget and expenses (accurate for money)
double - for total distance and efficiency calculation
bool - to check if budget was exceeded
int - for loop counters

Loops Used:
1. while Loop
  It keeps asking for input until the value is within 1.0 to 5000.0 km. This ensures reliable and correct user input.

2. for Loop
  Since the number of days is fixed (5 days), a for loop is appropriate and efficient. It is used to collect daily fuel expenses and display the 5-day breakdown in the report.

3. if-else Statement
  It clearly determines whether the driver’s performance is high, standard, or low.

How to Use:
1. Run the program.
2. Enter the driver’s full name.
3. Enter the weekly fuel budget.
4. Enter the total distance traveled (must be between 1 and 5000 km).
5. Enter fuel expenses for each of the 5 days.
6. Review the audit report displayed at the end.



