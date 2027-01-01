namespace TicTacToe
{
    internal class Board
    {
        private readonly Symbol[,] _cells = new Symbol[3, 3];

        public Symbol GetCell(Position position)
        {
            return _cells[position.Row, position.Column];
        }

        public bool IsCellEmpty(Position position)
        {
            return GetCell(position) == Symbol.Empty;
        }

        public bool PlaceMark(Position position, Symbol symbol)
        {
            if (!IsCellEmpty(position))
                return false;

            _cells[position.Row, position.Column] = symbol;
            return true;
        }

        public bool HasWinner()
        {
            for (int row = 0; row < 3; row++)
            {
                if (_cells[row, 0] != Symbol.Empty && _cells[row, 0] == _cells[row, 1] && _cells[row, 1] == _cells[row, 2])
                    return true;
            }

            for (int column = 0; column < 3; column++)
            {
                if (_cells[0, column] != Symbol.Empty && _cells[0, column] == _cells[1, column] && _cells[1, column] == _cells[2, column])
                    return true;
            }

            if (_cells[0, 0] != Symbol.Empty && _cells[0, 0] == _cells[1, 1] && _cells[1, 1] == _cells[2, 2])
                return true;

            if (_cells[0, 2] != Symbol.Empty && _cells[0, 2] == _cells[1, 1] && _cells[1, 1] == _cells[2, 0])
                return true;

            return false;
        }

        public bool IsFull()
        {
            for (int row = 0; row < _cells.GetLength(0); row++)
            {
                for (int column = 0; column < _cells.GetLength(1); column++)
                {
                    if (_cells[row, column] == Symbol.Empty)
                        return false;
                }
            }

            return true;
        }
    }
}
