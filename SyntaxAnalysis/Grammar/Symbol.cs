using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SyntaxAnalysis.Grammar
{
    public enum SymbolType
    {
        Terminal,
        Nonterminal,
        Special,
    }

    public class Symbol(SymbolType type, string name)
    {
        public static readonly Symbol Epsilon = new(SymbolType.Special, "epsilon");
        public static readonly Symbol End = new(SymbolType.Special, "$");
        public static readonly Symbol AugmentedStart = new(SymbolType.Nonterminal, "S'");

        public SymbolType Type { get; } = type;
        public string Name { get; } = name;
    }
}
