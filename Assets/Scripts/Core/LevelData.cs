using System;
using System.Collections.Generic;

namespace MercanBahcesi.Core
{
    /// <summary>
    /// Plain level data, filled from a JSON file. Public fields are needed by Unity's JsonUtility.
    /// In the layout the first string is the top row: '.' is a random coral, '1'-'9' is waste with that health.
    /// </summary>
    [Serializable]
    public sealed class LevelData
    {
        public int number;
        public int moves;
        public int colors;
        public string[] layout;
        public GoalData[] goals;

        public Board CreateBoard(ItemFactory factory)
        {
            if (layout == null || layout.Length == 0) throw new FormatException($"Level {number}: layout is empty.");

            var board = new Board(layout[0].Length, layout.Length);
            foreach (var cell in board.AllPositions())
            {
                string line = layout[board.Height - 1 - cell.Row];
                if (line.Length != board.Width) throw new FormatException($"Level {number}: rows have different lengths.");

                char symbol = line[cell.Column];
                if (symbol >= '1' && symbol <= '9') board[cell] = factory.CreateWaste(symbol - '0');
                else if (symbol != '.') throw new FormatException($"Level {number}: unknown symbol '{symbol}'.");
            }
            return board;
        }

        public List<Goal> CreateGoals()
        {
            var result = new List<Goal>();
            foreach (var goal in goals) result.Add(goal.Create());
            return result;
        }
    }

    [Serializable]
    public sealed class GoalData
    {
        public const string Waste = "Waste";

        /// <summary>"Waste" or the name of a coral colour, for example "Red".</summary>
        public string target;
        public int amount;

        public Goal Create()
        {
            if (target == Waste) return new CleanWasteGoal(amount);
            if (Enum.TryParse(target, out CoralColor color)) return new CollectCoralGoal(color, amount);
            throw new FormatException($"Unknown goal target '{target}'.");
        }
    }
}
