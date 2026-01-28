using SyntaxAnalysis.Grammar;
using SyntaxAnalysis;
using SyntaxAnalysisTests.Stubs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SyntaxAnalysisTests
{
    public class ProductionTests
    {
        private Symbol _nonterminal;
        private Symbol _terminal;
        private Symbol _special;

        [SetUp]
        public void Setup()
        {
            _nonterminal = new(SymbolType.Nonterminal, "nonterminal");
            _terminal = new(SymbolType.Terminal, "terminal");
            _special = new(SymbolType.Special, "special");
        }

        [Test]
        public void Constructor_WhenHeadIsNotNonterminal_ShouldThrowException()
        {
            List<Symbol> body = [_terminal];

            Assert.Multiple(() =>
            {
                Assert.Throws<Exception>(() => new Production(_terminal, body));
                Assert.Throws<Exception>(() => new Production(_special, body));
            });
        }

        [Test]
        public void Constructor_WhenBodyIsEmpty_ShouldThrowException()
        {
            List<Symbol> body = [];

            Assert.Throws<Exception>(() => new Production(_nonterminal, body));
        }

        [Test]
        public void Constructor_WhenBodyHasSpecialOtherThanEpsilon_ShouldThrowException()
        {
            List<Symbol> body = [_special];

            Assert.Throws<Exception>(() => new Production(_nonterminal, body));
        }

        [Test]
        public void Constructor_WhenBodyHasEpsilonNotAlone_ShouldThrowException()
        {
            Assert.Multiple(() =>
            {
                List<Symbol> multiple = [Symbol.Epsilon, Symbol.Epsilon];
                Assert.Throws<Exception>(() => new Production(_nonterminal, multiple));

                IEnumerable<Symbol> symbols = [_nonterminal, _terminal, _special];
                foreach (Symbol symbol in symbols)
                {
                    Assert.Multiple(() =>
                    {
                        List<Symbol> preceded = [symbol, Symbol.Epsilon];
                        List<Symbol> followed = [Symbol.Epsilon, symbol];

                        Assert.Throws<Exception>(() => new Production(_nonterminal, preceded));
                        Assert.Throws<Exception>(() => new Production(_nonterminal, followed));
                    });
                }
            });
        }
    }
}
