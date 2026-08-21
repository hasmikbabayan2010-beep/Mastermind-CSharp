using System;
using System.Collections.Generic;
using System.Numerics; // <--- ADDED: Fixes the Vector2 error!
using Raylib_cs;

namespace Mastermind
{
    class Program
    {
        const int CodeLength = 4;
        const int MaxTurns = 10;
        
        // Colors mapping: R, G, B, Y, O, P
        static readonly Color[] PegColors = { Color.Red, Color.Green, Color.Blue, Color.Yellow, Color.Orange, Color.Purple };

        struct GuessRecord
        {
            public int[] PegIndices;
            public int BlackPegs;
            public int WhitePegs;
        }

        static void Main(string[] args)
        {
            // Initialize Window
            Raylib.InitWindow(600, 750, "Mastermind - Visual C# Edition");
            Raylib.SetTargetFPS(60);

            // Secret Code Generation
            Random rng = new Random();
            int[] secretCode = new int[CodeLength];
            for (int i = 0; i < CodeLength; i++)
            {
                secretCode[i] = rng.Next(PegColors.Length);
            }

            List<GuessRecord> guessHistory = new List<GuessRecord>();
            int[] currentGuess = { -1, -1, -1, -1 };
            int currentSlot = 0;
            bool gameOver = false;
            string gameStatusMessage = "Click the color palette below to build your guess!";

            while (!Raylib.WindowShouldClose())
            {
                Vector2 mousePos = Raylib.GetMousePosition();

                // Handle Input (only if game is active)
                if (!gameOver && Raylib.IsMouseButtonPressed(MouseButton.Left))
                {
                    // Check Color Selection Palette Clicks (Bottom row)
                    for (int i = 0; i < PegColors.Length; i++)
                    {
                        int paletteX = 130 + (i * 55);
                        int paletteY = 688;
                        if (Raylib.CheckCollisionPointCircle(mousePos, new Vector2(paletteX, paletteY), 20))
                        {
                            if (currentSlot < CodeLength)
                            {
                                currentGuess[currentSlot] = i;
                                currentSlot++;
                            }
                        }
                    }

                    // Check Clear Button
                    if (Raylib.CheckCollisionPointRec(mousePos, new Rectangle(480, 625, 90, 30)))
                    {
                        currentGuess = new int[] { -1, -1, -1, -1 };
                        currentSlot = 0;
                    }

                    // Check Submit Button
                    if (currentSlot == CodeLength && Raylib.CheckCollisionPointRec(mousePos, new Rectangle(480, 665, 90, 35)))
                    {
                        // Calculate Feedback
                        int black = GetBlackPegs(secretCode, currentGuess);
                        int white = GetWhitePegs(secretCode, currentGuess) - black;

                        guessHistory.Add(new GuessRecord
                        {
                            PegIndices = (int[])currentGuess.Clone(),
                            BlackPegs = black,
                            WhitePegs = white
                        });

                        if (black == CodeLength)
                        {
                            gameOver = true;
                            gameStatusMessage = "YOU WIN! Code cracked!";
                        }
                        else if (guessHistory.Count >= MaxTurns)
                        {
                            gameOver = true;
                            gameStatusMessage = "GAME OVER! Out of turns.";
                        }

                        // Reset current selection slot
                        currentGuess = new int[] { -1, -1, -1, -1 };
                        currentSlot = 0;
                    }
                }

                // ------------------ DRAWING SECTION ------------------
                Raylib.BeginDrawing();
                Raylib.ClearBackground(new Color(30, 30, 40, 255)); // Dark slate background

                // Title Banner
                Raylib.DrawText("MASTERMIND", 200, 15, 32, Color.White);
                Raylib.DrawText(gameStatusMessage, 40, 55, 18, gameOver ? Color.Yellow : Color.LightGray);
                Raylib.DrawLine(20, 80, 580, 80, Color.Gray);

                // Draw History Grid (10 Turns)
                for (int row = 0; row < MaxTurns; row++)
                {
                    int rowY = 110 + (row * 50);
                    Raylib.DrawText($"#{row + 1}", 30, rowY - 10, 20, Color.DarkGray);

                    if (row < guessHistory.Count)
                    {
                        // Draw past guess pegs
                        for (int col = 0; col < CodeLength; col++)
                        {
                            int pegX = 100 + (col * 50);
                            Color pegColor = PegColors[guessHistory[row].PegIndices[col]];
                            Raylib.DrawCircle(pegX, rowY, 18, pegColor);
                        }

                        // Draw Black/White feedback indicators
                        int bCount = guessHistory[row].BlackPegs;
                        int wCount = guessHistory[row].WhitePegs;

                        for (int f = 0; f < CodeLength; f++)
                        {
                            int fbX = 320 + (f * 25);
                            if (bCount > 0)
                            {
                                Raylib.DrawCircle(fbX, rowY, 8, Color.Black);
                                Raylib.DrawCircleLines(fbX, rowY, 8, Color.White);
                                bCount--;
                            }
                            else if (wCount > 0)
                            {
                                Raylib.DrawCircle(fbX, rowY, 8, Color.White);
                                wCount--;
                            }
                            else
                            {
                                Raylib.DrawCircleLines(fbX, rowY, 6, Color.DarkGray);
                            }
                        }
                    }
                    else
                    {
                        // Draw empty slots for future turns
                        for (int col = 0; col < CodeLength; col++)
                        {
                            int pegX = 100 + (col * 50);
                            Raylib.DrawCircleLines(pegX, rowY, 18, Color.DarkGray);
                        }
                    }
                }

                // Draw Reveal Secret Code if Game Over
                if (gameOver)
                {
                    Raylib.DrawText("SECRET:", 440, 110, 18, Color.Yellow);
                    for (int col = 0; col < CodeLength; col++)
                    {
                        int pegX = 460 + (col * 30);
                        Raylib.DrawCircle(pegX, 140, 12, PegColors[secretCode[col]]);
                    }
                }

                // Bottom Panel: Active Input Bar & Color Selector
                Raylib.DrawRectangle(0, 610, 600, 140, new Color(20, 20, 28, 255));
                Raylib.DrawLine(0, 610, 600, 610, Color.Gray);

                // Current Selection Slots
                Raylib.DrawText("Your Guess:", 20, 630, 18, Color.White);
                for (int col = 0; col < CodeLength; col++)
                {
                    int slotX = 140 + (col * 45);
                    if (currentGuess[col] != -1)
                    {
                        Raylib.DrawCircle(slotX, 638, 16, PegColors[currentGuess[col]]);
                    }
                    else
                    {
                        Raylib.DrawCircleLines(slotX, 638, 16, Color.RayWhite);
                    }
                }

                // Buttons: Clear & Submit
                Raylib.DrawRectangle(480, 625, 90, 30, Color.Maroon);
                Raylib.DrawText("CLEAR", 500, 632, 16, Color.White);

                Color submitColor = (currentSlot == CodeLength) ? Color.DarkGreen : Color.DarkGray;
                Raylib.DrawRectangle(480, 665, 90, 35, submitColor);
                Raylib.DrawText("SUBMIT", 492, 674, 16, Color.White);

                // Palette Circles
                Raylib.DrawText("Pick Pegs:", 20, 680, 18, Color.White);
                for (int i = 0; i < PegColors.Length; i++)
                {
                    int paletteX = 130 + (i * 55);
                    Raylib.DrawCircle(paletteX, 688, 20, PegColors[i]);
                    Raylib.DrawCircleLines(paletteX, 688, 20, Color.White);
                }

                Raylib.EndDrawing();
            }

            Raylib.CloseWindow();
        }

        static int GetBlackPegs(int[] secret, int[] guess)
        {
            int count = 0;
            for (int i = 0; i < CodeLength; i++)
            {
                if (secret[i] == guess[i]) count++;
            }
            return count;
        }

        static int GetWhitePegs(int[] secret, int[] guess)
        {
            int count = 0;
            List<int> secretList = new List<int>(secret);

            foreach (int g in guess)
            {
                if (secretList.Contains(g))
                {
                    count++;
                    secretList.Remove(g);
                }
            }
            return count;
        }
    }
}