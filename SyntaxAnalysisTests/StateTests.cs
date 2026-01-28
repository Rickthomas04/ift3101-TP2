using SyntaxAnalysis.Grammar;
using SyntaxAnalysis.ParsingTables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SyntaxAnalysisTests
{
    public class StateTests
    {
        private Symbol _representative;
        private Symbol _other;
        private Symbol _terminal;

        private Production _production;
        private Production _otherProduction;
        private HashSet<Item> _kernel;
        private ContextFreeGrammar _grammar;

        [SetUp]
        public void Setup()
        {
            _representative = new(SymbolType.Nonterminal, "representative");
            _other = new(SymbolType.Nonterminal, "other");
            _terminal = new(SymbolType.Terminal, "terminal");

            _production = new(_representative, [_terminal]);
            _otherProduction = new(_other, [_terminal]);
            _kernel = [Item.Fetch(_production, 0)];
            _grammar = new(_representative, [_production]);
        }

        [Test]
        public void Constructor_WhenRepresentativeIsNotInGrammar_ShouldThrowException()
        {
            Assert.Throws<Exception>(() => new State(_other, _kernel, _grammar));
        }

        [Test]
        public void Constructor_WhenKernelIsEmpty_ShouldThrowException()
        {
            _kernel.Clear();

            Assert.Throws<Exception>(() => new State(_representative, _kernel, _grammar));
        }

        [Test]
        public void Constructor_WhenKernelItemProductionIsNotInGrammar_ShouldThrowException()
        {
            _kernel.Add(Item.Fetch(_otherProduction, 0));

            Assert.Throws<Exception>(() => new State(_representative, _kernel, _grammar));
        }
    }
}
