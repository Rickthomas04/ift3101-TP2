using SyntaxAnalysis.Grammar;
using SyntaxAnalysis;
using SyntaxAnalysisTests.Stubs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SyntaxAnalysis.ParsingTables;

namespace SyntaxAnalysisTests
{
    public class ClosureGotoTests
    {
        private Symbol S;
        private Symbol A;
        private Symbol B;
        private Symbol a;
        private Symbol b;

        [SetUp]
        public void Setup()
        {
            S = new(SymbolType.Nonterminal, "S");
            A = new(SymbolType.Nonterminal, "A");
            B = new(SymbolType.Nonterminal, "B");
            a = new(SymbolType.Terminal, "a");
            b = new(SymbolType.Terminal, "b");
        }

        [Test]
        public void ClosureGoto_Exercise1A()
        {
            Production production1 = new(S, [A, B]);
            Production production2 = new(A, [A, a]);
            Production production3 = new(A, [Symbol.Epsilon]);
            Production production4 = new(B, [B, b]);
            Production production5 = new(B, [Symbol.Epsilon]);
            HashSet<Production> productions =
            [
                production1,
                production2,
                production3,
                production4,
                production5,
            ];
            ContextFreeGrammar grammar = new(S, productions);
            SimpleParsingTable table = new(grammar);

            HashSet<Item> expectedState0 =
            [
                Item.Fetch(grammar.StartProduction, 0),
                Item.Fetch(production1, 0),
                Item.Fetch(production2, 0),
                Item.Fetch(production3, 0),
            ];
            HashSet<Item> expectedState1 =
            [
                Item.Fetch(grammar.StartProduction, 1),
            ];
            HashSet<Item> expectedState2 =
            [
                Item.Fetch(production1, 1),
                Item.Fetch(production2, 1),
                Item.Fetch(production4, 0),
                Item.Fetch(production5, 0),
            ];
            HashSet<Item> expectedState3 =
            [
                Item.Fetch(production1, 2),
                Item.Fetch(production4, 1),
            ];
            HashSet<Item> expectedState4 =
            [
                Item.Fetch(production2, 2),
            ];
            HashSet<Item> expectedState5 =
            [
                Item.Fetch(production4, 2),
            ];
            
            Assert.Multiple(() =>
            {
                State actualState0 = table.StartState;
                Assert.That(actualState0.Items, Is.EquivalentTo(expectedState0));
                State actualState1 = actualState0.Transitions[S];
                Assert.That(actualState1.Items, Is.EquivalentTo(expectedState1));
                State actualState2 = actualState0.Transitions[A];
                Assert.That(actualState2.Items, Is.EquivalentTo(expectedState2));
                State actualState3 = actualState2.Transitions[B];
                Assert.That(actualState3.Items, Is.EquivalentTo(expectedState3));
                State actualState4 = actualState2.Transitions[a];
                Assert.That(actualState4.Items, Is.EquivalentTo(expectedState4));
                State actualState5 = actualState3.Transitions[b];
                Assert.That(actualState5.Items, Is.EquivalentTo(expectedState5));
            });
        }

        [Test]
        public void ClosureGoto_Exercise1B()
        {
            Production production1 = new(S, [A, B]);
            Production production2 = new(A, [A, a]);
            Production production3 = new(A, [a]);
            Production production4 = new(B, [B, b]);
            Production production5 = new(B, [b]);
            HashSet<Production> productions =
            [
                production1,
                production2,
                production3,
                production4,
                production5,
            ];
            ContextFreeGrammar grammar = new(S, productions);
            SimpleParsingTable table = new(grammar);

            HashSet<Item> expectedState0 =
            [
                Item.Fetch(grammar.StartProduction, 0),
                Item.Fetch(production1, 0),
                Item.Fetch(production2, 0),
                Item.Fetch(production3, 0),
            ];
            HashSet<Item> expectedState1 =
            [
                Item.Fetch(grammar.StartProduction, 1),
            ];
            HashSet<Item> expectedState2 =
            [
                Item.Fetch(production1, 1),
                Item.Fetch(production2, 1),
                Item.Fetch(production4, 0),
                Item.Fetch(production5, 0),
            ];
            HashSet<Item> expectedState3 =
            [
                Item.Fetch(production3, 1),
            ];
            HashSet<Item> expectedState4 =
            [
                Item.Fetch(production1, 2),
                Item.Fetch(production4, 1),
            ];
            HashSet<Item> expectedState5 =
            [
                Item.Fetch(production2, 2),
            ];
            HashSet<Item> expectedState6 =
            [
                Item.Fetch(production5, 1),
            ];
            HashSet<Item> expectedState7 =
            [
                Item.Fetch(production4, 2),
            ];

            Assert.Multiple(() =>
            {
                State actualState0 = table.StartState;
                Assert.That(actualState0.Items, Is.EquivalentTo(expectedState0));
                State actualState1 = actualState0.Transitions[S];
                Assert.That(actualState1.Items, Is.EquivalentTo(expectedState1));
                State actualState2 = actualState0.Transitions[A];
                Assert.That(actualState2.Items, Is.EquivalentTo(expectedState2));
                State actualState3 = actualState0.Transitions[a];
                Assert.That(actualState3.Items, Is.EquivalentTo(expectedState3));
                State actualState4 = actualState2.Transitions[B];
                Assert.That(actualState4.Items, Is.EquivalentTo(expectedState4));
                State actualState5 = actualState2.Transitions[a];
                Assert.That(actualState5.Items, Is.EquivalentTo(expectedState5));
                State actualState6 = actualState2.Transitions[b];
                Assert.That(actualState6.Items, Is.EquivalentTo(expectedState6));
                State actualState7 = actualState4.Transitions[b];
                Assert.That(actualState7.Items, Is.EquivalentTo(expectedState7));
            });
        }

        [Test]
        public void ClosureGoto_Exercise1C()
        {
            Production production1 = new(S, [A, B]);
            Production production2 = new(A, [a, B]);
            Production production3 = new(A, [b]);
            Production production4 = new(B, [b, A]);
            Production production5 = new(B, [a]);
            HashSet<Production> productions =
            [
                production1,
                production2,
                production3,
                production4,
                production5,
            ];
            ContextFreeGrammar grammar = new(S, productions);
            SimpleParsingTable table = new(grammar);

            HashSet<Item> expectedState0 =
            [
                Item.Fetch(grammar.StartProduction, 0),
                Item.Fetch(production1, 0),
                Item.Fetch(production2, 0),
                Item.Fetch(production3, 0),
            ];
            HashSet<Item> expectedState1 =
            [
                Item.Fetch(grammar.StartProduction, 1),
            ];
            HashSet<Item> expectedState2 =
            [
                Item.Fetch(production1, 1),
                Item.Fetch(production4, 0),
                Item.Fetch(production5, 0),
            ];
            HashSet<Item> expectedState3 =
            [
                Item.Fetch(production2, 1),
                Item.Fetch(production4, 0),
                Item.Fetch(production5, 0),
            ];
            HashSet<Item> expectedState4 =
            [
                Item.Fetch(production3, 1),
            ];
            HashSet<Item> expectedState5 =
            [
                Item.Fetch(production1, 2),
            ];
            HashSet<Item> expectedState6 =
            [
                Item.Fetch(production4, 1),
                Item.Fetch(production2, 0),
                Item.Fetch(production3, 0),
            ];
            HashSet<Item> expectedState7 =
            [
                Item.Fetch(production5, 1),
            ];
            HashSet<Item> expectedState8 =
            [
                Item.Fetch(production2, 2),
            ];
            HashSet<Item> expectedState9 =
            [
                Item.Fetch(production4, 2),
            ];

            Assert.Multiple(() =>
            {
                State actualState0 = table.StartState;
                Assert.That(actualState0.Items, Is.EquivalentTo(expectedState0));
                State actualState1 = actualState0.Transitions[S];
                Assert.That(actualState1.Items, Is.EquivalentTo(expectedState1));
                State actualState2 = actualState0.Transitions[A];
                Assert.That(actualState2.Items, Is.EquivalentTo(expectedState2));
                State actualState3_0 = actualState0.Transitions[a];
                Assert.That(actualState3_0.Items, Is.EquivalentTo(expectedState3));
                State actualState4_0 = actualState0.Transitions[b];
                Assert.That(actualState4_0.Items, Is.EquivalentTo(expectedState4));
                State actualState5 = actualState2.Transitions[B];
                Assert.That(actualState5.Items, Is.EquivalentTo(expectedState5));
                State actualState6_2 = actualState2.Transitions[b];
                State actualState6_3 = actualState3_0.Transitions[b];
                Assert.That(actualState6_2.Items, Is.EquivalentTo(expectedState6));
                Assert.That(actualState6_3.Items, Is.EquivalentTo(expectedState6));
                State actualState3_6 = actualState6_2.Transitions[a];
                Assert.That(actualState3_6.Items, Is.EquivalentTo(expectedState3));
                State actualState4_6 = actualState6_2.Transitions[b];
                Assert.That(actualState4_6.Items, Is.EquivalentTo(expectedState4));
                State actualState7_2 = actualState2.Transitions[a];
                State actualState7_3 = actualState2.Transitions[a];
                Assert.That(actualState7_2.Items, Is.EquivalentTo(expectedState7));
                Assert.That(actualState7_3.Items, Is.EquivalentTo(expectedState7));
                State actualState8 = actualState3_0.Transitions[B];
                Assert.That(actualState8.Items, Is.EquivalentTo(expectedState8));
                State actualState9 = actualState6_2.Transitions[A];
                Assert.That(actualState9.Items, Is.EquivalentTo(expectedState9));
            });
        }
    }
}
