using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace main_assignment
{
    internal class Game
    {
        // Player, computer and log objects
        private Player player;
        private Computer computer;
        private GameLog log;

        // Random number generator
        private Random rng = new Random();

        // Tracks wins, losses and draws across multiple games
        private static int totalWins = 0;
        private static int totalLosses = 0;
        private static int totalDraws = 0;

        // Sets up the game
        public Game()
        {
            log = new GameLog();

            ShowWelcomeScreen();

            // Ask for name and make sure it is not empty
            string playerName = "";
            while (string.IsNullOrWhiteSpace(playerName))
            {
                Console.Write("Enter your name: ");
                playerName = Console.ReadLine().Trim();
                if (string.IsNullOrWhiteSpace(playerName))
                {
                    Console.WriteLine("Name cannot be empty. Please try again.");
                }
            }

            player = new Player(playerName);
            computer = new Computer();

            Console.WriteLine($"\nWelcome, {playerName}! The battle is on!");
            Console.WriteLine("Lowest score takes the crown!\n");

            log.StartLog(playerName);
        }

        // Shows the welcome banner
        private void ShowWelcomeScreen()
        {
            Console.WriteLine("==============================");
            Console.WriteLine("        WAR OF CARDS          ");
            Console.WriteLine("   Outsmart. Outlast. Win.    ");
            Console.WriteLine("==============================");
            Console.WriteLine();
        }

        // Deals a single random card
        private Card DealCard()
        {
            int value = rng.Next(1, 9);
            return new Card(value);
        }

        // Deals two cards to player and computer
        private void DealCards()
        {
            player.FirstCard = DealCard();
            player.SecondCard = DealCard();
            computer.FirstCard = DealCard();
            computer.SecondCard = DealCard();
        }

        // Validates yes or no input
        private string GetYesNoInput(string prompt)
        {
            string input = "";
            while (input != "yes" && input != "no")
            {
                Console.Write(prompt);
                input = Console.ReadLine().ToLower().Trim();
                if (input != "yes" && input != "no")
                {
                    Console.WriteLine("Please type yes or no only.");
                }
            }
            return input;
        }

        // Validates card choice input
        private string GetCardChoiceInput()
        {
            string input = "";
            while (input != "1" && input != "2")
            {
                Console.Write("Which card do you want to swap? (1 or 2): ");
                input = Console.ReadLine().Trim();
                if (input != "1" && input != "2")
                {
                    Console.WriteLine("Please enter 1 or 2 only.");
                }
            }
            return input;
        }

        // Handles the player turn
        private bool PlayerTurn(int round)
        {
            Console.WriteLine("\n--- Your Turn ---");
            player.ShowCards();

            string choice = GetYesNoInput("Do you want to swap a card? (yes/no): ");
            log.WriteLog($"{player.Name} chose to {choice} in round {round}");

            if (choice == "no")
            {
                return false;
            }

            string cardChoice = GetCardChoiceInput();

            if (cardChoice == "1")
            {
                player.FirstCard = DealCard();
                log.WriteLog($"{player.Name} swapped card 1 in round {round}");
            }
            else
            {
                player.SecondCard = DealCard();
                log.WriteLog($"{player.Name} swapped card 2 in round {round}");
            }

            return true;
        }

        // Handles the computer turn
        // Computer now picks the highest card to swap instead of a random one
        private void ComputerTurn(int round)
        {
            if (computer.WantsToSwap())
            {
                int cardToSwap = computer.ChooseCardToSwap();

                if (cardToSwap == 1)
                {
                    computer.FirstCard = DealCard();
                }
                else
                {
                    computer.SecondCard = DealCard();
                }

                log.WriteLog($"Computer swapped card {cardToSwap} in round {round}");
            }
            else
            {
                log.WriteLog($"Computer stuck with cards in round {round}");
            }
        }

        // Shows a summary after each round
        private void ShowRoundSummary(int round)
        {
            Console.WriteLine("\n------------------------------");
            Console.WriteLine($"      ROUND {round} SUMMARY");
            Console.WriteLine("------------------------------");
            Console.WriteLine($"Your score:     {player.GetScore()}");
            Console.WriteLine("Computer score: (hidden until end)");

            if (player.GetScore() < computer.GetScore())
            {
                Console.WriteLine(">> You are ahead!");
            }
            else if (player.GetScore() > computer.GetScore())
            {
                Console.WriteLine(">> Computer is ahead!");
            }
            else
            {
                Console.WriteLine(">> Scores are level!");
            }
        }

        // Shows the win/loss/draw record after each game
        private void ShowRecord()
        {
            Console.WriteLine("\n------------------------------");
            Console.WriteLine("       YOUR GAME RECORD");
            Console.WriteLine("------------------------------");
            Console.WriteLine($"Wins   : {totalWins}");
            Console.WriteLine($"Losses : {totalLosses}");
            Console.WriteLine($"Draws  : {totalDraws}");
            Console.WriteLine("------------------------------");
        }

        // Runs the full game
        public void Play()
        {
            DealCards();

            for (int round = 1; round <= 3; round++)
            {
                Console.WriteLine($"\n==============================");
                Console.WriteLine($"         ROUND {round} OF 3");
                Console.WriteLine($"==============================");
                log.WriteRound(round);

                bool continueGame = PlayerTurn(round);
                if (!continueGame)
                {
                    Console.WriteLine("\nYou chose to stick! Ending game...");
                    break;
                }

                ComputerTurn(round);
                ShowRoundSummary(round);
            }

            Console.WriteLine("\n==============================");
            Console.WriteLine("          GAME OVER");
            Console.WriteLine("==============================");

            Console.WriteLine("\n--- Final Results ---");
            player.ShowCards();
            computer.ShowCards();

            int playerScore = player.GetScore();
            int computerScore = computer.GetScore();

            log.WriteLog($"\nFinal - {player.Name} score: {playerScore}, Computer score: {computerScore}");

            if (playerScore < computerScore)
            {
                Console.WriteLine($"\n{player.Name} wins! Well played!");
                log.WriteLog($"{player.Name} won the game!");
                totalWins++;
            }
            else if (computerScore < playerScore)
            {
                Console.WriteLine("\nComputer wins this time!");
                log.WriteLog("Computer won the game!");
                totalLosses++;
            }
            else
            {
                int playerTotal = player.FirstCard.Value + player.SecondCard.Value;
                int computerTotal = computer.FirstCard.Value + computer.SecondCard.Value;

                if (playerTotal < computerTotal)
                {
                    Console.WriteLine($"\nDraw on score! {player.Name} wins on lowest total!");
                    log.WriteLog($"Draw! {player.Name} won on lowest total!");
                    totalWins++;
                }
                else if (computerTotal < playerTotal)
                {
                    Console.WriteLine("\nDraw on score! Computer wins on lowest total!");
                    log.WriteLog("Draw! Computer won on lowest total!");
                    totalLosses++;
                }
                else
                {
                    Console.WriteLine("\nComplete tie! No winner this time!");
                    log.WriteLog("Complete tie - no winner!");
                    totalDraws++;
                }
            }

            // Show record after every game
            ShowRecord();
            log.WriteLog($"Record - Wins: {totalWins}, Losses: {totalLosses}, Draws: {totalDraws}");

            string playAgain = GetYesNoInput("\nWould you like to play again? (yes/no): ");
            if (playAgain == "yes")
            {
                Game newGame = new Game();
                newGame.Play();
            }
            else
            {
                Console.WriteLine("\nThanks for playing! Check gamelog.txt for the full game log.");
                Console.WriteLine("Goodbye!");
            }
        }
    }
}