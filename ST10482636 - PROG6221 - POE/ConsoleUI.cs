/*
 * ConsoleUI.cs
 * This file handles the console user interface for the Cybersecurity Awareness Bot.
 * It includes methods for displaying ASCII art headers, typing bot messages with effects,
 * showing user prompts, drawing dividers, and playing voice greetings.
 */

using System;
using System.Threading;
using System.Media; // Added for playing WAV files

namespace CybersecurityAwarenessBot
{
    public static class ConsoleUI
    {
        /// <summary>
        /// Plays a voice greeting using a WAV file if available.
        /// This method attempts to play the greeting.wav file located in the application directory.
        /// If the file is not found or an error occurs, it falls back to displaying a message.
        /// The method includes a short delay to simulate the greeting duration.
        /// </summary>
        public static void PlayVoiceGreeting()
        {
            // Define the path to the greeting WAV file
            // Assuming the file is in the same directory as the executable
            string greetingFilePath = "greeting.wav";

            try
            {
                // Create a new SoundPlayer instance to play the WAV file
                using (SoundPlayer player = new SoundPlayer(greetingFilePath))
                {
                    // Load the sound file into memory
                    player.Load();

                    // Play the sound asynchronously (doesn't block the thread)
                    player.Play();

                    // Wait for a short duration to allow the sound to play
                    // Adjust the sleep time based on the length of the WAV file
                    Thread.Sleep(3000); // Assuming a 3-second greeting, adjust as needed
                }
            }
            catch (Exception ex)
            {
                // If an error occurs (e.g., file not found, unsupported format), display a message
                Console.WriteLine($"[Voice greeting could not be played: {ex.Message}. Ensure greeting.wav is in the application directory.]");
                // Fallback delay
                Thread.Sleep(300);
            }
        }

        /// <summary>
        /// Displays the application header with ASCII art.
        /// This method clears the console, sets the color to cyan, and prints the guardian art slowly.
        /// It then draws a divider and resets the console color.
        /// The ASCII art represents the Cybersecurity Awareness Assistant branding.
        /// </summary>
        public static void DisplayHeader()
        {
            // Clear the console screen to prepare for the header display
            Console.Clear();

            // Set the console foreground color to cyan for the header text
            Console.ForegroundColor = ConsoleColor.Cyan;

            // Define the ASCII art string for the guardian logo
            // This art is multi-line and includes the application title
            string guardianArt = @"
 _______    __   __     _____    _______   ______    _________    _____    ___   __
/ _____ \  | |   | |   / ___ \   | ___  \  | ___ \   |___  __|   / ___ \   |   \ | |
| |        | |   | |  / /   \ \  | |  | |  | |  \ |     | |     / /   \ \  | |\ \| |
| | _____  | |   | |  | |___| |  | |__| |  | |  | |     | |     | |___| |  | | \ \ |
| | |__ |  | |   | |  | _____ |  | __  /   | |  | |     | |     | _____ |  | |  \ \|
| |   | |  | |   | |  | |   | |  | | \ \   | |  | |     | |     | |   | |  | |   | |
| |___| |  | |___| |  | |   | |  | |  | |  | |__/ |   __| |___  | |   | |  | |   | |
\_______/  \_______/  |_|   |_|  |_|  |_|  |_____/   |_______|  |_|   |_|  |_|   |_|
                                                  
 +++ MZANSI'S CYBERSECURITY AWARENESS ASSISTANT +++
";

            // Split the ASCII art into individual lines for slow printing effect
            string[] lines = guardianArt.Split(new[] { Environment.NewLine }, StringSplitOptions.None);

            // Loop through each line and print it with a delay for a typing effect
            foreach (string line in lines)
            {
                Console.WriteLine(line);
                Thread.Sleep(80); // Delay between lines for visual effect
            }

            // Draw a divider line after the header
            DrawDivider();

            // Reset the console color to default
            Console.ResetColor();
        }

        /// <summary>
        /// Types out a bot message character by character with a delay.
        /// This creates a typing effect for the bot's responses.
        /// The message is prefixed with "[GUARDIAN]: " in green color.
        /// </summary>
        /// <param name="message">The message to be displayed by the bot.</param>
        public static void TypeBotMessage(string message)
        {
            // Print a newline before the message for spacing
            Console.Write("\n");

            // Set the color to green for the bot's name
            Console.ForegroundColor = ConsoleColor.Green;

            // Print the bot's name prefix
            Console.Write("[GUARDIAN]: ");

            // Reset color for the message text
            Console.ResetColor();

            // Loop through each character in the message and print with delay
            foreach (char c in message)
            {
                Console.Write(c);
                Thread.Sleep(20); // Delay per character for typing effect
            }

            // Print newlines after the message
            Console.WriteLine("\n");
        }

        /// <summary>
        /// Displays the user prompt with the user's name in yellow.
        /// This method sets the console color to yellow and prints the user's name in brackets.
        /// </summary>
        /// <param name="name">The name of the user to display in the prompt.</param>
        public static void ShowUserPrompt(string name)
        {
            // Set the console color to yellow for the user prompt
            Console.ForegroundColor = ConsoleColor.Yellow;

            // Print the user's name in uppercase within brackets
            Console.Write($"[{name.ToUpper()}]: ");

            // Reset the console color to default
            Console.ResetColor();
        }

        /// <summary>
        /// Draws a horizontal divider line across the console width.
        /// The divider is made of '=' characters in dark gray color.
        /// This is used to separate sections of the UI.
        /// </summary>
        public static void DrawDivider()
        {
            // Set the console color to dark gray for the divider
            Console.ForegroundColor = ConsoleColor.DarkGray;

            // Create a string of '=' characters equal to the console window width minus 1
            Console.WriteLine(new string('=', Console.WindowWidth - 1));

            // Reset the console color to default
            Console.ResetColor();
        }
    }
}
