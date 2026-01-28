using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SyntaxAnalysis.ParsingTables;

namespace SyntaxAnalysis.Actions
{
    public class GotoAction(State state) : IParsingAction
    {
        public string Name { get; } = state.Representative.Name;
        public State State { get; } = state;

        public void Execute(ParsingContext context)
        {
            context.StateStack.Push(State);
        }
    }
}
