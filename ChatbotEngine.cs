
using System;
using System.Collections.Generic;
using System.Linq;

namespace CyberSecurityChatbot
{
    public class ChatbotEngine
    {
        private Dictionary<string, List<string>> keywordResponses;
        private Dictionary<string, string> memory;
        private Random random = new Random();

        public ChatbotEngine()
        {
            memory = new Dictionary<string, string>();

            keywordResponses = new Dictionary<string, List<string>>()
            {
                {
                    "password",
                    new List<string>()
                    {
                        "Use strong passwords with symbols and numbers.",
                        "Never reuse passwords across websites.",
                        "Enable multi-factor authentication for extra security."
                    }
                },
                {
                    "phishing",
                    new List<string>()
                    {
                        "Do not click suspicious email links.",
                        "Verify sender email addresses carefully.",
                        "Scammers often pretend to be trusted companies."
                    }
                },
                {
                    "privacy",
                    new List<string>()
                    {
                        "Review your privacy settings regularly.",
                        "Avoid sharing personal information online.",
                        "Use secure websites with HTTPS."
                    }
                },
                {
                    "scam",
                    new List<string>()
                    {
                        "Be careful of offers that seem too good to be true.",
                        "Never share OTPs or banking details.",
                        "Research companies before making payments."
                    }
                }
            };
        }

        public string GetResponse(string userInput)
        {
            string input = userInput.ToLower();

            DetectMemory(input);

            foreach (var keyword in keywordResponses.Keys)
            {
                if (input.Contains(keyword))
                {
                    return keywordResponses[keyword][random.Next(keywordResponses[keyword].Count)];
                }
            }

            if (input.Contains("more") || input.Contains("another"))
            {
                return "Always keep your software updated to stay protected.";
            }

            if (input.Contains("worried") || input.Contains("scared") || input.Contains("frustrated"))
            {
                return "I understand your concern. Cybersecurity can feel overwhelming, but staying informed helps keep you safe.";
            }

            if (memory.ContainsKey("interest"))
            {
                return "Earlier you mentioned interest in " + memory["interest"] + ". Would you like another tip about it?";
            }

            return "I am not sure I understand. Can you try rephrasing?";
        }

        private void DetectMemory(string input)
        {
            if (input.Contains("interested in privacy"))
            {
                memory["interest"] = "privacy";
            }

            if (input.Contains("interested in phishing"))
            {
                memory["interest"] = "phishing";
            }

            if (input.Contains("my name is"))
            {
                string[] words = input.Split(' ');

                for (int i = 0; i < words.Length; i++)
                {
                    if (words[i] == "is" && i + 1 < words.Length)
                    {
                        memory["name"] = words[i + 1];
                    }
                }
            }
        }
    }
}
