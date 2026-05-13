/*
 * BotEngine.cs
 * This file contains the BotEngine class, which manages the core logic for the Cybersecurity Awareness Bot.
 * It handles user input processing, response generation, and stores predefined educational content
 * about cybersecurity topics relevant to South African users.
 */

using System;
using System.Collections.Generic;

namespace CybersecurityAwarenessBot
{
    // Task 7: Making use of classes for clear structure
    public class BotEngine
    {
        // Task 3: Automatic Property to store and personalize response
        // Task 2: This fulfills the requirement of using automatic properties
        public string UserName { get; set; } = "User"; 

        private readonly Dictionary<string, string> _responses;

        public BotEngine()
        {
            // Task 4: Basic Response System (Predefined responses) 
            // Using a dictionary allows us to map keywords to educational content.
            _responses = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "how are you", "I'm functional! Ready to teach you about staying safe online." },
                { "purpose", "I am the Cybersecurity Awareness Assistant. My purpose is to help you recognize and avoid common online traps like phishing scams and identity theft in South Africa." },
                { "help", "You can ask me about safe passwords, phishing emails, safe browsing, or social engineering." },
                { "password", "A strong password is essential! Use at least 12 characters, a mix of uppercase, lowercase, numbers, and symbols. Avoid common words like 'p@ssword123'." },
                { "phishing", "Phishing is when attackers send fake emails or SMSes (like fake SARS or bank alerts) to trick you into revealing personal info. Never click suspicious links." },
                { "safe browsing", "Always check if a website uses HTTPS (look for the padlock in the address bar). Avoid entering sensitive data when using public Wi-Fi." },
                { "joke", "Why don't scientists trust atoms? Because they make up everything!" },
                { "identity theft", "Identity theft is when someone steals your personal information to impersonate you. Be cautious about sharing personal details online." },
                { "social media", "Be mindful of what you share on social media. Avoid posting sensitive information like your location, phone number, or financial details." },
                { "social engineering", "This is when attackers manipulate you into giving them access or information. If an offer seems too good to be true, it's likely a scam." }
            };
        }

        // Task 2: Apply string manipulation
        public string ProcessInput(string? userInput)
        {
            // Input Validation (Task 5): Handle empty entries gracefully
            if (string.IsNullOrWhiteSpace(userInput))
            {
                return "I didn't quite catch that. Could you try typing something?";
            }

            // String Manipulation (Task 2): Normalize the input (lowercase, trim)
            string normalizedInput = userInput.Trim().ToLower();

            // Task 4: Basic Response Logic
            foreach (var response in _responses)
            {
                // Task 2: String Manipulation (Contains checks)
                if (normalizedInput.Contains(response.Key))
                {
                    return response.Value;
                }
            }

            // Input Validation (Task 5): Default response for unsupported queries
            return "I'm not sure about that specific topic yet. Try asking me about 'passwords' or 'phishing'. You can also type 'exit' to quit.";
        }
    }
}