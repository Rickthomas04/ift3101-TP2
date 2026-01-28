using SyntaxAnalysis.Grammar;
using SyntaxAnalysis.ParsingTables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SyntaxAnalysisTests
{
    public class ItemTests
    {
        private Symbol _nonterminal;
        private Symbol _terminal;
        private Production _production;

        [SetUp]
        public void Setup()
        {
            _nonterminal = new(SymbolType.Nonterminal, "nonterminal");
            _terminal = new(SymbolType.Terminal, "terminal");
            _production = new(_nonterminal, [_terminal, _terminal]);
        }

        [Test]
        public void Fetch_WhenPositionIsLessThanZero_ShouldThrowException()
        {
            int position = -1;

            Assert.Throws<Exception>(() => Item.Fetch(_production, position));
        }

        [Test]
        public void Fetch_WhenPositionIsGreaterThanBodySize_ShouldThrowException()
        {
            int position = _production.Body.Count + 1;

            Assert.Throws<Exception>(() => Item.Fetch(_production, position));
        }

        [Test]
        public void Fetch_WhenProductionIsEmptyAndPositionIsGreaterThanZero_ShouldThrowException()
        {
            Production production = new(_nonterminal, [Symbol.Epsilon]);
            int position = 1;

            Assert.Throws<Exception>(() => Item.Fetch(production, position));
        }
    }
}
