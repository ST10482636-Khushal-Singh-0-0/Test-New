/*
 * Program.cs
 * This file contains the main entry point of the Cybersecurity Awareness Bot application.
 * It initializes the bot engine, handles user interaction, displays the UI, and manages the application lifecycle.
 */

using System;

namespace CybersecurityAwarenessBot
{
    /// <summary>
    /// The main program class that serves as the entry point for the Cybersecurity Awareness Bot application.
    /// This console application initializes the bot, handles user interaction, and manages the application lifecycle.
    /// </summary>
    class Program
    {
        /// <summary>
        /// The main entry point of the application.
        /// This method sets up the bot engine, displays the UI, prompts for user name, and enters the main interaction loop.
        /// The loop continues until the user types 'exit'.
        /// </summary>
        /// <param name="args">Command-line arguments passed to the application (not used in this implementation).</param>
        static void Main(string[] args)
        {
            // Create an instance of the BotEngine to handle user queries
            BotEngine myBot = new BotEngine();

            // Play the voice greeting to welcome the user
            ConsoleUI.PlayVoiceGreeting();

            // Display the application header with ASCII art
            ConsoleUI.DisplayHeader();

            // Variable to store the user's name input
            string? userNameInput;

            // Loop to ensure the user enters a valid name
            do
            {
                // Prompt the user to enter their name
                Console.Write("Welcome to your personalized Cybersecurity Awareness Bot! Please enter your name: ");

                // Read the user's input
                userNameInput = Console.ReadLine();

                // Check if the input is empty or whitespace
                if (string.IsNullOrWhiteSpace(userNameInput))
                {
                    // Display an error message in red if the name is invalid
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Name cannot be empty. Please enter your name.");
                    Console.ResetColor();
                }
            } while (string.IsNullOrWhiteSpace(userNameInput)); // Repeat until a valid name is entered

            // Set the user's name in the bot engine, trimming any extra whitespace
            myBot.UserName = userNameInput.Trim();

            // Display a personalized greeting message from the bot
            ConsoleUI.TypeBotMessage($"Hello, {myBot.UserName}! I am the Cybersecurity Awareness Bot, focused on protecting South Africans online. You can ask me questions, or type 'exit' to quit.");

            // Draw a divider to separate the greeting from the interaction
            ConsoleUI.DrawDivider();

            // Flag to control the main interaction loop
            bool isRunning = true;

            // Main interaction loop
            while (isRunning)
            {
                // Display the user prompt with their name
                ConsoleUI.ShowUserPrompt(myBot.UserName);

                // Read the user's input
                string? userInput = Console.ReadLine();

                // Check if the user wants to exit
                if (!string.IsNullOrWhiteSpace(userInput) && userInput.Trim().Equals("exit", StringComparison.OrdinalIgnoreCase))
                {
                    // Set the flag to false to exit the loop
                    isRunning = false;
                    break;
                }

                // Process the user's input through the bot engine and get a response
                string botResponse = myBot.ProcessInput(userInput);

                // Display the bot's response with typing effect
                ConsoleUI.TypeBotMessage(botResponse);
            }

            // Display a goodbye message
            ConsoleUI.TypeBotMessage($"Goodbye, {myBot.UserName}. Stay safe online!");

            // Draw a final divider
            ConsoleUI.DrawDivider();

            // Prompt the user to press any key to close the application
            Console.WriteLine("Press any key to close.");

            // Wait for user input before closing
            Console.ReadKey();
        }
    }
}