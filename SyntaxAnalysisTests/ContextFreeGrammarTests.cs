using SyntaxAnalysis;
using SyntaxAnalysis.Grammar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SyntaxAnalysisTests
{
    public class ContextFreeGrammarTests
    {
        private Symbol _start;
        private Symbol _defined;
        private Symbol _other;

        [SetUp]
        public void Setup()
        {
            _start = new(SymbolType.Nonterminal, "start");
            _defined = new(SymbolType.Nonterminal, "defined");
            _other = new(SymbolType.Nonterminal, "other");
        }

        [Test]
        public void Constructor_WhenStartIsNotDefined_ShouldThrowException()
        {
            HashSet<Production> productions =
            [
                new(_defined, [Symbol.Epsilon]),
            ];

            Assert.Throws<Exception>(() => new ContextFreeGrammar(_start, productions));
        }

        [Test]
        public void Constructor_WhenNonterminalIsNotDefined_ShouldThrowException()
        {
            HashSet<Production> productions =
            [
                new(_start, [_defined]),
                new(_defined, [_other]),
            ];

            Assert.Throws<Exception>(() => new ContextFreeGrammar(_start, productions));
        }

        [Test]
        public void Constructor_WhenNonterminalOtherThanStartIsNotReachable_ShouldThrowException()
        {
            HashSet<Production> productions =
            [
                new(_start, [Symbol.Epsilon]),
                new(_other, [Symbol.Epsilon]),
            ];

            Assert.Throws<Exception>(() => new ContextFreeGrammar(_start, productions));
        }
    }
}
