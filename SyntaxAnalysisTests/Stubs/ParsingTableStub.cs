using SyntaxAnalysis;
using SyntaxAnalysis.Grammar;
using SyntaxAnalysis.ParsingTables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SyntaxAnalysisTests.Stubs
{
    internal class ParsingTableStub : IParsingTable
    {
        public State StartState => throw new NotImplementedException();

        public void ExecuteAction(State state, Symbol symbol, ParsingContext context)
        {
            throw new NotImplementedException();
        }
    }
}
