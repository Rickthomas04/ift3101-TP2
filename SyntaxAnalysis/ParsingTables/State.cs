using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SyntaxAnalysis.Grammar;

namespace SyntaxAnalysis.ParsingTables
{
    public class State
    {
        public Symbol Representative { get; }
        public HashSet<Item> Kernel { get; }
        public HashSet<Item> Items { get; }
        public Dictionary<Symbol, State> Transitions { get; }

        private readonly ContextFreeGrammar _grammar;

        public State(Symbol representative, HashSet<Item> kernel, ContextFreeGrammar grammar)
        {
            Validate(representative, kernel, grammar);

            Representative = representative;
            _grammar = grammar;

            Kernel = kernel;
            Items = KernelClosure();
            Transitions = [];
        }

        private static void Validate(Symbol representative, HashSet<Item> kernel, ContextFreeGrammar grammar)
        {
            if (!(grammar.Terminals.Contains(representative)) && !(grammar.Nonterminals.Contains(representative)) && !(grammar.StartProduction.Body.Contains(representative)) && (representative != grammar.StartProduction.Head))
            {
                throw new Exception("Representative symbol " + representative.Name + " of state must exist in the grammar");
            }
            if (kernel.Count() == 0)
            {
                throw new Exception("Kernel cannot be empty");
            }
            foreach (Item item in kernel)
            {
                if (!(grammar.Productions.Contains(item.Production)))
                {
                    if (item.Production.Head != grammar.StartProduction.Head)
                    {
                        throw new Exception("Every item production in the kernel must be contained in the grammar");
                    }
                }
            }
        }

        public State? AddTransition(Symbol symbol, HashSet<State> collection)
        {
            State? newState = null;
            HashSet<Item> kernel = GotoKernel(symbol);
            // Only add transition if kernel is not empty.
            if (kernel.Count > 0)
            {
                // Try to retrieve state from collection.
                foreach (State state in collection)
                {
                    if (state.Kernel.SetEquals(kernel))
                    {
                        newState = state;
                        break;
                    }
                }

                // Add new state to transitions.
                newState ??= new(symbol, kernel, _grammar);
                Transitions.Add(symbol, newState);
            }
            return newState;
        }

        private HashSet<Item> KernelClosure()
        {
            HashSet<Item> tempClosure = [];
            HashSet<Item> Closure = [];
            foreach (Item item in Kernel)
            {
                Closure.Add(item);
            }
            bool changeNoticed = false;
            do
            {
                changeNoticed = false;
                tempClosure.Clear();
                foreach (Item item in Closure.ToList())
                {
                    tempClosure.Add(item);
                }
                foreach (Item item in Closure.ToList())
                {
                    if (item.Suffix.Count() > 0)
                    {
                        if (item.Suffix.First().Type == SymbolType.Nonterminal)
                        {
                            foreach (Production regle in _grammar.Productions)
                            {
                                if (regle.Head == item.Suffix.First())
                                {
                                    Item newItem = Item.Fetch(regle, 0);
                                    if (!(Closure.Contains(newItem)))
                                    {
                                        Closure.Add(newItem);
                                    }
                                }
                            }
                        }
                    }
                }
                if (tempClosure.Count() != Closure.Count())
                {
                    changeNoticed = true;
                }
            } while (changeNoticed);
            return Closure;
        }

        private HashSet<Item> GotoKernel(Symbol symbol)
        {
            HashSet<Item> IPrime = [];
            foreach (Item item in Items)
            {
                if (item.Suffix.Count() > 0)
                {
                    if (item.Suffix.First() == symbol)
                    {
                        IPrime.Add(Item.Fetch(item.Production, item.Position + 1));
                    }
                }
            }
            return IPrime;
        }
    }
}
