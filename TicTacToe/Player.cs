using System;
using System.Collections.Generic;
using System.Text;

namespace TicTacToe
{
    internal class Player
    {
        public string Name { get; }
        public Symbol Symbol { get; }

        public Player(string name, Symbol symbol)
        {
            Name = name;
            Symbol = symbol;
        }

    }
}
