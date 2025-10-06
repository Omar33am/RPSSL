using System;

namespace RPSSL
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] shapes = { "Rock", "Paper", "Scissors", "Spock", "Lizard" };
            int playerScore = 0;
            int computerScore = 0;
            int winningScore = 3;
            Random random = new Random();

            Console.WriteLine("Rock Paper Scissors Spock Lizard");
            Console.WriteLine("Første til " + winningScore + " point vinder");

            while (playerScore < winningScore && computerScore < winningScore)
            {
                Console.WriteLine("\nVælg: 0=Rock, 1=Paper, 2=Scissors, 3=Spock, 4=Lizard");
                int playerChoice;

                if (!int.TryParse(Console.ReadLine(), out playerChoice) || playerChoice < 0 || playerChoice > 4)
                {
                    Console.WriteLine("Ugyldigt valg.");
                    continue;
                }

                int computerChoice = random.Next(0, 5);
                Console.WriteLine("Du valgte: " + shapes[playerChoice]);
                Console.WriteLine("Computeren valgte: " + shapes[computerChoice]);

                if (playerChoice == computerChoice)
                {
                    Console.WriteLine("Uafgjort");
                }
                else if (
                    (playerChoice == 0 && (computerChoice == 2 || computerChoice == 4)) ||
                    (playerChoice == 1 && (computerChoice == 0 || computerChoice == 3)) ||
                    (playerChoice == 2 && (computerChoice == 1 || computerChoice == 4)) ||
                    (playerChoice == 3 && (computerChoice == 0 || computerChoice == 2)) ||
                    (playerChoice == 4 && (computerChoice == 3 || computerChoice == 1))
                )
                {
                    Console.WriteLine("Du vinder!");
                    playerScore++;
                }
                else
                {
                    Console.WriteLine("Computeren vinder!");
                    computerScore++;
                }

                Console.WriteLine("Stilling: Du " + playerScore + " - " + computerScore + " Computeren");
            }

            if (playerScore > computerScore)
                Console.WriteLine("\nDu vandt spillet!");
            else
                Console.WriteLine("\nComputeren vandt spillet!");
        }
    }
}
