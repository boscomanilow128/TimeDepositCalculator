using System;
using System.Windows.Forms;

namespace TimeDepositCalculator
{
    // This is the main form class for the Time Deposit Calculator application.
    // It inherits from the Form class provided by Windows Forms.
    // The "partial" keyword indicates that the class definition may be split across multiple files.
    // Form1 is the default name given by Visual Studio when creating a new form.
    public partial class Form1 : Form
    {
        // ==================== CLASS MEMBER VARIABLES ====================
        // Declare elements given by Windows Forms which we need in this application.

        // The keyword "private" means these variables are private for this class only.
        // You can technically omit the "private" keyword, as it's the default access level for class members.
        // However, including it explicitly improves code readability.
        private TextBox txtPrinciple;    // Textbox for user to enter the initial deposit amount
        private TextBox txtRate;         // Textbox for user to enter the annual interest rate
        private ComboBox cmbTerm;        // Dropdown list for selecting the deposit duration
        private Label lblResult;         // Label to display the calculation results

        // ==================== CONSTRUCTOR ====================
        // This is called automatically when a new Form1 object is created
        // Form represents a standard window in Windows applications
        public Form1()
        {
            InitializeComponent(); // Auto-generated method that initializes form components
                                   // WARNING: Do not remove this line - it's required by the designer

            SetupUI(); // Our custom method that creates and configures all the UI controls
        }

        // ==================== UI SETUP METHOD ====================
        // This method creates all the visual controls (labels, textboxes, buttons, etc.)
        // and adds them to the form
        private void SetupUI()
        {
            // Describing different UI elements below in a declarative manner

            // ===== FORM PROPERTIES =====
            // Configure the main window appearance
            this.Text = "Time Deposit Calculator";  // Sets the title shown in the window's title bar
            this.Width = 400;                       // Sets window width in pixels
            this.Height = 350;                      // Sets window height in pixels

            // ===== PRINCIPLE AMOUNT LABEL =====
            // Create a label that describes what the user should enter in the textbox next to it
            Label lblPrinciple = new Label()
            {
                Text = "Principle Amount ($):",  // The text displayed on the label
                Left = 20,                        // X-coordinate: 20 pixels from the left edge of the form
                Top = 20,                         // Y-coordinate: 20 pixels from the top edge of the form
                Width = 150                       // Width of the label in pixels
            };

            // ===== PRINCIPLE AMOUNT TEXTBOX =====
            // Create a textbox where the user enters the initial deposit amount
            txtPrinciple = new TextBox()
            {
                Left = 180,   // Positioned to the right of the label (20 + 150 + 10 pixel gap)
                Top = 20,     // Aligned with the label vertically
                Width = 150   // Width of the input box
            };

            // ===== INTEREST RATE LABEL =====
            // Label for the annual interest rate input
            Label lblRate = new Label()
            {
                Text = "Annual Interest Rate (%):",  // Describes the expected input format
                Left = 20,                            // Aligned with the label above
                Top = 60,                             // 40 pixels below the previous row (20 + 40)
                Width = 150                           // Same width as other labels for consistency
            };

            // ===== INTEREST RATE TEXTBOX =====
            // Textbox for entering the interest rate as a percentage (e.g., 5 for 5%)
            txtRate = new TextBox()
            {
                Left = 180,   // Aligned with the textbox above
                Top = 60,     // Aligned with its label
                Width = 150   // Consistent width with other textboxes
            };

            // ===== DEPOSIT TERM LABEL =====
            // Label for the deposit duration dropdown
            Label lblTerm = new Label()
            {
                Text = "Deposit Term:",  // Describes the dropdown selection
                Left = 20,               // Aligned with labels above
                Top = 100,               // 40 pixels below the previous row
                Width = 150              // Consistent width
            };

            // ===== DEPOSIT TERM DROPDOWN =====
            // ComboBox (dropdown list) for selecting how long the money will be deposited
            cmbTerm = new ComboBox()
            {
                Left = 180,  // Aligned with inputs above
                Top = 100,   // Aligned with its label
                Width = 150, // Consistent width

                // DropDownList style prevents users from typing custom values
                // They can only select from the predefined options
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            // Add the available term options to the dropdown
            // These strings must match exactly in the switch statement later
            cmbTerm.Items.AddRange(new string[] {
                "1 Day",      // Very short term deposit
                "1 Month",    // Short term
                "3 Months",   // Quarter year
                "6 Months",   // Half year
                "1 Year",     // Full year
                "2 Years"     // Long term
            });

            // Set the default selection to the first item (index 0 = "1 Day")
            // This prevents the dropdown from being empty when the form first loads
            cmbTerm.SelectedIndex = 0;

            // ===== CALCULATE BUTTON =====
            // Button that triggers the interest calculation when clicked
            Button btnCalculate = new Button()
            {
                Text = "Calculate",  // Text displayed on the button
                Left = 180,          // Aligned with the inputs above
                Top = 150,           // 50 pixels below the last input
                Width = 150,         // Same width as inputs
                Height = 30          // Taller than default for easier clicking
            };

            // Attach an event handler - when this button is clicked, 
            // the BtnCalculate_Click method will be executed
            // Other event handlers: MouseEnter, MouseLeave, KeyPress, TextChanged, etc.
            btnCalculate.Click += BtnCalculate_Click;

            // ===== RESULT LABEL =====
            // Label that displays the calculation results
            lblResult = new Label()
            {
                Text = "Total Amount: $0.00",  // Initial placeholder text
                Left = 20,                      // Aligned to the left like other labels
                Top = 200,                      // 50 pixels below the button
                Width = 350,                    // Wide enough to display multi-line results
                Height = 60,                    // Tall enough for 2 lines of text

                // Create a custom font that's larger and bold to make results stand out
                Font = new System.Drawing.Font("Arial", 12, System.Drawing.FontStyle.Bold)
            };

            // ===== ADD ALL CONTROLS TO THE FORM =====
            // Each control must be added to the form's Controls collection
            // or it won't be visible. The order here doesn't affect visual layering.
            this.Controls.Add(lblPrinciple);   // Add principle label
            this.Controls.Add(txtPrinciple);   // Add principle textbox
            this.Controls.Add(lblRate);        // Add rate label
            this.Controls.Add(txtRate);        // Add rate textbox
            this.Controls.Add(lblTerm);        // Add term label
            this.Controls.Add(cmbTerm);        // Add term dropdown
            this.Controls.Add(btnCalculate);   // Add calculate button
            this.Controls.Add(lblResult);      // Add result label
        }

        // ==================== CALCULATE BUTTON CLICK EVENT HANDLER ====================
        // This method is called automatically when the user clicks the Calculate button
        // Parameters: sender = the control that triggered the event (the button)
        //            e = event arguments (not used here)
        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            // Use try-catch to handle errors gracefully if the user enters invalid data
            try
            {
                // ===== GET INPUT VALUES =====
                // Parse the text from textboxes into decimal numbers
                // decimal.Parse converts a string to a decimal number
                // If the text isn't a valid number, it throws an exception (caught below)
                decimal principle = decimal.Parse(txtPrinciple.Text);  // Get the deposit amount
                decimal annualRate = decimal.Parse(txtRate.Text);      // Get the interest rate percentage

                // Get the selected term from the dropdown as a string
                // .ToString() converts the selected item object to its string representation
                string term = cmbTerm.SelectedItem.ToString();

                // ===== CONVERT PERCENTAGE TO DECIMAL =====
                // Users enter 5 to mean 5%, but calculations need 0.05
                // So we divide by 100: 5% ÷ 100 = 0.05
                decimal rateDecimal = annualRate / 100;

                // ===== CALCULATE TIME IN YEARS =====
                // Different terms need to be converted to years for the formula
                // The 'm' suffix indicates these are decimal literals (not double)
                decimal years = 0;  // Initialize the years variable

                // Use switch statement to determine years based on selected term
                // Each case must match exactly one of the strings we added to the ComboBox
                switch (term)
                {
                    case "1 Day":
                        years = 1m / 365m;  // 1 day = 1/365 of a year (approx 0.00274 years)
                        break;               // Exit the switch statement
                    case "1 Month":
                        years = 1m / 12m;   // 1 month = 1/12 of a year (approx 0.0833 years)
                        break;
                    case "3 Months":
                        years = 3m / 12m;   // 3 months = 3/12 = 0.25 years (quarter)
                        break;
                    case "6 Months":
                        years = 6m / 12m;   // 6 months = 6/12 = 0.5 years (half year)
                        break;
                    case "1 Year":
                        years = 1m;         // 1 year = 1 year (no conversion needed)
                        break;
                    case "2 Years":
                        years = 2m;         // 2 years = 2 years
                        break;
                }

                // ===== CALCULATE TOTAL AMOUNT USING SIMPLE INTEREST FORMULA =====
                // Formula: A = P(1 + rt)
                // Where: A = final amount
                //        P = principle (initial deposit)
                //        r = annual interest rate (as decimal)
                //        t = time in years
                //
                // Example: $1000 at 5% for 1 year
                // A = 1000 × (1 + 0.05 × 1) = 1000 × 1.05 = $1050
                decimal totalAmount = principle * (1 + rateDecimal * years);

                // Calculate just the interest earned (not including the original deposit)
                // Interest = Total Amount - Original Principle
                decimal interest = totalAmount - principle;

                // ===== DISPLAY RESULT =====
                // Update the result label with formatted output
                // $"..." is a string interpolation - allows embedding variables in the string
                // {totalAmount:N2} formats the number with commas and 2 decimal places
                // \n creates a new line
                lblResult.Text = $"Total Amount: ${totalAmount:N2}\nInterest Earned: ${interest:N2}";

                // Example output:
                // Total Amount: $1,050.00
                // Interest Earned: $50.00
            }
            catch (Exception)
            {
                // ===== ERROR HANDLING =====
                // This catch block executes if ANY exception occurs in the try block
                // Most likely causes:
                // - User entered text instead of numbers
                // - User left a field empty
                // - User entered invalid characters

                // Show a friendly error message dialog box
                MessageBox.Show(
                    "Please enter valid numbers for principle and interest rate.",  // Message text
                    "Input Error"  // Dialog title
                );

                // After the user clicks OK on the message box, the method ends
                // and the form remains open for the user to correct their input
            }
        }
    }
}