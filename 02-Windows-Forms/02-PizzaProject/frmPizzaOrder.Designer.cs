namespace _02_PizzaProject
{
    partial class frmPizzaOrder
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPizzaOrder));
            this.lblTitle = new System.Windows.Forms.Label();
            this.gbPizzaSize = new System.Windows.Forms.GroupBox();
            this.lblQuantityTitle = new System.Windows.Forms.Label();
            this.nudQuantity = new System.Windows.Forms.NumericUpDown();
            this.rbLargeSize = new System.Windows.Forms.RadioButton();
            this.rbMediumSize = new System.Windows.Forms.RadioButton();
            this.rbSmallSize = new System.Windows.Forms.RadioButton();
            this.gbCrustType = new System.Windows.Forms.GroupBox();
            this.rbThickCrust = new System.Windows.Forms.RadioButton();
            this.rbThinCrust = new System.Windows.Forms.RadioButton();
            this.gbToppings = new System.Windows.Forms.GroupBox();
            this.chkGreenPeppers = new System.Windows.Forms.CheckBox();
            this.chkTomatoes = new System.Windows.Forms.CheckBox();
            this.chkOlives = new System.Windows.Forms.CheckBox();
            this.chkMushrooms = new System.Windows.Forms.CheckBox();
            this.chkOnion = new System.Windows.Forms.CheckBox();
            this.chkExtraCheese = new System.Windows.Forms.CheckBox();
            this.gbWhereToEat = new System.Windows.Forms.GroupBox();
            this.rbTakeOut = new System.Windows.Forms.RadioButton();
            this.rbEatIn = new System.Windows.Forms.RadioButton();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnShowDiscounts = new System.Windows.Forms.Button();
            this.btnOrderPizza = new System.Windows.Forms.Button();
            this.btnResetForm = new System.Windows.Forms.Button();
            this.gbOrderSummary = new System.Windows.Forms.GroupBox();
            this.lblChosenQuantity = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblSizeTitle = new System.Windows.Forms.Label();
            this.lblChosenCrust = new System.Windows.Forms.Label();
            this.lblChosenWhereToEat = new System.Windows.Forms.Label();
            this.lblTotalPrice = new System.Windows.Forms.Label();
            this.lblTotalPriceTitle = new System.Windows.Forms.Label();
            this.lblWhereToEatTitle = new System.Windows.Forms.Label();
            this.lblCrustTitle = new System.Windows.Forms.Label();
            this.lblChosenToppings = new System.Windows.Forms.Label();
            this.lblChosenSize = new System.Windows.Forms.Label();
            this.lblToppingTitle = new System.Windows.Forms.Label();
            this.pbPizzaLogo = new System.Windows.Forms.PictureBox();
            this.lblDiscounts = new System.Windows.Forms.Label();
            this.gbPizzaSize.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).BeginInit();
            this.gbCrustType.SuspendLayout();
            this.gbToppings.SuspendLayout();
            this.gbWhereToEat.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.gbOrderSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbPizzaLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(312, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(291, 47);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Make Your Pizza";
            // 
            // gbPizzaSize
            // 
            this.gbPizzaSize.Controls.Add(this.lblQuantityTitle);
            this.gbPizzaSize.Controls.Add(this.nudQuantity);
            this.gbPizzaSize.Controls.Add(this.rbLargeSize);
            this.gbPizzaSize.Controls.Add(this.rbMediumSize);
            this.gbPizzaSize.Controls.Add(this.rbSmallSize);
            this.gbPizzaSize.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbPizzaSize.ForeColor = System.Drawing.Color.Black;
            this.gbPizzaSize.Location = new System.Drawing.Point(54, 126);
            this.gbPizzaSize.Name = "gbPizzaSize";
            this.gbPizzaSize.Size = new System.Drawing.Size(163, 172);
            this.gbPizzaSize.TabIndex = 1;
            this.gbPizzaSize.TabStop = false;
            this.gbPizzaSize.Text = "Size and Quantity:";
            // 
            // lblQuantityTitle
            // 
            this.lblQuantityTitle.AutoSize = true;
            this.lblQuantityTitle.Location = new System.Drawing.Point(89, 39);
            this.lblQuantityTitle.Name = "lblQuantityTitle";
            this.lblQuantityTitle.Size = new System.Drawing.Size(73, 21);
            this.lblQuantityTitle.TabIndex = 12;
            this.lblQuantityTitle.Text = "Quantity:";
            // 
            // nudQuantity
            // 
            this.nudQuantity.Location = new System.Drawing.Point(103, 76);
            this.nudQuantity.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudQuantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudQuantity.Name = "nudQuantity";
            this.nudQuantity.Size = new System.Drawing.Size(54, 29);
            this.nudQuantity.TabIndex = 11;
            this.nudQuantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudQuantity.ValueChanged += new System.EventHandler(this.nudQuantityNumber_ValueChanged);
            // 
            // rbLargeSize
            // 
            this.rbLargeSize.AutoSize = true;
            this.rbLargeSize.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbLargeSize.ForeColor = System.Drawing.Color.SaddleBrown;
            this.rbLargeSize.Location = new System.Drawing.Point(7, 125);
            this.rbLargeSize.Name = "rbLargeSize";
            this.rbLargeSize.Size = new System.Drawing.Size(61, 20);
            this.rbLargeSize.TabIndex = 2;
            this.rbLargeSize.TabStop = true;
            this.rbLargeSize.Tag = "40";
            this.rbLargeSize.Text = "Large";
            this.rbLargeSize.UseVisualStyleBackColor = true;
            this.rbLargeSize.CheckedChanged += new System.EventHandler(this.Size_CheckedChanged);
            // 
            // rbMediumSize
            // 
            this.rbMediumSize.AutoSize = true;
            this.rbMediumSize.Checked = true;
            this.rbMediumSize.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbMediumSize.ForeColor = System.Drawing.Color.SaddleBrown;
            this.rbMediumSize.Location = new System.Drawing.Point(6, 82);
            this.rbMediumSize.Name = "rbMediumSize";
            this.rbMediumSize.Size = new System.Drawing.Size(74, 20);
            this.rbMediumSize.TabIndex = 1;
            this.rbMediumSize.TabStop = true;
            this.rbMediumSize.Tag = "30";
            this.rbMediumSize.Text = "Medium";
            this.rbMediumSize.UseVisualStyleBackColor = true;
            this.rbMediumSize.CheckedChanged += new System.EventHandler(this.Size_CheckedChanged);
            // 
            // rbSmallSize
            // 
            this.rbSmallSize.AutoSize = true;
            this.rbSmallSize.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbSmallSize.ForeColor = System.Drawing.Color.SaddleBrown;
            this.rbSmallSize.Location = new System.Drawing.Point(6, 39);
            this.rbSmallSize.Name = "rbSmallSize";
            this.rbSmallSize.Size = new System.Drawing.Size(59, 20);
            this.rbSmallSize.TabIndex = 0;
            this.rbSmallSize.TabStop = true;
            this.rbSmallSize.Tag = "20";
            this.rbSmallSize.Text = "Small";
            this.rbSmallSize.UseVisualStyleBackColor = true;
            this.rbSmallSize.CheckedChanged += new System.EventHandler(this.Size_CheckedChanged);
            // 
            // gbCrustType
            // 
            this.gbCrustType.Controls.Add(this.rbThickCrust);
            this.gbCrustType.Controls.Add(this.rbThinCrust);
            this.gbCrustType.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbCrustType.ForeColor = System.Drawing.Color.Black;
            this.gbCrustType.Location = new System.Drawing.Point(53, 319);
            this.gbCrustType.Name = "gbCrustType";
            this.gbCrustType.Size = new System.Drawing.Size(163, 114);
            this.gbCrustType.TabIndex = 2;
            this.gbCrustType.TabStop = false;
            this.gbCrustType.Text = "Crust Type:";
            // 
            // rbThickCrust
            // 
            this.rbThickCrust.AutoSize = true;
            this.rbThickCrust.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbThickCrust.ForeColor = System.Drawing.Color.SaddleBrown;
            this.rbThickCrust.Location = new System.Drawing.Point(29, 80);
            this.rbThickCrust.Name = "rbThickCrust";
            this.rbThickCrust.Size = new System.Drawing.Size(100, 20);
            this.rbThickCrust.TabIndex = 2;
            this.rbThickCrust.TabStop = true;
            this.rbThickCrust.Tag = "10";
            this.rbThickCrust.Text = "Thick Crust";
            this.rbThickCrust.UseVisualStyleBackColor = true;
            this.rbThickCrust.CheckedChanged += new System.EventHandler(this.Crust_CheckedChanged);
            // 
            // rbThinCrust
            // 
            this.rbThinCrust.AutoSize = true;
            this.rbThinCrust.Checked = true;
            this.rbThinCrust.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbThinCrust.ForeColor = System.Drawing.Color.SaddleBrown;
            this.rbThinCrust.Location = new System.Drawing.Point(29, 44);
            this.rbThinCrust.Name = "rbThinCrust";
            this.rbThinCrust.Size = new System.Drawing.Size(93, 20);
            this.rbThinCrust.TabIndex = 1;
            this.rbThinCrust.TabStop = true;
            this.rbThinCrust.Tag = "0";
            this.rbThinCrust.Text = "Thin Crust";
            this.rbThinCrust.UseVisualStyleBackColor = true;
            this.rbThinCrust.CheckedChanged += new System.EventHandler(this.Crust_CheckedChanged);
            // 
            // gbToppings
            // 
            this.gbToppings.Controls.Add(this.chkGreenPeppers);
            this.gbToppings.Controls.Add(this.chkTomatoes);
            this.gbToppings.Controls.Add(this.chkOlives);
            this.gbToppings.Controls.Add(this.chkMushrooms);
            this.gbToppings.Controls.Add(this.chkOnion);
            this.gbToppings.Controls.Add(this.chkExtraCheese);
            this.gbToppings.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbToppings.ForeColor = System.Drawing.Color.Black;
            this.gbToppings.Location = new System.Drawing.Point(322, 119);
            this.gbToppings.Name = "gbToppings";
            this.gbToppings.Size = new System.Drawing.Size(246, 171);
            this.gbToppings.TabIndex = 3;
            this.gbToppings.TabStop = false;
            this.gbToppings.Text = "Toppings:";
            // 
            // chkGreenPeppers
            // 
            this.chkGreenPeppers.AutoSize = true;
            this.chkGreenPeppers.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkGreenPeppers.ForeColor = System.Drawing.Color.SaddleBrown;
            this.chkGreenPeppers.Location = new System.Drawing.Point(126, 122);
            this.chkGreenPeppers.Name = "chkGreenPeppers";
            this.chkGreenPeppers.Size = new System.Drawing.Size(114, 21);
            this.chkGreenPeppers.TabIndex = 5;
            this.chkGreenPeppers.Tag = "5";
            this.chkGreenPeppers.Text = "Green Peppers";
            this.chkGreenPeppers.UseVisualStyleBackColor = true;
            this.chkGreenPeppers.CheckedChanged += new System.EventHandler(this.Toppings_CheckedChanged);
            // 
            // chkTomatoes
            // 
            this.chkTomatoes.AutoSize = true;
            this.chkTomatoes.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkTomatoes.ForeColor = System.Drawing.Color.SaddleBrown;
            this.chkTomatoes.Location = new System.Drawing.Point(15, 124);
            this.chkTomatoes.Name = "chkTomatoes";
            this.chkTomatoes.Size = new System.Drawing.Size(84, 21);
            this.chkTomatoes.TabIndex = 4;
            this.chkTomatoes.Tag = "5";
            this.chkTomatoes.Text = "Tomatoes";
            this.chkTomatoes.UseVisualStyleBackColor = true;
            this.chkTomatoes.CheckedChanged += new System.EventHandler(this.Toppings_CheckedChanged);
            // 
            // chkOlives
            // 
            this.chkOlives.AutoSize = true;
            this.chkOlives.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkOlives.ForeColor = System.Drawing.Color.SaddleBrown;
            this.chkOlives.Location = new System.Drawing.Point(132, 81);
            this.chkOlives.Name = "chkOlives";
            this.chkOlives.Size = new System.Drawing.Size(62, 21);
            this.chkOlives.TabIndex = 3;
            this.chkOlives.Tag = "5";
            this.chkOlives.Text = "Olives";
            this.chkOlives.UseVisualStyleBackColor = true;
            this.chkOlives.CheckedChanged += new System.EventHandler(this.Toppings_CheckedChanged);
            // 
            // chkMushrooms
            // 
            this.chkMushrooms.AutoSize = true;
            this.chkMushrooms.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkMushrooms.ForeColor = System.Drawing.Color.SaddleBrown;
            this.chkMushrooms.Location = new System.Drawing.Point(15, 81);
            this.chkMushrooms.Name = "chkMushrooms";
            this.chkMushrooms.Size = new System.Drawing.Size(97, 21);
            this.chkMushrooms.TabIndex = 2;
            this.chkMushrooms.Tag = "5";
            this.chkMushrooms.Text = "Mushrooms";
            this.chkMushrooms.UseVisualStyleBackColor = true;
            this.chkMushrooms.CheckedChanged += new System.EventHandler(this.Toppings_CheckedChanged);
            // 
            // chkOnion
            // 
            this.chkOnion.AutoSize = true;
            this.chkOnion.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkOnion.ForeColor = System.Drawing.Color.SaddleBrown;
            this.chkOnion.Location = new System.Drawing.Point(132, 39);
            this.chkOnion.Name = "chkOnion";
            this.chkOnion.Size = new System.Drawing.Size(62, 21);
            this.chkOnion.TabIndex = 1;
            this.chkOnion.Tag = "5";
            this.chkOnion.Text = "Onion";
            this.chkOnion.UseVisualStyleBackColor = true;
            this.chkOnion.CheckedChanged += new System.EventHandler(this.Toppings_CheckedChanged);
            // 
            // chkExtraCheese
            // 
            this.chkExtraCheese.AutoSize = true;
            this.chkExtraCheese.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkExtraCheese.ForeColor = System.Drawing.Color.SaddleBrown;
            this.chkExtraCheese.Location = new System.Drawing.Point(15, 38);
            this.chkExtraCheese.Name = "chkExtraCheese";
            this.chkExtraCheese.Size = new System.Drawing.Size(102, 21);
            this.chkExtraCheese.TabIndex = 0;
            this.chkExtraCheese.Tag = "5";
            this.chkExtraCheese.Text = "Extra Cheese";
            this.chkExtraCheese.UseVisualStyleBackColor = true;
            this.chkExtraCheese.CheckedChanged += new System.EventHandler(this.Toppings_CheckedChanged);
            // 
            // gbWhereToEat
            // 
            this.gbWhereToEat.Controls.Add(this.rbTakeOut);
            this.gbWhereToEat.Controls.Add(this.rbEatIn);
            this.gbWhereToEat.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbWhereToEat.ForeColor = System.Drawing.Color.Black;
            this.gbWhereToEat.Location = new System.Drawing.Point(322, 311);
            this.gbWhereToEat.Name = "gbWhereToEat";
            this.gbWhereToEat.Size = new System.Drawing.Size(246, 57);
            this.gbWhereToEat.TabIndex = 4;
            this.gbWhereToEat.TabStop = false;
            this.gbWhereToEat.Text = "Where To Eat:";
            // 
            // rbTakeOut
            // 
            this.rbTakeOut.AutoSize = true;
            this.rbTakeOut.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbTakeOut.ForeColor = System.Drawing.Color.SaddleBrown;
            this.rbTakeOut.Location = new System.Drawing.Point(132, 28);
            this.rbTakeOut.Name = "rbTakeOut";
            this.rbTakeOut.Size = new System.Drawing.Size(84, 20);
            this.rbTakeOut.TabIndex = 5;
            this.rbTakeOut.TabStop = true;
            this.rbTakeOut.Text = "Take Out";
            this.rbTakeOut.UseVisualStyleBackColor = true;
            this.rbTakeOut.CheckedChanged += new System.EventHandler(this.WhereToEat_CheckedChanged);
            // 
            // rbEatIn
            // 
            this.rbEatIn.AutoSize = true;
            this.rbEatIn.Checked = true;
            this.rbEatIn.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbEatIn.ForeColor = System.Drawing.Color.SaddleBrown;
            this.rbEatIn.Location = new System.Drawing.Point(52, 28);
            this.rbEatIn.Name = "rbEatIn";
            this.rbEatIn.Size = new System.Drawing.Size(65, 20);
            this.rbEatIn.TabIndex = 5;
            this.rbEatIn.TabStop = true;
            this.rbEatIn.Text = "Eat In";
            this.rbEatIn.UseVisualStyleBackColor = true;
            this.rbEatIn.CheckedChanged += new System.EventHandler(this.WhereToEat_CheckedChanged);
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.btnShowDiscounts);
            this.pnlHeader.Controls.Add(this.pbPizzaLogo);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.ForeColor = System.Drawing.Color.Firebrick;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.MaximumSize = new System.Drawing.Size(0, 100);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(919, 100);
            this.pnlHeader.TabIndex = 5;
            // 
            // btnShowDiscounts
            // 
            this.btnShowDiscounts.AutoSize = true;
            this.btnShowDiscounts.BackColor = System.Drawing.Color.SeaGreen;
            this.btnShowDiscounts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShowDiscounts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowDiscounts.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowDiscounts.ForeColor = System.Drawing.Color.White;
            this.btnShowDiscounts.Location = new System.Drawing.Point(398, 63);
            this.btnShowDiscounts.Name = "btnShowDiscounts";
            this.btnShowDiscounts.Size = new System.Drawing.Size(118, 37);
            this.btnShowDiscounts.TabIndex = 9;
            this.btnShowDiscounts.Text = "Show Discounts";
            this.btnShowDiscounts.UseVisualStyleBackColor = false;
            this.btnShowDiscounts.Click += new System.EventHandler(this.btnShowDiscounts_Click);
            // 
            // btnOrderPizza
            // 
            this.btnOrderPizza.BackColor = System.Drawing.Color.SeaGreen;
            this.btnOrderPizza.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOrderPizza.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOrderPizza.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOrderPizza.ForeColor = System.Drawing.Color.White;
            this.btnOrderPizza.Location = new System.Drawing.Point(322, 402);
            this.btnOrderPizza.Name = "btnOrderPizza";
            this.btnOrderPizza.Size = new System.Drawing.Size(112, 40);
            this.btnOrderPizza.TabIndex = 6;
            this.btnOrderPizza.Text = "Order Pizza";
            this.btnOrderPizza.UseVisualStyleBackColor = false;
            this.btnOrderPizza.Click += new System.EventHandler(this.btnOrderPizza_Click);
            // 
            // btnResetForm
            // 
            this.btnResetForm.BackColor = System.Drawing.Color.Firebrick;
            this.btnResetForm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResetForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetForm.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResetForm.ForeColor = System.Drawing.Color.White;
            this.btnResetForm.Location = new System.Drawing.Point(456, 402);
            this.btnResetForm.Name = "btnResetForm";
            this.btnResetForm.Size = new System.Drawing.Size(112, 40);
            this.btnResetForm.TabIndex = 7;
            this.btnResetForm.Text = "Reset Form";
            this.btnResetForm.UseVisualStyleBackColor = false;
            this.btnResetForm.Click += new System.EventHandler(this.btnResetForm_Click);
            // 
            // gbOrderSummary
            // 
            this.gbOrderSummary.Controls.Add(this.lblDiscounts);
            this.gbOrderSummary.Controls.Add(this.lblChosenQuantity);
            this.gbOrderSummary.Controls.Add(this.label1);
            this.gbOrderSummary.Controls.Add(this.lblSizeTitle);
            this.gbOrderSummary.Controls.Add(this.lblChosenCrust);
            this.gbOrderSummary.Controls.Add(this.lblChosenWhereToEat);
            this.gbOrderSummary.Controls.Add(this.lblTotalPrice);
            this.gbOrderSummary.Controls.Add(this.lblTotalPriceTitle);
            this.gbOrderSummary.Controls.Add(this.lblWhereToEatTitle);
            this.gbOrderSummary.Controls.Add(this.lblCrustTitle);
            this.gbOrderSummary.Controls.Add(this.lblChosenToppings);
            this.gbOrderSummary.Controls.Add(this.lblChosenSize);
            this.gbOrderSummary.Controls.Add(this.lblToppingTitle);
            this.gbOrderSummary.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbOrderSummary.Location = new System.Drawing.Point(648, 106);
            this.gbOrderSummary.Name = "gbOrderSummary";
            this.gbOrderSummary.Size = new System.Drawing.Size(248, 389);
            this.gbOrderSummary.TabIndex = 8;
            this.gbOrderSummary.TabStop = false;
            this.gbOrderSummary.Text = "Order Summary";
            // 
            // lblChosenQuantity
            // 
            this.lblChosenQuantity.AutoSize = true;
            this.lblChosenQuantity.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChosenQuantity.Location = new System.Drawing.Point(106, 59);
            this.lblChosenQuantity.Name = "lblChosenQuantity";
            this.lblChosenQuantity.Size = new System.Drawing.Size(19, 21);
            this.lblChosenQuantity.TabIndex = 11;
            this.lblChosenQuantity.Text = "1";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(6, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(94, 25);
            this.label1.TabIndex = 10;
            this.label1.Text = "Quantity:";
            // 
            // lblSizeTitle
            // 
            this.lblSizeTitle.AutoSize = true;
            this.lblSizeTitle.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSizeTitle.Location = new System.Drawing.Point(3, 25);
            this.lblSizeTitle.Name = "lblSizeTitle";
            this.lblSizeTitle.Size = new System.Drawing.Size(52, 25);
            this.lblSizeTitle.TabIndex = 0;
            this.lblSizeTitle.Text = "Size:";
            // 
            // lblChosenCrust
            // 
            this.lblChosenCrust.AutoSize = true;
            this.lblChosenCrust.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChosenCrust.Location = new System.Drawing.Point(113, 211);
            this.lblChosenCrust.Name = "lblChosenCrust";
            this.lblChosenCrust.Size = new System.Drawing.Size(71, 17);
            this.lblChosenCrust.TabIndex = 9;
            this.lblChosenCrust.Text = "Thick Crust";
            // 
            // lblChosenWhereToEat
            // 
            this.lblChosenWhereToEat.AutoSize = true;
            this.lblChosenWhereToEat.Location = new System.Drawing.Point(112, 271);
            this.lblChosenWhereToEat.Name = "lblChosenWhereToEat";
            this.lblChosenWhereToEat.Size = new System.Drawing.Size(48, 21);
            this.lblChosenWhereToEat.TabIndex = 8;
            this.lblChosenWhereToEat.Text = "Eat In";
            // 
            // lblTotalPrice
            // 
            this.lblTotalPrice.AutoSize = true;
            this.lblTotalPrice.Font = new System.Drawing.Font("MS UI Gothic", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lblTotalPrice.Location = new System.Drawing.Point(20, 338);
            this.lblTotalPrice.Name = "lblTotalPrice";
            this.lblTotalPrice.Size = new System.Drawing.Size(95, 48);
            this.lblTotalPrice.TabIndex = 7;
            this.lblTotalPrice.Text = "$50";
            // 
            // lblTotalPriceTitle
            // 
            this.lblTotalPriceTitle.AutoSize = true;
            this.lblTotalPriceTitle.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalPriceTitle.Location = new System.Drawing.Point(6, 296);
            this.lblTotalPriceTitle.Name = "lblTotalPriceTitle";
            this.lblTotalPriceTitle.Size = new System.Drawing.Size(109, 25);
            this.lblTotalPriceTitle.TabIndex = 6;
            this.lblTotalPriceTitle.Text = "Total Price:";
            // 
            // lblWhereToEatTitle
            // 
            this.lblWhereToEatTitle.AutoSize = true;
            this.lblWhereToEatTitle.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWhereToEatTitle.Location = new System.Drawing.Point(6, 237);
            this.lblWhereToEatTitle.Name = "lblWhereToEatTitle";
            this.lblWhereToEatTitle.Size = new System.Drawing.Size(131, 25);
            this.lblWhereToEatTitle.TabIndex = 5;
            this.lblWhereToEatTitle.Text = "Where to Eat:";
            // 
            // lblCrustTitle
            // 
            this.lblCrustTitle.AutoSize = true;
            this.lblCrustTitle.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCrustTitle.Location = new System.Drawing.Point(4, 205);
            this.lblCrustTitle.Name = "lblCrustTitle";
            this.lblCrustTitle.Size = new System.Drawing.Size(111, 25);
            this.lblCrustTitle.TabIndex = 4;
            this.lblCrustTitle.Text = "Crust Type:";
            // 
            // lblChosenToppings
            // 
            this.lblChosenToppings.AutoSize = true;
            this.lblChosenToppings.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChosenToppings.Location = new System.Drawing.Point(25, 136);
            this.lblChosenToppings.MaximumSize = new System.Drawing.Size(180, 0);
            this.lblChosenToppings.Name = "lblChosenToppings";
            this.lblChosenToppings.Size = new System.Drawing.Size(159, 51);
            this.lblChosenToppings.TabIndex = 3;
            this.lblChosenToppings.Text = "Extra Cheese, Onion, Mushrooms, Olives, Tomatoes, Green Peppers";
            // 
            // lblChosenSize
            // 
            this.lblChosenSize.AutoSize = true;
            this.lblChosenSize.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChosenSize.Location = new System.Drawing.Point(55, 29);
            this.lblChosenSize.Name = "lblChosenSize";
            this.lblChosenSize.Size = new System.Drawing.Size(49, 21);
            this.lblChosenSize.TabIndex = 2;
            this.lblChosenSize.Text = "Small";
            // 
            // lblToppingTitle
            // 
            this.lblToppingTitle.AutoSize = true;
            this.lblToppingTitle.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblToppingTitle.Location = new System.Drawing.Point(6, 90);
            this.lblToppingTitle.Name = "lblToppingTitle";
            this.lblToppingTitle.Size = new System.Drawing.Size(99, 25);
            this.lblToppingTitle.TabIndex = 1;
            this.lblToppingTitle.Text = "Toppings:";
            // 
            // pbPizzaLogo
            // 
            this.pbPizzaLogo.BackColor = System.Drawing.Color.Transparent;
            this.pbPizzaLogo.Image = global::_02_PizzaProject.Properties.Resources.pngtree_mouth_watering_pepperoni_pizza_slice_png_image_20340457;
            this.pbPizzaLogo.Location = new System.Drawing.Point(218, 21);
            this.pbPizzaLogo.Name = "pbPizzaLogo";
            this.pbPizzaLogo.Size = new System.Drawing.Size(79, 66);
            this.pbPizzaLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbPizzaLogo.TabIndex = 1;
            this.pbPizzaLogo.TabStop = false;
            // 
            // lblDiscounts
            // 
            this.lblDiscounts.AutoSize = true;
            this.lblDiscounts.BackColor = System.Drawing.Color.Red;
            this.lblDiscounts.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscounts.ForeColor = System.Drawing.Color.White;
            this.lblDiscounts.Location = new System.Drawing.Point(152, 315);
            this.lblDiscounts.Name = "lblDiscounts";
            this.lblDiscounts.Size = new System.Drawing.Size(65, 21);
            this.lblDiscounts.TabIndex = 12;
            this.lblDiscounts.Text = "0% OFF";
            // 
            // frmPizzaOrder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(919, 498);
            this.Controls.Add(this.gbOrderSummary);
            this.Controls.Add(this.btnResetForm);
            this.Controls.Add(this.btnOrderPizza);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.gbWhereToEat);
            this.Controls.Add(this.gbToppings);
            this.Controls.Add(this.gbCrustType);
            this.Controls.Add(this.gbPizzaSize);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmPizzaOrder";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pizza Order";
            this.Load += new System.EventHandler(this.frmPizzaOrder_Load);
            this.gbPizzaSize.ResumeLayout(false);
            this.gbPizzaSize.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).EndInit();
            this.gbCrustType.ResumeLayout(false);
            this.gbCrustType.PerformLayout();
            this.gbToppings.ResumeLayout(false);
            this.gbToppings.PerformLayout();
            this.gbWhereToEat.ResumeLayout(false);
            this.gbWhereToEat.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.gbOrderSummary.ResumeLayout(false);
            this.gbOrderSummary.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbPizzaLogo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox gbPizzaSize;
        private System.Windows.Forms.GroupBox gbCrustType;
        private System.Windows.Forms.RadioButton rbLargeSize;
        private System.Windows.Forms.RadioButton rbMediumSize;
        private System.Windows.Forms.RadioButton rbSmallSize;
        private System.Windows.Forms.RadioButton rbThickCrust;
        private System.Windows.Forms.RadioButton rbThinCrust;
        private System.Windows.Forms.GroupBox gbToppings;
        private System.Windows.Forms.GroupBox gbWhereToEat;
        private System.Windows.Forms.RadioButton rbTakeOut;
        private System.Windows.Forms.RadioButton rbEatIn;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Button btnOrderPizza;
        private System.Windows.Forms.Button btnResetForm;
        private System.Windows.Forms.CheckBox chkExtraCheese;
        private System.Windows.Forms.CheckBox chkGreenPeppers;
        private System.Windows.Forms.CheckBox chkTomatoes;
        private System.Windows.Forms.CheckBox chkOlives;
        private System.Windows.Forms.CheckBox chkMushrooms;
        private System.Windows.Forms.CheckBox chkOnion;
        private System.Windows.Forms.GroupBox gbOrderSummary;
        private System.Windows.Forms.Label lblTotalPrice;
        private System.Windows.Forms.Label lblTotalPriceTitle;
        private System.Windows.Forms.Label lblWhereToEatTitle;
        private System.Windows.Forms.Label lblCrustTitle;
        private System.Windows.Forms.Label lblChosenToppings;
        private System.Windows.Forms.Label lblChosenSize;
        private System.Windows.Forms.Label lblToppingTitle;
        private System.Windows.Forms.Label lblSizeTitle;
        private System.Windows.Forms.Label lblChosenCrust;
        private System.Windows.Forms.Label lblChosenWhereToEat;
        private System.Windows.Forms.NumericUpDown nudQuantity;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblQuantityTitle;
        private System.Windows.Forms.Label lblChosenQuantity;
        private System.Windows.Forms.Button btnShowDiscounts;
        private System.Windows.Forms.PictureBox pbPizzaLogo;
        private System.Windows.Forms.Label lblDiscounts;
    }
}

