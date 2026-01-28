using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SyntaxAnalysis.Grammar;

namespace SyntaxAnalysis.ParsingTables
{
    public class Item
    {
        private static readonly Dictionary<Production, List<Item?>> _cache = [];

        public string Name { get; }
        public Production Production { get; }
        public int Position { get; }
        public List<Symbol> Prefix { get; }
        public List<Symbol> Suffix { get; }

        public bool IsComplete => Suffix.Count == 0;

        public static Item Fetch(Production production, int position)
        {
            ValidatePosition(production, position);

            // Ensure production items exist in cache.
            if (!_cache.TryGetValue(production, out List<Item?>? items))
            {
                int count = production.Body.Count + 1;
                if (production.IsEmpty)
                {
                    count--;
                }

                items = new(new Item[count]);
                _cache.Add(production, items);
            }

            // Try to retrieve item from cache.
            Item? item = items[position];
            if (item is not null)
            {
                return item;
            }

            // Add new item to cache.
            Item newItem = new(production, position);
            items[position] = newItem;
            return newItem;
        }

        private static void ValidatePosition(Production production, int position)
        {
           if (position < 0)
           {
                throw new Exception("Position must be higher or equal to 0");
           }
           if (position > production.Body.Count())
           {
                throw new Exception("Position must be lower or equal to the amount of symbols in the body");
           }
           if (position > 0 && production.Body.Count() == 1 && production.Body.Contains(Symbol.Epsilon))
           {
                throw new Exception("Positon cannot be higher than 0 if the body only contains epsilon");
           }
        }

        private Item(Production production, int position)
        {
            Production = production;
            Position = position;
            Prefix = production.Body[..position];
            Suffix = production.Body[position..];

            string prefixNames = string.Join("", Prefix.Select(symbol => symbol.Name));
            string suffixNames = string.Join("", Suffix.Select(symbol => symbol.Name));
            Name = $"[{production.Head.Name} -> {prefixNames}·{suffixNames}]";
        }
    }
}
