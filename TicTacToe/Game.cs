using System;
using System.Collections.Generic;
using System.Text;

namespace TicTacToe
{
    internal class Game
    {
        private readonly Board _board;
        private readonly Display _display;
        private readonly Player[] _players;
        private int _currentPlayerIndex;

        public Game()
        {
            _board = new Board();
            _display = new Display();
            _players = [new Player("Player 1", Symbol.X), new Player("Player 2", Symbol.O)];
            _currentPlayerIndex = 0;
        }

        public void Run()
        {
            while (true)
            {
                Player currentPlayer = _players[_currentPlayerIndex];
                _display.ShowBoard(_board);
                Position move = _display.GetMove(currentPlayer);
                if (!_board.PlaceMark(move, currentPlayer.Symbol))
                {
                    _display.ShowMessage("That cell is already occupied. Try again.");
                    continue;
                }
                if (_board.HasWinner())
                {
                    _display.ShowBoard(_board);
                    _display.ShowMessage($"{currentPlayer.Name} wins!");
                    break;
                }

                if (_board.IsFull())
                {
                    _display.ShowBoard(_board);
                    _display.ShowMessage("It's a draw!");
                    break;
                }

                _currentPlayerIndex = (_currentPlayerIndex + 1) % 2;

            }
        }
    }
}
