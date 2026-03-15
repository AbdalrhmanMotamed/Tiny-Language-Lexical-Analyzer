using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;


namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void s_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            string input = textBox1.Text;
            dataGridView1.Columns.Add("Token", "Token");
            dataGridView1.Columns.Add("Type", "Type");
            string grammar =
                @"(?<Comment>/\*[\s\S]*?\*/)" +
                @"|(?<String>""[^""]*"")" +
                @"|(?<Reserved_Keywords>\b(int|float|string|read|write|repeat|until|if|elseif|else|then|return|endl|main)\b)" +
                @"|(?<Assignment>:=)" +
                @"|(?<Boolean_Operator>\&\&|\|\|)" +
                @"|(?<Condition_Operator><>|<=|>=|<|>|=)" +
                @"|(?<Arithmatic_Operator>[\+\-\*/])" +
                @"|(?<Number>\b\d+(\.\d+)?\b)" +
                @"|(?<Identifier>\b[a-zA-Z][a-zA-Z0-9]*\b)" +
                @"|(?<Symbols>[\(\)\{\},;])";

            MatchCollection matches = Regex.Matches(input, grammar);

            foreach (Match match in matches)
            {
                if (match.Groups["Comment"].Success)
                    dataGridView1.Rows.Add(match.Value, "Comment");

                else if (match.Groups["String"].Success)
                    dataGridView1.Rows.Add(match.Value, "String");

                else if (match.Groups["Reserved_Keywords"].Success)
                    dataGridView1.Rows.Add(match.Value, "Reserved Keyword");

                else if (match.Groups["Assignment"].Success)
                    dataGridView1.Rows.Add(match.Value, "Assignment Operator");

                else if (match.Groups["Boolean_Operator"].Success)
                    dataGridView1.Rows.Add(match.Value, "Boolean Operator");

                else if (match.Groups["Condition_Operator"].Success)
                    dataGridView1.Rows.Add(match.Value, "Condition Operator");

                else if (match.Groups["Arithmatic_Operator"].Success)
                    dataGridView1.Rows.Add(match.Value, "Arithmetic Operator");

                else if (match.Groups["Number"].Success)
                    dataGridView1.Rows.Add(match.Value, "Number");

                else if (match.Groups["Identifier"].Success)
                    dataGridView1.Rows.Add(match.Value, "Identifier");

                else if (match.Groups["Symbols"].Success)
                    dataGridView1.Rows.Add(match.Value, "Symbol");

                else
                    dataGridView1.Rows.Add(match.Value, "Unknown Token");
            }
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
