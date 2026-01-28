using SyntaxAnalysis.Grammar;

namespace SyntaxAnalysisTests
{
    public class FirstFollowTests
    {
        private Symbol S;
        private Symbol A;
        private Symbol B;
        private Symbol C;
        private Symbol a;
        private Symbol b;
        private Symbol c;
        private Symbol d;

        [SetUp]
        public void Setup()
        {
            S = new(SymbolType.Nonterminal, "S");
            A = new(SymbolType.Nonterminal, "A");
            B = new(SymbolType.Nonterminal, "B");
            C = new(SymbolType.Nonterminal, "C");
            a = new(SymbolType.Terminal, "a");
            b = new(SymbolType.Terminal, "b");
            c = new(SymbolType.Terminal, "c");
            d = new(SymbolType.Terminal, "d");
        }

        [Test]
        public void FirstFollow_Exercise1A()
        {
            HashSet<Production> productions =
            [
                new(S, [A, B, C]),
                new(A, [a]),
                new(A, [Symbol.Epsilon]),
                new(B, [b]),
                new(B, [Symbol.Epsilon]),
                new(C, [c]),
                new(C, [Symbol.Epsilon]),
            ];
            ContextFreeGrammar grammar = new(S, productions);

            Assert.Multiple(() =>
            {
                Assert.That(grammar.First[S], Is.EquivalentTo(new HashSet<Symbol>() { a, b, c, Symbol.Epsilon }));
                Assert.That(grammar.First[A], Is.EquivalentTo(new HashSet<Symbol>() { a, Symbol.Epsilon }));
                Assert.That(grammar.First[B], Is.EquivalentTo(new HashSet<Symbol>() { b, Symbol.Epsilon }));
                Assert.That(grammar.First[C], Is.EquivalentTo(new HashSet<Symbol>() { c, Symbol.Epsilon }));
            });
            Assert.Multiple(() =>
            {
                Assert.That(grammar.Follow[S], Is.EquivalentTo(new HashSet<Symbol>() { Symbol.End }));
                Assert.That(grammar.Follow[A], Is.EquivalentTo(new HashSet<Symbol>() { b, c, Symbol.End }));
                Assert.That(grammar.Follow[B], Is.EquivalentTo(new HashSet<Symbol>() { c, Symbol.End }));
                Assert.That(grammar.Follow[C], Is.EquivalentTo(new HashSet<Symbol>() { Symbol.End }));
            });
        }

        [Test]
        public void FirstFollow_Exercise1B()
        {
            HashSet<Production> productions =
            [
                new(S, [A, B, C]),
                new(A, [a, A]),
                new(A, [Symbol.Epsilon]),
                new(B, [b, B]),
                new(B, [Symbol.Epsilon]),
                new(C, [c, C]),
                new(C, [Symbol.Epsilon]),
            ];
            ContextFreeGrammar grammar = new(S, productions);

            Assert.Multiple(() =>
            {
                Assert.That(grammar.First[S], Is.EquivalentTo(new HashSet<Symbol>() { a, b, c, Symbol.Epsilon }));
                Assert.That(grammar.First[A], Is.EquivalentTo(new HashSet<Symbol>() { a, Symbol.Epsilon }));
                Assert.That(grammar.First[B], Is.EquivalentTo(new HashSet<Symbol>() { b, Symbol.Epsilon }));
                Assert.That(grammar.First[C], Is.EquivalentTo(new HashSet<Symbol>() { c, Symbol.Epsilon }));
            });
            Assert.Multiple(() =>
            {
                Assert.That(grammar.Follow[S], Is.EquivalentTo(new HashSet<Symbol>() { Symbol.End }));
                Assert.That(grammar.Follow[A], Is.EquivalentTo(new HashSet<Symbol>() { b, c, Symbol.End }));
                Assert.That(grammar.Follow[B], Is.EquivalentTo(new HashSet<Symbol>() { c, Symbol.End }));
                Assert.That(grammar.Follow[C], Is.EquivalentTo(new HashSet<Symbol>() { Symbol.End }));
            });
        }

        [Test]
        public void FirstFollow_Exercise1C()
        {
            HashSet<Production> productions =
            [
                new(S, [A, B, C]),
                new(A, [a, A]),
                new(A, [c]),
                new(B, [b, B]),
                new(B, [Symbol.Epsilon]),
                new(C, [c, C]),
                new(C, [a]),
            ];
            ContextFreeGrammar grammar = new(S, productions);

            Assert.Multiple(() =>
            {
                Assert.That(grammar.First[S], Is.EquivalentTo(new HashSet<Symbol>() { a, c }));
                Assert.That(grammar.First[A], Is.EquivalentTo(new HashSet<Symbol>() { a, c }));
                Assert.That(grammar.First[B], Is.EquivalentTo(new HashSet<Symbol>() { b, Symbol.Epsilon }));
                Assert.That(grammar.First[C], Is.EquivalentTo(new HashSet<Symbol>() { a, c }));
            });
            Assert.Multiple(() =>
            {
                Assert.That(grammar.Follow[S], Is.EquivalentTo(new HashSet<Symbol>() { Symbol.End }));
                Assert.That(grammar.Follow[A], Is.EquivalentTo(new HashSet<Symbol>() { a, b, c }));
                Assert.That(grammar.Follow[B], Is.EquivalentTo(new HashSet<Symbol>() { a, c }));
                Assert.That(grammar.Follow[C], Is.EquivalentTo(new HashSet<Symbol>() { Symbol.End }));
            });
        }

        [Test]
        public void FirstFollow_Exercise1D()
        {
            HashSet<Production> productions =
            [
                new(S, [A, B, C]),
                new(A, [a, A]),
                new(A, [b]),
                new(B, [b, S, B]),
                new(B, [Symbol.Epsilon]),
                new(C, [c, C]),
                new(C, [a]),
            ];
            ContextFreeGrammar grammar = new(S, productions);

            Assert.Multiple(() =>
            {
                Assert.That(grammar.First[S], Is.EquivalentTo(new HashSet<Symbol>() { a, b }));
                Assert.That(grammar.First[A], Is.EquivalentTo(new HashSet<Symbol>() { a, b }));
                Assert.That(grammar.First[B], Is.EquivalentTo(new HashSet<Symbol>() { b, Symbol.Epsilon }));
                Assert.That(grammar.First[C], Is.EquivalentTo(new HashSet<Symbol>() { a, c }));
            });
            Assert.Multiple(() =>
            {
                Assert.That(grammar.Follow[S], Is.EquivalentTo(new HashSet<Symbol>() { a, b, c, Symbol.End }));
                Assert.That(grammar.Follow[A], Is.EquivalentTo(new HashSet<Symbol>() { a, b, c }));
                Assert.That(grammar.Follow[B], Is.EquivalentTo(new HashSet<Symbol>() { a, c }));
                Assert.That(grammar.Follow[C], Is.EquivalentTo(new HashSet<Symbol>() { a, b, c, Symbol.End }));
            });
        }

        [Test]
        public void FirstFollow_Exercise1E()
        {
            HashSet<Production> productions =
            [
                new(S, [B, C]),
                new(A, [b, A]),
                new(A, [d]),
                new(B, [A, B]),
                new(B, [Symbol.Epsilon]),
                new(C, [a, S, c]),
                new(C, [Symbol.Epsilon]),
            ];
            ContextFreeGrammar grammar = new(S, productions);

            Assert.Multiple(() =>
            {
                Assert.That(grammar.First[S], Is.EquivalentTo(new HashSet<Symbol>() { a, b, d, Symbol.Epsilon }));
                Assert.That(grammar.First[A], Is.EquivalentTo(new HashSet<Symbol>() { b, d }));
                Assert.That(grammar.First[B], Is.EquivalentTo(new HashSet<Symbol>() { b, d, Symbol.Epsilon }));
                Assert.That(grammar.First[C], Is.EquivalentTo(new HashSet<Symbol>() { a, Symbol.Epsilon }));
            });
            Assert.Multiple(() =>
            {
                Assert.That(grammar.Follow[S], Is.EquivalentTo(new HashSet<Symbol>() { c, Symbol.End }));
                Assert.That(grammar.Follow[A], Is.EquivalentTo(new HashSet<Symbol>() { a, b, c, d, Symbol.End }));
                Assert.That(grammar.Follow[B], Is.EquivalentTo(new HashSet<Symbol>() { a, c, Symbol.End }));
                Assert.That(grammar.Follow[C], Is.EquivalentTo(new HashSet<Symbol>() { c, Symbol.End }));
            });
        }
    }
}