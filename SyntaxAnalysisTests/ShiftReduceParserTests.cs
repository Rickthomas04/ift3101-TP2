using SyntaxAnalysis;
using SyntaxAnalysis.Grammar;
using SyntaxAnalysisTests.Stubs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SyntaxAnalysisTests
{
    public class ShiftReduceParserTests
    {
        private ShiftReduceParser _parser;
        private Token _token;

        [SetUp]
        public void Setup()
        {
            ParsingTableStub table = new();
            _parser = new(table);

            Symbol symbol = new(SymbolType.Terminal, "name");
            _token = new(symbol, "lexeme");
        }

        [Test]
        public void Parse_WhenInputIsEmpty_ShouldThrowException()
        {
            List<Token> tokens = [];

            Assert.Throws<Exception>(() => _parser.Parse(tokens));
        }

        [Test]
        public void Parse_WhenEndTokenIsNotAtEndOfInput_ShouldThrowException()
        {
            List<Token> tokens = [_token];

            Assert.Throws<Exception>(() => _parser.Parse(tokens));
        }

        [Test]
        public void Parse_WhenEndTokenIsInMiddleOfInput_ShouldThrowException()
        {
            List<Token> tokens = [Token.End, _token, Token.End];

            Assert.Throws<Exception>(() => _parser.Parse(tokens));
        }
    }
}
