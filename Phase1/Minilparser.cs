using static System.Runtime.CompilerServices.RuntimeHelpers;
using System.Data;
using System.Text.RegularExpressions;

namespace Phase1;

public class MiniLParser
{
    private List<Token> tokens;
    private int index = 0;
    private Token currentToken => index < tokens.Count ? tokens[index] : new Token("EOF", "EOF");

    public MiniLParser(List<Token> tokens)
    {
        this.tokens = tokens;
    }

 
    private void Match(string expected)
    {
        if (currentToken.Value == expected || currentToken.Type == expected)
            index++;
        else
            throw new Exception($"Syntax Error: Expected '{expected}' but found '{currentToken.Value}' ({currentToken.Type})");
    }


    public void ParseProgram()
    {
        ParseStatements();
        if (index < tokens.Count)
            throw new Exception($"Syntax Error: Unexpected token '{currentToken.Value}' at end.");
    }


    private void ParseStatements()
    {
        ParseStatement();
        if (index < tokens.Count && currentToken.Value == ";")
        {
            Match(";");
            if (index < tokens.Count
                && currentToken.Value != "}"
                && currentToken.Value != "until"
                && currentToken.Value != "EOF")
            {
                ParseStatements();
            }
        }
    }


    private void ParseStatement()
    {
        if (currentToken.Type == "Identifier")
            ParseAssignment();
        else if (currentToken.Value == "check")
            ParseCheck();
        else if (currentToken.Value == "repeat")
            ParseRepeat();
        else
            throw new Exception($"Syntax Error: A statement cannot start with '{currentToken.Value}' ({currentToken.Type})");
    }


    private void ParseAssignment()
    {
        Match("Identifier");
        Match(":=");
        ParseExpression();
    }


    private void ParseCheck()
    {
        Match("check");
        ParseCondition();
        Match("then");
        ParseStatements();
        if (index < tokens.Count && currentToken.Value == "otherwise")
        {
            Match("otherwise");
            ParseStatements();
        }
    }

    private void ParseRepeat()
    {
        Match("repeat");
        ParseStatements();
        Match("until");
        ParseCondition();
    }


    private void ParseCondition()
    {
        ParseExpression();
        if (currentToken.Value == "<" || currentToken.Value == ">"
         || currentToken.Value == "=" || currentToken.Value == "!=")
            index++;
        else
            throw new Exception($"Syntax Error: Expected relational operator but found '{currentToken.Value}'");
        ParseExpression();
    }

    private void ParseExpression()
    {
        ParseTerm();
        while (index < tokens.Count && (currentToken.Value == "+" || currentToken.Value == "-"))
        {
            index++;
            ParseTerm();
        }
    }

    private void ParseTerm()
    {
        ParseFactor();
        while (index < tokens.Count && (currentToken.Value == "*" || currentToken.Value == "/"))
        {
            index++;
            ParseFactor();
        }
    }

    private void ParseFactor()
    {
        if (currentToken.Type == "Identifier")
            index++;
        else if (currentToken.Type == "Integer" || currentToken.Type == "Float")
            index++;
        else if (currentToken.Value == "(")
        {
            Match("(");
            ParseExpression();
            Match(")");
        }
        else
            throw new Exception($"Syntax Error: Expected identifier or number but found '{currentToken.Value}'");
    }
}