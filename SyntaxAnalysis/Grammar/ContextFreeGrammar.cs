using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SyntaxAnalysis.Grammar
{
    public class ContextFreeGrammar
    {
        public Production StartProduction { get; }
        public HashSet<Production> Productions { get; }

        public HashSet<Symbol> Terminals { get; }
        public HashSet<Symbol> Nonterminals { get; }

        public Dictionary<Symbol, HashSet<Symbol>> First { get; }
        public Dictionary<Symbol, HashSet<Symbol>> Follow { get; }

        public ContextFreeGrammar(Symbol start, HashSet<Production> productions)
        {
            StartProduction = new(Symbol.AugmentedStart, [start]);
            Productions = productions;

            Terminals = [];
            Nonterminals = [];
            ComputeSymbols();

            ValidateProductions(start);

            First = [];
            Follow = [];
            ComputeFirstSets();
            ComputeFollowSets(start);
        }

        private void ComputeSymbols()
        {
            foreach (Production production in Productions)
            {
                Nonterminals.Add(production.Head);
                foreach (Symbol symbol in production.Body)
                {
                    if (symbol.Type == SymbolType.Terminal)
                    {
                        Terminals.Add(symbol);
                    }
                    else if (symbol.Type == SymbolType.Nonterminal)
                    {
                        Nonterminals.Add(symbol);
                    }
                }
            }
        }

        private void ValidateProductions(Symbol start)
        {
            bool trouveStart = false;
            foreach (Production production in Productions)
            {
                if (production.Head == start)
                {
                    trouveStart = true;
                }
            }
            if (!(trouveStart))
            {
                throw new Exception("Start symbol of a production must be defined (appear in at least 1 production as the head)");
            }
            foreach (Symbol nonterminal in Nonterminals)
            {
                bool trouveNonTerminal = false;
                foreach (Production production in Productions)
                {
                    if (nonterminal == production.Head)
                    {
                        trouveNonTerminal = true;
                    }
                }
                if (!(trouveNonTerminal))
                {
                    throw new Exception("One of the non terminal symbols in this grammar is undefined in all productions");
                } 
            }
            if (Nonterminals.Count() > 1)
            {
                foreach (Symbol nonterminal in Nonterminals)
                {
                    bool nonStartNonTerminal = false;
                    if (nonterminal != start)
                    {
                        foreach (Production production in Productions)
                        {
                            if (production.Body.Contains(nonterminal))
                            {
                                nonStartNonTerminal = true;
                            }
                        }
                    }
                    if (!(nonStartNonTerminal) && nonterminal != start)
                    {
                        throw new Exception("Terminal symbol "+ nonterminal.Name + " does not exist in any body of productions from the grammar");
                    }
                }
            }
        }

        private void ComputeFirstSets()
        {
            foreach (Symbol nonTerminal in Nonterminals)
            {
                First.Add(nonTerminal, new HashSet<Symbol>());
            }
            Dictionary<Symbol, int> tempFirst = [];
            bool changeNoticed;
            do
            {
                changeNoticed = false;
                tempFirst.Clear();
                foreach (KeyValuePair<Symbol, HashSet<Symbol>> objet in First)
                {
                    tempFirst.Add(objet.Key, objet.Value.Count());
                }
                foreach (Production production in Productions)
                {
                    if (production.Body.First().Type == SymbolType.Terminal)
                    {
                        if (!(First[production.Head].Contains(production.Body.First())))
                        {
                            First[production.Head].Add(production.Body.First());
                        }
                    }
                    if (production.Body.First() == Symbol.Epsilon)
                    {
                        if (!(First[production.Head].Contains(Symbol.Epsilon)))
                        {
                            First[production.Head].Add(Symbol.Epsilon);
                        }
                    }
                    if (production.Body.First().Type == SymbolType.Nonterminal)
                    {
                        bool fin = true;
                        foreach(Symbol symbol in production.Body)
                        {
                            if (symbol.Type == SymbolType.Terminal)
                            {
                                break;
                            }
                            foreach (Symbol objet in First[symbol])
                            {
                                if(objet != Symbol.Epsilon)
                                {
                                    if (!(First[production.Head].Contains(objet)))
                                    {
                                        First[production.Head].Add(objet);
                                    }
                                }
                            }
                            if (!(First[symbol].Contains(Symbol.Epsilon)))
                            {
                                fin = false;
                                break;
                            }
                        }
                        if (fin)
                        {
                            First[production.Head].Add(Symbol.Epsilon);
                        }
                    }
                }
                foreach (KeyValuePair<Symbol, HashSet<Symbol>> objet in First)
                {
                    if (objet.Value.Count() != tempFirst[objet.Key])
                    {
                        changeNoticed = true;
                        break;
                    }            
                }
            } while (changeNoticed);
        }

        private void ComputeFollowSets(Symbol start)
        {
            foreach (Symbol nonTerminal in Nonterminals)
            {
                Follow.Add(nonTerminal, new HashSet<Symbol>());
            }
            Follow[start].Add(Symbol.End);
            Dictionary<Symbol, int> tempFollow = [];
            bool changeNoticed;
            do
            {
                changeNoticed = false;
                tempFollow.Clear();
                foreach (var objet in Follow)
                {
                    tempFollow.Add(objet.Key, objet.Value.Count());
                }
                foreach (Production production in Productions)
                {
                    for (int i = 0; i < production.Body.Count(); i++)
                    {
                        if (production.Body[i].Type == SymbolType.Nonterminal)
                        {
                            if (i + 1 < production.Body.Count())
                            {
                                bool justeNonTerminal = true;
                                bool contientTjrsEpsilon = true;
                                for (int j = i + 1; j < production.Body.Count(); j++)
                                {
                                    justeNonTerminal = true;
                                    contientTjrsEpsilon = true;
                                    if (production.Body[j].Type == SymbolType.Nonterminal)
                                    {
                                        foreach (Symbol symbol in First[production.Body[j]])
                                        {
                                            if (symbol != Symbol.Epsilon)
                                            {
                                                if (!(Follow[production.Body[i]].Contains(symbol)))
                                                {
                                                    Follow[production.Body[i]].Add(symbol);
                                                }
                                            } 
                                        }
                                        if (!(First[production.Body[j]].Contains(Symbol.Epsilon)))
                                        {
                                            break;
                                        }
                                    } else if (production.Body[j].Type == SymbolType.Terminal)
                                    {
                                        if (production.Body[j] != Symbol.Epsilon)
                                        {
                                            if (!(Follow[production.Body[i]].Contains(production.Body[j])))
                                            {
                                                Follow[production.Body[i]].Add(production.Body[j]);
                                                justeNonTerminal = false;
                                            }
                                        }
                                        break;
                                    }
                                }
                                for (int j = i + 1; j < production.Body.Count(); j++)
                                {
                                    if (production.Body[j].Type == SymbolType.Terminal)
                                    {
                                        contientTjrsEpsilon = false;
                                        break;
                                    } else if (production.Body[j].Type == SymbolType.Nonterminal)
                                    {
                                        if (!(First[production.Body[j]].Contains(Symbol.Epsilon)))
                                        {
                                            contientTjrsEpsilon = false;
                                            break;
                                        }
                                    }
                                }
                                if (justeNonTerminal && contientTjrsEpsilon)
                                {
                                    foreach (Symbol symbol in Follow[production.Head])
                                    {
                                        if (!(Follow[production.Body[i]].Contains(symbol)))
                                        {
                                            Follow[production.Body[i]].Add(symbol);
                                        }
                                    }
                                }
                            }
                            else
                            {
                                foreach (Symbol symbol in Follow[production.Head])
                                {
                                    if (!(Follow[production.Body[i]].Contains(symbol)))
                                    {
                                        Follow[production.Body[i]].Add(symbol);
                                    }
                                }
                            }
                        }
                    }
                }
                foreach (var objet in Follow)
                {
                    if (objet.Value.Count() != tempFollow[objet.Key])
                    {
                        changeNoticed = true;
                        break;
                    }
                }
            } while (changeNoticed);
        }
    }
}
