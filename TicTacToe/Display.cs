namespace TicTacToe
{
    internal class Display
    {
        public void ShowMessage(string message)
        {
            Console.WriteLine(message);
        }

        public void ShowBoard(Board board)
        {

            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    Symbol symbol = board.GetCell(new Position(row, col));
                    string text = " ";
                    if (symbol == Symbol.X)
                    {
                        text = "X";
                    }
                    else if (symbol == Symbol.O)
                    {
                        text = "O";
                    }

                    Console.Write($" {text} ");

                    if (col < 2)
                        Console.Write("|");
                }
                Console.WriteLine();

                if (row < 2)
                    Console.WriteLine("---+---+---");
            }
        }

        public Position GetMove(Player currentPlayer)
        {
            while (true)
            {
                ShowMessage($"{currentPlayer.Name} ({currentPlayer.Symbol}), enter row (0-2): ");
                string? rowInput = Console.ReadLine()?.Trim(); 
                if(!int.TryParse(rowInput, out int row) || row < 0 || row > 2)
                {
                    ShowMessage("Invalid input. Please enter a number between 0 and 2");
                    continue;
                }

                ShowMessage($"{currentPlayer.Name} ({currentPlayer.Symbol}), enter column (0-2): ");
                string?  colInput = Console.ReadLine()?.Trim();
                if(!int.TryParse(colInput, out int col) || col < 0 || col > 2)
                {
                    ShowMessage("Invalid input. Please enter a number between 0 and 2");
                    continue;
                }

                return new Position(row, col);
            }
        }
    }
}
