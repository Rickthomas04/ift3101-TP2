using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SyntaxAnalysis.Actions;
using SyntaxAnalysis.Grammar;

namespace SyntaxAnalysis.ParsingTables
{
    public class SimpleParsingTable : IParsingTable
    {
        public State StartState { get; }
        public HashSet<State> Collection { get; }

        public Dictionary<State, Dictionary<Symbol, IParsingAction>> _table;

        public SimpleParsingTable(ContextFreeGrammar grammar)
        {
            Item startItem = Item.Fetch(grammar.StartProduction, 0);
            StartState = new(grammar.StartProduction.Head, [startItem], grammar);
            Collection = [StartState];
            ConstructCollection(grammar);

            _table = [];
            FillTable(grammar);
        }

        private void ConstructCollection(ContextFreeGrammar grammar)
        {
            IEnumerable<Symbol> allSymbols = grammar.Nonterminals.Union(grammar.Terminals);

            Queue<State> unvisited = new(Collection);
            while (unvisited.Count > 0)
            {
                State state = unvisited.Dequeue();
                foreach (Symbol symbol in allSymbols)
                {
                    // Try to add transition.
                    State? newState = state.AddTransition(symbol, Collection);
                    if (newState is not null && Collection.Add(newState))
                    {
                        // New state must be visited.
                        unvisited.Enqueue(newState);
                    }
                }
            }
        }

        private void FillTable(ContextFreeGrammar grammar)
        {
            foreach (State state in Collection)
            {
                var dictionnaire = new Dictionary<Symbol, IParsingAction>();
                foreach (Item item in state.Items)
                {
                    if (item.Production == grammar.StartProduction && item.Position == 1 && item.Suffix.Count == 0)
                    {
                        AcceptAction action = new AcceptAction();
                        dictionnaire.Add(Symbol.End, action);
                    }
                    if (item.Production.Head != grammar.StartProduction.Head && item.Position > 0 && item.Suffix.Count == 0)
                    {
                        foreach (Symbol symbol in grammar.Follow[item.Production.Head])
                        {
                            if (symbol.Type == SymbolType.Terminal || symbol.Type == SymbolType.Special)
                            {
                                ReduceAction action = new ReduceAction(item.Production);
                                dictionnaire.Add(symbol, action);
                            }
                        }
                    }
                    if (item.Suffix.Count() > 0 && (item.Suffix.First().Type == SymbolType.Terminal || item.Suffix.First().Type == SymbolType.Special))
                    {
                        State etat;
                        if (state.Transitions.TryGetValue(item.Suffix.First(), out etat))
                        {
                            ShiftAction action = new ShiftAction(etat);
                            dictionnaire.Add(etat.Representative, action);
                        }
                    }
                }
                foreach (Symbol symbol in grammar.Nonterminals)
                {
                    State etat;
                    if (state.Transitions.TryGetValue(symbol, out etat))
                    {
                        GotoAction action = new GotoAction(etat);
                        dictionnaire.Add(etat.Representative, action);
                    }
                }
                _table.Add(state, dictionnaire);
            }
        }

        public void ExecuteAction(State state, Symbol symbol, ParsingContext context)
        {
            if (!_table.TryGetValue(state, out Dictionary<Symbol, IParsingAction>? actions))
            {
                throw new Exception($"State {state.Representative.Name} is not part of table.");
            }
            if (!actions.TryGetValue(symbol, out IParsingAction? action))
            {
                throw new Exception($"State {state.Representative.Name} has no action for symbol {symbol.Name}.");
            }

            action.Execute(context);
        }

        public string GetActionName(State state, Symbol symbol)
        {
            // Only for visualization purposes.
            if (_table.TryGetValue(state, out Dictionary<Symbol, IParsingAction>? actions))
            {
                if (actions.TryGetValue(symbol, out IParsingAction? action))
                {
                    return action.Name;
                }
            }
            return "-";
        }
    }
}
