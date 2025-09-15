//using juegoDeBarajas.Carta;



using System.Runtime.InteropServices;

namespace juegoDeBarajas

{
    public partial class JuegoDeBaraja : Form
    {

        private List<Carta> cartas;
        private TableLayoutPanel BarajaTable;

        public JuegoDeBaraja()
        {
            InitializeComponent();


            this.cartas = new List<Carta>
            {
                new Carta(3, Properties.Resources.Batman, "0"),
                new Carta(0, Properties.Resources.Jocker, "1", this.enableAllCarts),
                new Carta(-1, Properties.Resources.LexLuthor, "2"),
                new Carta(-1, Properties.Resources.LexLuthor, "3"),
                new Carta(3, Properties.Resources.Batman, "4"),
                new Carta(3, Properties.Resources.Batman, "5"),
                new Carta(2, Properties.Resources.Superman, "6"),
                new Carta(2, Properties.Resources.Superman, "7"),
            };



            this.BarajaTable = new TableLayoutPanel();

            this.BarajaTable.AutoSize = true;
            this.BarajaTable.ColumnCount = 4;
            this.BarajaTable.RowCount = 2;
            this.BarajaTable.AutoSize = true;
            this.BarajaTable.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.BarajaTable.Padding = new Padding(30);

            //BarajaTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            //BarajaTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            //BarajaTable.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            //BarajaTable.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            //BarajaTable.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            //BarajaTable.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            Random randon = new Random();

            for (int i = 0; i <= 7; i++)
            {
                int n = randon.Next(this.cartas.Count); Console.WriteLine(n);
                if (!this.BarajaTable.Controls.Contains(this.cartas[n]))
                {
                    this.cartas[n].lb = this.label1;
                    this.BarajaTable.Controls.Add(this.cartas[n]);
                    this.cartas.RemoveAt(n);
                }
            }

            this.Controls.Add(BarajaTable);


        }

        private void InitializeComponent()
        {
            label1 = new Label();
            button_exit = new Button();
            button_voltear = new Button();
            label2 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(432, 467);
            label1.Name = "label1";
            label1.Size = new Size(23, 28);
            label1.TabIndex = 8;
            label1.Text = "0";
            // 
            // button_exit
            // 
            button_exit.BackColor = Color.FromArgb(255, 128, 128);
            button_exit.Cursor = Cursors.Hand;
            button_exit.FlatAppearance.BorderSize = 0;
            button_exit.FlatStyle = FlatStyle.Flat;
            button_exit.Font = new Font("Segoe UI", 12F);
            button_exit.Image = Properties.Resources.ion__exit_outline;
            button_exit.ImageAlign = ContentAlignment.MiddleLeft;
            button_exit.Location = new Point(222, 460);
            button_exit.Name = "button_exit";
            button_exit.Size = new Size(125, 41);
            button_exit.TabIndex = 9;
            button_exit.Text = "Cerrar";
            button_exit.TextAlign = ContentAlignment.MiddleRight;
            button_exit.UseVisualStyleBackColor = false;
            button_exit.Click += cerrar_aplicacion;
            // 
            // button_voltear
            // 
            button_voltear.BackColor = Color.SlateBlue;
            button_voltear.Cursor = Cursors.Hand;
            button_voltear.FlatAppearance.BorderSize = 0;
            button_voltear.FlatStyle = FlatStyle.Flat;
            button_voltear.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button_voltear.ForeColor = SystemColors.ButtonFace;
            button_voltear.Image = Properties.Resources.solar__shuffle_bold_duotone;
            button_voltear.ImageAlign = ContentAlignment.MiddleLeft;
            button_voltear.Location = new Point(32, 460);
            button_voltear.Name = "button_voltear";
            button_voltear.Size = new Size(176, 41);
            button_voltear.TabIndex = 10;
            button_voltear.Text = "Voltear Cartas";
            button_voltear.TextAlign = ContentAlignment.MiddleRight;
            button_voltear.UseVisualStyleBackColor = false;
            button_voltear.Click += voltear_cartas;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(354, 467);
            label2.Name = "label2";
            label2.Size = new Size(81, 28);
            label2.TabIndex = 11;
            label2.Text = "Puntos: ";
            // 
            // JuegoDeBaraja
            // 
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ClientSize = new Size(682, 553);
            Controls.Add(label2);
            Controls.Add(button_voltear);
            Controls.Add(button_exit);
            Controls.Add(label1);
            Name = "JuegoDeBaraja";
            Padding = new Padding(0, 0, 0, 30);
            StartPosition = FormStartPosition.CenterScreen;
            ResumeLayout(false);
            PerformLayout();

        }

        private void cerrar_aplicacion(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void voltear_cartas(object sender, EventArgs args)
        {
            foreach (Carta c in this.BarajaTable.Controls)
            {
                c.mostrar();
            }
        }
        private void enableAllCarts(object sender, EventArgs args)
        {
            foreach (Carta c in this.BarajaTable.Controls)
            {
                c.Enabled = false;
            }
        }


    }
}
