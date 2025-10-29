namespace RandomNumberGenerator
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }
        int RandomNumber;
        int count = 0;
        private void button2_Click(object sender, EventArgs e)
        {
            Random random = new Random();
            RandomNumber = random.Next(1, 100);
            count = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {

            int myNumber = Convert.ToInt32(maskedTextBox1.Text);
            if (myNumber == RandomNumber)
            {
                MessageBox.Show("T?brikl?r ?d?d do?rudur");
                listBox1.Items.Add("?d?di t?xmin etdiniz " + RandomNumber + " in " + (count + 1) + " attempts.");
            }
            else if (myNumber < RandomNumber)
            {
                MessageBox.Show("Daha böyük ?d?di s?nay?n");
                count++;
            }
            else
            {
                MessageBox.Show("Daha kiçik ?d?di s?nay?n");
                count++;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
