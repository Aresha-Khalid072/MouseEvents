namespace MouseEvents
{
    public partial class Form1 : Form
    {

        public bool isDrawing;
        public Point prePoint;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnOK_MouseEnter(object sender, EventArgs e)
        {
            btnOK.BackColor = Color.IndianRed;

        }

        private void btnOK_MouseLeave(object sender, EventArgs e)
        {
            btnOK.BackColor = SystemColors.Control;
        }

        private void pnlDrawing_MouseMove(object sender, MouseEventArgs e)
        {
            lblStatus.Text = "X: " + e.X + "Y:" + e.Y;

            if (!isDrawing) return;

            using (Graphics g = pnlDrawing.CreateGraphics())
            {
                //g.DrawLine(Pens.Black, new Point(5, 5), new Point(1000, 1000));


                g.DrawLine(Pens.Black, prePoint, e.Location);

                prePoint = e.Location;
            }
        }



        //Mouse down and up k through button click ka pata kar sktay k kon sa button click huwa hai
        private void pnlDrawing_MouseDown(object sender, MouseEventArgs e)
        {
            lblButton.Text = e.Button.ToString();

            //drawing k lieyy ab
            if(e.Button == MouseButtons.Left)
               isDrawing = true;
            prePoint = e.Location;
        }

        private void pnlDrawing_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            lblButton.Text = "Double click";
        }

        private void btnOK_MouseHover(object sender, EventArgs e)
        {
            lblStatus.BackColor = Color.Orange;
        }

        private void pnlDrawing_MouseUp(object sender, MouseEventArgs e)
        {
            isDrawing = false;
        }
    }
}
