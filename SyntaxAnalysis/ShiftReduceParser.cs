using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SyntaxAnalysis.Grammar;
using SyntaxAnalysis.ParsingTables;

namespace SyntaxAnalysis
{
    public class ParsingContext(IParsingTable table)
    {
        public IParsingTable Table { get; } = table;
        public int CurrentInputPosition { get; set; } = 0;
        public Stack<State> StateStack { get; } = new([table.StartState]);
        public Stack<Production> Derivation { get; } = [];
        public bool Accepted { get; set; } = false;
    }

    public class ShiftReduceParser(IParsingTable table)
    {
        private readonly IParsingTable _table = table;

        public Stack<Production> Parse(List<Token> tokens)
        {
            ValidateInput(tokens);

            ParsingContext context = new(_table);
            while (!context.Accepted)
            {
                if (context.CurrentInputPosition >= tokens.Count)
                {
                    throw new Exception("Could not parse input sequence.");
                }

                // Execute next action.
                State topState = context.StateStack.Peek();
                Symbol currentSymbol = tokens[context.CurrentInputPosition].Symbol;
                _table.ExecuteAction(topState, currentSymbol, context);
            }

            return context.Derivation;
        }

        private static void ValidateInput(List<Token> tokens)
        {
            if (tokens.Count() == 0)
            {
                throw new Exception("Token list cannot be empty");
            }
            bool trouveTokenFin = false;
            foreach (Token token in tokens)
            {
                if (token == Token.End)
                {
                    trouveTokenFin = true;
                }
            }
            if (!(trouveTokenFin))
            {
                throw new Exception("Token list must contain the end token");
            }
            int i = 1;
            int fin = tokens.Count();
            bool trouveTokenFinAvantFin = false;
            foreach(Token token in tokens)
            {
                if (token == Token.End)
                {
                    if (i != fin)
                    {
                        trouveTokenFinAvantFin = true;
                    }
                }
                i++;
            }
            if (trouveTokenFinAvantFin)
            {
                throw new Exception("End token must be at the end of the token list");
            }
        }
    }
}
