using System;

public class Program
{
    static char[,] pos = { { '1', '2', '3' }, { '4', '5', '6' }, { '7', '8', '9' } };//array of positions
    static int player = 1; //Player 1 is set to start game
    static int choice;
    static int iRow;
    static int iColumn;
    static int winflag = 0;
    static bool valid;

    public static void Main(string[] args)
    {
        do
        {
            Console.Clear();
            Console.WriteLine("XOXOXOXOXOXOXOXOXOXOXOX\n");
            Console.WriteLine("Welcome to Tic-Tac-Toe\n");
            Console.WriteLine("XOXOXOXOXOXOXOXOXOXOXOX\n\n");
            Console.WriteLine("Player1:X and Player2:O\n");
            if (player % 2 == 0) Console.WriteLine("Player 2's Turn\n");
            else Console.WriteLine("Player 1's Turn\n");

            ShowBoard();//Display the board with moves
            Console.Write("\nPosition you wish to place your mark (1 to 9): ");

            CheckInput();

            if(valid == true) //User hasn't played in position
            switch(player)
            {
                case 1:
                    pos[iRow, iColumn] = 'X';
                    player = 2;
                    break;

                case 2:
                    pos[iRow, iColumn] = 'O';
                    player = 1;
                    break;
            }
            else //User has played in position or position is not on the board
            {
                Console.WriteLine("Sorry, that is not a valid position.");
                Console.WriteLine("Press any key to try again");
                Console.ReadLine();
            }

            CheckWin(ref winflag);
        }
        while (winflag == 0);//Game Continues until win or draw


        Console.Clear();//Clearing before Displaying results
        ShowBoard();
        player = player == 1 ? 2 : 1;//Change player back to the last player that played

        if(winflag == -1) //Draw Conditions
        {
            Console.WriteLine("The Game was a draw");
        }
        else //Win Conditions
        {
            Console.WriteLine($"Player {player} has won");
        }

        Console.WriteLine("Thank you for playing. Press any key to exit.");
        Console.ReadKey();
    }

    private static void CheckInput()
    {
        string sChoice = Console.ReadLine();
        if (int.TryParse(sChoice, out choice) && choice > 0 && choice < 10)
        {
            iRow = choice / 3;
            iColumn = (choice-1) % 3;
            if((choice % 3)==0)
            {
                if (iRow > 0) iRow--;
                iColumn = 2;
            }

            if(pos[iRow, iColumn] != 'X' && pos[iRow, iColumn] != 'O') //Position isn't occupied
            {
                valid = true;
            }
            else
            {
                valid = false;
            }

        }
        else //Not a valid number entered
        {
            valid = false;
        }
    }


    private static void CheckWin(ref int winflag)//Win Flag Conditions
    {
        //Winning Condition For Rows
        if ((pos[0, 0] == pos[0, 1] && pos[0, 1] == pos[0, 2]) || (pos[1, 0] == pos[1, 1] && pos[1, 1] == pos[1, 2]) || (pos[2, 0] == pos[2, 1] && pos[2, 1] == pos[2, 2]))
        {
            winflag = 1;
        }
        //Winning Condition For Columns
        else if ((pos[0, 0] == pos[1, 0] && pos[1, 0] == pos[2, 0]) || (pos[0, 1] == pos[1, 1] && pos[1, 1] == pos[2, 1]) || (pos[0, 2] == pos[1, 2] && pos[1, 2] == pos[2, 2]))
        {
            winflag = 1;
        }
        //Winning Condition For Diagonals
        else if ((pos[0, 0] == pos[1, 1] && pos[1, 1] == pos[2, 2]) || (pos[2, 0] == pos[1, 1] && pos[1, 1] == pos[0, 2]))
        {
            winflag = 1;
        }
        //Draw Condition
        else if (pos[0, 0] != '1' && pos[0, 1] != '2' && pos[0, 2] != '3' && pos[1, 0] != '4' && pos[1, 1] != '5' && pos[1, 2] != '6' && pos[2, 0] != '7' && pos[2, 1] != '8' && pos[2, 2] != '9')
        {
            winflag = -1;
        }
        else
        {
            winflag = 0;
        }
    }

    private static void ShowBoard()
    {
        Console.WriteLine("     |     |      ");
        Console.WriteLine("  {0}  |  {1}  |  {2}", pos[0, 0], pos[0, 1], pos[0, 2]);
        Console.WriteLine("_____|_____|_____ ");
        Console.WriteLine("     |     |      ");
        Console.WriteLine("  {0}  |  {1}  |  {2}", pos[1, 0], pos[1, 1], pos[1, 2]);
        Console.WriteLine("_____|_____|_____ ");
        Console.WriteLine("     |     |      ");
        Console.WriteLine("  {0}  |  {1}  |  {2}", pos[2, 0], pos[2, 1], pos[2, 2]);
        Console.WriteLine("     |     |      ");
    }
}