namespace Assignment1
{
    partial class FormMenuList
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.grpFood = new System.Windows.Forms.GroupBox();
            this.chkDessert = new System.Windows.Forms.CheckBox();
            this.chkButtonBurger = new System.Windows.Forms.CheckBox();
            this.chkSalad = new System.Windows.Forms.CheckBox();
            this.chkBurger = new System.Windows.Forms.CheckBox();
            this.chkAppetizers = new System.Windows.Forms.CheckBox();
            this.grpHot = new System.Windows.Forms.GroupBox();
            this.clbHotDrinks = new System.Windows.Forms.CheckedListBox();
            this.grpIced = new System.Windows.Forms.GroupBox();
            this.clbIcedDrinks = new System.Windows.Forms.CheckedListBox();
            this.lstHotDrink = new System.Windows.Forms.ListBox();
            this.lstIcedDrink = new System.Windows.Forms.ListBox();
            this.lstFoodItem = new System.Windows.Forms.ListBox();
            this.btnGetFood = new System.Windows.Forms.Button();
            this.btnGetIced = new System.Windows.Forms.Button();
            this.btnGetHot = new System.Windows.Forms.Button();
            this.btnCheckout = new System.Windows.Forms.Button();
            this.grpFood.SuspendLayout();
            this.grpHot.SuspendLayout();
            this.grpIced.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpFood
            // 
            this.grpFood.Controls.Add(this.chkDessert);
            this.grpFood.Controls.Add(this.chkButtonBurger);
            this.grpFood.Controls.Add(this.chkSalad);
            this.grpFood.Controls.Add(this.chkBurger);
            this.grpFood.Controls.Add(this.chkAppetizers);
            this.grpFood.Location = new System.Drawing.Point(24, 12);
            this.grpFood.Name = "grpFood";
            this.grpFood.Size = new System.Drawing.Size(750, 158);
            this.grpFood.TabIndex = 0;
            this.grpFood.TabStop = false;
            this.grpFood.Text = "Food Menu";
            // 
            // chkDessert
            // 
            this.chkDessert.AutoSize = true;
            this.chkDessert.Location = new System.Drawing.Point(6, 125);
            this.chkDessert.Name = "chkDessert";
            this.chkDessert.Size = new System.Drawing.Size(772, 20);
            this.chkDessert.TabIndex = 4;
            this.chkDessert.Text = "Dialog Dessert           - A layered cake that reveals different flavors with eac" +
    "h slice, similar to how a dialog box presents options.";
            this.chkDessert.UseVisualStyleBackColor = true;
            // 
            // chkButtonBurger
            // 
            this.chkButtonBurger.AutoSize = true;
            this.chkButtonBurger.Location = new System.Drawing.Point(6, 99);
            this.chkButtonBurger.Name = "chkButtonBurger";
            this.chkButtonBurger.Size = new System.Drawing.Size(585, 20);
            this.chkButtonBurger.TabIndex = 3;
            this.chkButtonBurger.Text = "Button Burger              - A burger with layers of ingredients stacked like but" +
    "tons in a user interface";
            this.chkButtonBurger.UseVisualStyleBackColor = true;
            // 
            // chkSalad
            // 
            this.chkSalad.AutoSize = true;
            this.chkSalad.Location = new System.Drawing.Point(6, 73);
            this.chkSalad.Name = "chkSalad";
            this.chkSalad.Size = new System.Drawing.Size(754, 20);
            this.chkSalad.TabIndex = 2;
            this.chkSalad.Text = "Exceptionally Salad - A mixed greens with salad with a variety of toppings, serve" +
    "d with a tangy/dressing, Handle it with care!";
            this.chkSalad.UseVisualStyleBackColor = true;
            // 
            // chkBurger
            // 
            this.chkBurger.AutoSize = true;
            this.chkBurger.Location = new System.Drawing.Point(6, 47);
            this.chkBurger.Name = "chkBurger";
            this.chkBurger.Size = new System.Drawing.Size(553, 20);
            this.chkBurger.TabIndex = 1;
            this.chkBurger.Text = "Classy Burger             - A gourmet burger with all the fixings, encapsulated i" +
    "n a toasted bun.";
            this.chkBurger.UseVisualStyleBackColor = true;
            // 
            // chkAppetizers
            // 
            this.chkAppetizers.AutoSize = true;
            this.chkAppetizers.Location = new System.Drawing.Point(6, 21);
            this.chkAppetizers.Name = "chkAppetizers";
            this.chkAppetizers.Size = new System.Drawing.Size(399, 20);
            this.chkAppetizers.TabIndex = 0;
            this.chkAppetizers.Text = "Array of Appetizers   -  A platter featuring a variety of small bites";
            this.chkAppetizers.UseVisualStyleBackColor = true;
            // 
            // grpHot
            // 
            this.grpHot.Controls.Add(this.clbHotDrinks);
            this.grpHot.Location = new System.Drawing.Point(500, 194);
            this.grpHot.Name = "grpHot";
            this.grpHot.Size = new System.Drawing.Size(274, 108);
            this.grpHot.TabIndex = 1;
            this.grpHot.TabStop = false;
            this.grpHot.Text = "Drink Menu (Hot)";
            // 
            // clbHotDrinks
            // 
            this.clbHotDrinks.FormattingEnabled = true;
            this.clbHotDrinks.Items.AddRange(new object[] {
            "GUI Mocha",
            "See Sharp",
            "Java Jolts",
            "C++ Cold Brew"});
            this.clbHotDrinks.Location = new System.Drawing.Point(15, 21);
            this.clbHotDrinks.Name = "clbHotDrinks";
            this.clbHotDrinks.ScrollAlwaysVisible = true;
            this.clbHotDrinks.Size = new System.Drawing.Size(206, 72);
            this.clbHotDrinks.TabIndex = 0;
            // 
            // grpIced
            // 
            this.grpIced.Controls.Add(this.clbIcedDrinks);
            this.grpIced.Location = new System.Drawing.Point(183, 194);
            this.grpIced.Name = "grpIced";
            this.grpIced.Size = new System.Drawing.Size(280, 108);
            this.grpIced.TabIndex = 2;
            this.grpIced.TabStop = false;
            this.grpIced.Text = "Drink Menu (Iced)";
            this.grpIced.Enter += new System.EventHandler(this.grpIced_Enter);
            // 
            // clbIcedDrinks
            // 
            this.clbIcedDrinks.FormattingEnabled = true;
            this.clbIcedDrinks.Items.AddRange(new object[] {
            "Null Pointer Punch",
            "Async Lemonda",
            "Lambda Latte",
            "LINQ Berries"});
            this.clbIcedDrinks.Location = new System.Drawing.Point(7, 22);
            this.clbIcedDrinks.Name = "clbIcedDrinks";
            this.clbIcedDrinks.ScrollAlwaysVisible = true;
            this.clbIcedDrinks.Size = new System.Drawing.Size(189, 72);
            this.clbIcedDrinks.TabIndex = 0;
            // 
            // lstHotDrink
            // 
            this.lstHotDrink.FormattingEnabled = true;
            this.lstHotDrink.ItemHeight = 16;
            this.lstHotDrink.Location = new System.Drawing.Point(326, 308);
            this.lstHotDrink.Name = "lstHotDrink";
            this.lstHotDrink.Size = new System.Drawing.Size(137, 84);
            this.lstHotDrink.TabIndex = 3;
            // 
            // lstIcedDrink
            // 
            this.lstIcedDrink.FormattingEnabled = true;
            this.lstIcedDrink.ItemHeight = 16;
            this.lstIcedDrink.Location = new System.Drawing.Point(637, 308);
            this.lstIcedDrink.Name = "lstIcedDrink";
            this.lstIcedDrink.Size = new System.Drawing.Size(137, 84);
            this.lstIcedDrink.TabIndex = 4;
            // 
            // lstFoodItem
            // 
            this.lstFoodItem.FormattingEnabled = true;
            this.lstFoodItem.ItemHeight = 16;
            this.lstFoodItem.Location = new System.Drawing.Point(12, 260);
            this.lstFoodItem.Name = "lstFoodItem";
            this.lstFoodItem.Size = new System.Drawing.Size(137, 132);
            this.lstFoodItem.TabIndex = 5;
            // 
            // btnGetFood
            // 
            this.btnGetFood.Location = new System.Drawing.Point(12, 231);
            this.btnGetFood.Name = "btnGetFood";
            this.btnGetFood.Size = new System.Drawing.Size(107, 23);
            this.btnGetFood.TabIndex = 6;
            this.btnGetFood.Text = "Get Food Item";
            this.btnGetFood.UseVisualStyleBackColor = true;
            this.btnGetFood.Click += new System.EventHandler(this.btnGetFood_Click);
            // 
            // btnGetIced
            // 
            this.btnGetIced.Location = new System.Drawing.Point(189, 308);
            this.btnGetIced.Name = "btnGetIced";
            this.btnGetIced.Size = new System.Drawing.Size(131, 23);
            this.btnGetIced.TabIndex = 7;
            this.btnGetIced.Text = "Get Iced Drink Item";
            this.btnGetIced.UseVisualStyleBackColor = true;
            this.btnGetIced.Click += new System.EventHandler(this.btnGetIced_Click);
            // 
            // btnGetHot
            // 
            this.btnGetHot.Location = new System.Drawing.Point(494, 308);
            this.btnGetHot.Name = "btnGetHot";
            this.btnGetHot.Size = new System.Drawing.Size(137, 23);
            this.btnGetHot.TabIndex = 8;
            this.btnGetHot.Text = "Get Hot Drink Item";
            this.btnGetHot.UseVisualStyleBackColor = true;
            this.btnGetHot.Click += new System.EventHandler(this.btnGetHot_Click);
            // 
            // btnCheckout
            // 
            this.btnCheckout.Location = new System.Drawing.Point(663, 415);
            this.btnCheckout.Name = "btnCheckout";
            this.btnCheckout.Size = new System.Drawing.Size(100, 23);
            this.btnCheckout.TabIndex = 9;
            this.btnCheckout.Text = "Checkout";
            this.btnCheckout.UseVisualStyleBackColor = true;
            this.btnCheckout.Click += new System.EventHandler(this.btnCheckout_Click);
            // 
            // FormMenuList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnCheckout);
            this.Controls.Add(this.btnGetHot);
            this.Controls.Add(this.btnGetIced);
            this.Controls.Add(this.btnGetFood);
            this.Controls.Add(this.lstFoodItem);
            this.Controls.Add(this.lstIcedDrink);
            this.Controls.Add(this.lstHotDrink);
            this.Controls.Add(this.grpIced);
            this.Controls.Add(this.grpHot);
            this.Controls.Add(this.grpFood);
            this.Name = "FormMenuList";
            this.Text = "FormMenuList";
            this.Load += new System.EventHandler(this.FormMenuList_Load);
            this.grpFood.ResumeLayout(false);
            this.grpFood.PerformLayout();
            this.grpHot.ResumeLayout(false);
            this.grpIced.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpFood;
        private System.Windows.Forms.CheckBox chkDessert;
        private System.Windows.Forms.CheckBox chkButtonBurger;
        private System.Windows.Forms.CheckBox chkSalad;
        private System.Windows.Forms.CheckBox chkBurger;
        private System.Windows.Forms.CheckBox chkAppetizers;
        private System.Windows.Forms.GroupBox grpHot;
        private System.Windows.Forms.CheckedListBox clbHotDrinks;
        private System.Windows.Forms.GroupBox grpIced;
        private System.Windows.Forms.CheckedListBox clbIcedDrinks;
        private System.Windows.Forms.ListBox lstHotDrink;
        private System.Windows.Forms.ListBox lstIcedDrink;
        private System.Windows.Forms.ListBox lstFoodItem;
        private System.Windows.Forms.Button btnGetFood;
        private System.Windows.Forms.Button btnGetIced;
        private System.Windows.Forms.Button btnGetHot;
        private System.Windows.Forms.Button btnCheckout;
    }
}