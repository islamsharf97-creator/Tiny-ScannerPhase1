using static System.Runtime.CompilerServices.RuntimeHelpers;
using System.Data;
using System.Text.RegularExpressions;

namespace Phase1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string inputString = textBox1.Text;

            // 1. Define Patterns
            string comment = @"/\*[\s\S]*?\*/";
            string str = @"""[^""]*""";
            string boolOp = @"&&|\|\|";
            string condOp = @"<>|<=|>=|<|>|=";
            string assignOp = @":=";
            string keywords = @"\b(int|float|string|read|write|repeat|until|if|elseif|else|then|return|endl|main)\b";
            string numbers = @"\b[0-9]+(\.[0-9]+)?\b";
            string identifier = @"\b[a-zA-Z][a-zA-Z0-9]*\b";
            string arithOp = @"[+\-*/]";
            string symbols = @"[;(){},]";

            string masterPattern = $"{comment}|{str}|{boolOp}|{condOp}|{assignOp}|{keywords}|{numbers}|{identifier}|{arithOp}|{symbols}";

            // 2. Prepare DataTable
            DataTable dt = new DataTable();
            dt.Columns.Add("Lexeme");
            dt.Columns.Add("Token Type");

            // 3. Extract all matches
            MatchCollection matches = Regex.Matches(inputString, masterPattern);

            List<Token> allTokens = new List<Token>();
            // 4. Classify each token
            foreach (Match m in matches)
            {
                string lex = m.Value;
                string type = "";

                if (Regex.IsMatch(lex, @"^/\*[\s\S]*?\*/$"))
                    type = "Comment";
                else if (Regex.IsMatch(lex, @"^""[^""]*""$"))
                    type = "String";
                else if (lex == "&&" || lex == "||")
                    type = "Boolean_Op";
                else if (lex == ":=")
                    type = "Assignment_Op";
                else if (lex == "<>" || lex == "<=" || lex == ">=" || lex == "<" || lex == ">" || lex == "=")
                    type = "Condition_Op";
                else if (Regex.IsMatch(lex, @"^\b(int|float|string|read|write|repeat|until|if|elseif|else|then|return|endl|main)\b$"))
                    type = "Reserved_Keyword";
                else if (Regex.IsMatch(lex, @"^\d+\.\d+$"))
                    type = "Float";
                else if (Regex.IsMatch(lex, @"^\d+$"))
                    type = "Integer";
                else if (Regex.IsMatch(lex, @"^[a-zA-Z][a-zA-Z0-9]*$"))
                    type = "Identifier";
                else if (lex == "+" || lex == "-" || lex == "*" || lex == "/")
                    type = "Arithmetic_Op";
                else if (lex == ";") type = "Semicolon";
                else if (lex == "(") type = "Left_Paren";
                else if (lex == ")") type = "Right_Paren";
                else if (lex == "{") type = "Left_Brace";
                else if (lex == "}") type = "Right_Brace";
                else if (lex == ",") type = "Comma";

                allTokens.Add(new Token(lex, type));  
                dt.Rows.Add(lex, type);
            }

            dataGridView1.DataSource = dt;
            textBox2.Text = matches.Count.ToString();

            // ?? Parse ??????????????????????????????
            try
            {
                MiniLParser parser = new MiniLParser(allTokens);
                parser.ParseProgram();
                MessageBox.Show("Success: Code is correct!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Syntax Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            dataGridView1.DataSource = null;
            textBox1.Text = "";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
