using System;
using System.Linq;
using ReefBloom.Core;
using NUnit.Framework;

namespace ReefBloom.Tests
{
    public sealed class GameSessionTests
    {
        private static LevelData Level(int moves, int amount) => new LevelData
        {
            number = 1,
            moves = moves,
            colors = 2,
            layout = new[] { ".....", ".....", "....." },
            goals = new[] { new GoalData { target = "Red", amount = amount } }
        };

        private static GridPosition FindMove(GameSession session) =>
            session.Board.AllPositions().First(p => session.Board[p].GetAffectedCells(session.Board, p).Count > 0);

        private static GridPosition BestRedMove(GameSession session)
        {
            var board = session.Board;
            return board.AllPositions()
                .Where(p => board[p].GetAffectedCells(board, p).Count > 0)
                .OrderByDescending(p => board[p].GetAffectedCells(board, p).Count(c => board[c] is CoralItem coral && coral.Color == CoralColor.Red))
                .First();
        }

        [Test]
        public void ValidMove_SpendsOneMove_AndRaisesEventOnce()
        {
            var session = new GameSession(Level(10, 100), new SeededRandom(1));
            int events = 0;
            session.MovePlayed += _ => events++;

            Assert.IsTrue(session.Tap(FindMove(session)));
            Assert.AreEqual(9, session.MovesLeft);
            Assert.AreEqual(1, events);
        }

        [Test]
        public void InvalidMove_IsFree()
        {
            var session = new GameSession(Level(10, 100), new SeededRandom(1));

            Assert.IsFalse(session.Tap(new GridPosition(-1, 0)));
            Assert.AreEqual(10, session.MovesLeft);
        }

        [Test]
        public void RunningOutOfMoves_LosesAndLocksTheBoard()
        {
            var session = new GameSession(Level(1, 100), new SeededRandom(1));
            session.Tap(FindMove(session));

            Assert.AreEqual(GameState.Lost, session.State);
            Assert.IsFalse(session.Tap(FindMove(session)));
        }

        [Test]
        public void CompletingGoals_Wins()
        {
            var session = new GameSession(Level(100, 5), new SeededRandom(1));
            while (session.State == GameState.Playing) session.Tap(FindMove(session));

            Assert.AreEqual(GameState.Won, session.State);
            Assert.AreEqual(0, session.Goals[0].Remaining);
        }

        [TestCase(100, 3)]
        [TestCase(1, 1)]
        public void Stars_DependOnMovesLeft(int moves, int expected)
        {
            // The group with the most red corals is played, so the small goal is always reached.
            var session = new GameSession(Level(moves, 4), new SeededRandom(1));
            Assert.AreEqual(0, session.Stars);

            while (session.State == GameState.Playing) session.Tap(BestRedMove(session));

            Assert.AreEqual(GameState.Won, session.State);
            Assert.AreEqual(expected, session.Stars);
        }

        [Test]
        public void Progress_GoesFromZeroToOne()
        {
            var session = new GameSession(Level(100, 5), new SeededRandom(1));
            Assert.AreEqual(0f, session.Progress);

            while (session.State == GameState.Playing) session.Tap(BestRedMove(session));

            Assert.AreEqual(1f, session.Progress);
        }

        [Test]
        public void SameSeed_GivesSameBoard()
        {
            string Colors(int seed)
            {
                var board = new GameSession(Level(5, 5), new SeededRandom(seed)).Board;
                return string.Join(",", board.AllPositions().Select(p => ((CoralItem)board[p]).Color));
            }

            Assert.AreEqual(Colors(42), Colors(42));
        }

        [Test]
        public void Layout_FirstLineIsTopRow()
        {
            var level = Level(5, 5);
            level.layout = new[] { "2..", "..." };
            var board = new GameSession(level, new SeededRandom(1)).Board;

            Assert.AreEqual(2, ((WasteItem)board[new GridPosition(0, 1)]).Health);
        }

        [Test]
        public void BrokenLevel_IsRejected()
        {
            var level = Level(5, 5);
            level.layout = new[] { "...", ".." };
            Assert.Throws<FormatException>(() => new GameSession(level, new SeededRandom(1)));

            level.layout = new[] { ".x." };
            Assert.Throws<FormatException>(() => new GameSession(level, new SeededRandom(1)));
        }
    }
}
