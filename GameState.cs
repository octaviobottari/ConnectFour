public class GameState
{
    public int CurrentTurn { get; private set; } = 0;
    public int PlayerTurn => (CurrentTurn % 2) + 1;

    private readonly int[] board = new int[42];

    public void ResetBoard()
    {
        Array.Fill(board, 0);
        CurrentTurn = 0;
    }

    public void PlayPiece(byte col)
    {
        if (col > 6) throw new ArgumentException("Columna inválida");

        for (int row = 5; row >= 0; row--)
        {
            int index = row * 7 + col;
            if (board[index] == 0)
            {
                board[index] = PlayerTurn;
                CurrentTurn++;
                return;
            }
        }
        throw new ArgumentException("¡Columna llena!");
    }

    public int GetPieceAt(int index)
    {
        return board[index];
    }

    public WinState CheckForWin()
    {
        // Horizontal, Vertical y Diagonales (simplificado)
        for (int row = 0; row < 6; row++)
        {
            for (int col = 0; col < 7; col++)
            {
                int p = board[row * 7 + col];
                if (p == 0) continue;

                if (col <= 3 && CheckDirection(row, col, p, 0, 1)) return p == 1 ? WinState.Player1_Wins : WinState.Player2_Wins;
                if (row <= 2 && CheckDirection(row, col, p, 1, 0)) return p == 1 ? WinState.Player1_Wins : WinState.Player2_Wins;
                if (row <= 2 && col <= 3 && CheckDirection(row, col, p, 1, 1)) return p == 1 ? WinState.Player1_Wins : WinState.Player2_Wins;
                if (row <= 2 && col >= 3 && CheckDirection(row, col, p, 1, -1)) return p == 1 ? WinState.Player1_Wins : WinState.Player2_Wins;
            }
        }

        return CurrentTurn >= 42 ? WinState.Tie : WinState.No_Winner;
    }

    private bool CheckDirection(int r, int c, int player, int dr, int dc)
    {
        for (int i = 0; i < 4; i++)
        {
            if (board[(r + i * dr) * 7 + (c + i * dc)] != player) return false;
        }
        return true;
    }

    public enum WinState { No_Winner, Player1_Wins, Player2_Wins, Tie }
}