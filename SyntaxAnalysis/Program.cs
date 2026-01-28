using System.Collections.Generic;
using System.Linq;
using SyntaxAnalysis.Grammar;
using SyntaxAnalysis.ParsingTables;

namespace SyntaxAnalysis
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create symbols.
            Symbol E = new(SymbolType.Nonterminal, "E");
            Symbol T = new(SymbolType.Nonterminal, "T");
            Symbol F = new(SymbolType.Nonterminal, "F");
            Symbol plus = new(SymbolType.Terminal, "+");
            Symbol times = new(SymbolType.Terminal, "*");
            Symbol leftPar = new(SymbolType.Terminal, "(");
            Symbol rightPar = new(SymbolType.Terminal, ")");
            Symbol id = new(SymbolType.Terminal, "id");

            // Create grammar.
            HashSet<Production> productions =
            [
                new(E, [E, plus, T]),
                new(E, [T]),
                new(T, [T, times, F]),
                new(T, [F]),
                new(F, [leftPar, E, rightPar]),
                new(F, [id]),
            ];
            ContextFreeGrammar grammar = new(E, productions);

            Console.WriteLine("--- First ---");
            foreach (Symbol nonterminal in grammar.Nonterminals)
            {
                string first = string.Join(", ", grammar.First[nonterminal].Select(symbol => symbol.Name));
                Console.WriteLine($"{nonterminal.Name} : {{{first}}}");
            }
            Console.WriteLine();

            Console.WriteLine("--- Follow ---");
            foreach (Symbol nonterminal in grammar.Nonterminals)
            {
                string follow = string.Join(", ", grammar.Follow[nonterminal].Select(symbol => symbol.Name));
                Console.WriteLine($"{nonterminal.Name} : {{{follow}}}");
            }
            Console.WriteLine();

            // Create parsing table.
            SimpleParsingTable parsingTable = new(grammar);

            Console.WriteLine("--- Collection ---");
            foreach (State state in parsingTable.Collection)
            {
                string items = $"{{{string.Join(", ", state.Items.Select(item => item.Name))}}}";
                Console.WriteLine($"{state.Representative.Name} : {items}");
            }
            Console.WriteLine();

            Console.WriteLine("--- SLR Table ---");
            IEnumerable<Symbol> allSymbols = grammar.Terminals.Union([Symbol.End]).Union(grammar.Nonterminals);
            foreach (State state in parsingTable.Collection)
            {
                string cells = string.Join(" ", allSymbols.Select(symbol => $"{{{symbol.Name}: {parsingTable.GetActionName(state, symbol)}}}"));
                Console.WriteLine($"{state.Representative.Name} : {cells}");
            }
            Console.WriteLine();

            // Create tokens.
            List<Token> tokens =
            [
                new(id, "a"),
                new(times, times.Name),
                new(id, "b"),
                new(plus, plus.Name),
                new(id, "c"),
                Token.End,
            ];

            Console.WriteLine("--- Tokens ---");
            Console.WriteLine(string.Join(" ", tokens.Select(token => $"<{token.Symbol.Name}, {token.Lexeme}>")));
            Console.WriteLine();

            // Parse input sequence.
            ShiftReduceParser parser = new(parsingTable);
            Stack<Production> derivation = parser.Parse(tokens);

            Console.WriteLine("--- Derivation ---");
            Symbol startSymbol = grammar.StartProduction.Body[0];
            List<Symbol> result = [startSymbol];
            Console.WriteLine(startSymbol.Name);
            while (derivation.Count > 0)
            {
                Production production = derivation.Pop();
                for (int i = result.Count; i > 0; i--)
                {
                    if (result[i - 1] == production.Head)
                    {
                        result.RemoveAt(i - 1);
                        for (int j = production.Body.Count; j > 0; j--)
                        {
                            result.Insert(i - 1, production.Body[j - 1]);
                        }
                    }
                }
                Console.WriteLine($"=> {string.Join(" ", result.Select(symbol => symbol.Name))}");
            }
        }
    }
}
