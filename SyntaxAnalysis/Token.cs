using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SyntaxAnalysis.Grammar;

namespace SyntaxAnalysis
{
    public class Token(Symbol symbol, string lexeme)
    {
        public static readonly Token End = new(Symbol.End, Symbol.End.Name);

        public Symbol Symbol { get; } = symbol;
        public string Lexeme { get; } = lexeme;
    }
}
