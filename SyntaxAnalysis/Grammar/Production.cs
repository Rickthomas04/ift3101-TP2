using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SyntaxAnalysis.Grammar
{
    public class Production
    {
        public Symbol Head { get; }
        public List<Symbol> Body { get; }

        public bool IsEmpty => Body.Count == 1 && Body[0] == Symbol.Epsilon;

        public Production(Symbol head, List<Symbol> body)
        {
            Validate(head, body);

            Head = head;
            Body = body;
        }

        private static void Validate(Symbol head, List<Symbol> body)
        {
            if (head.Type != SymbolType.Nonterminal)
            {
                throw new Exception("Head symbol must be non terminal");
            }
            if (body.Count == 0)
            {
                throw new Exception("Body of the production cannot be empty");
            }
            if (body.Count > 1 && body.Contains(Symbol.Epsilon))
            {
                throw new Exception("Body cannot contain epsilon and other symbols together");
            }
            foreach (Symbol symbol in body)
            {
                if (symbol.Type == SymbolType.Special)
                {
                    if (!(symbol == Symbol.Epsilon))
                    {
                        throw new Exception("Body cannot contain a special symbol that is not epsilon");
                    }
                }
            }
        }
    }
}
