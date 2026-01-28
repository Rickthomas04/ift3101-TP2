using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SyntaxAnalysis.Grammar;

namespace SyntaxAnalysis.ParsingTables
{
    public interface IParsingTable
    {
        State StartState { get; }
        void ExecuteAction(State state, Symbol symbol, ParsingContext context);
    }
}
