using System.Linq;
using MercanBahcesi.Core;
using NUnit.Framework;

namespace MercanBahcesi.Tests
{
    public sealed class BoardEngineTests
    {
        private const CoralColor R = CoralColor.Red;
        private const CoralColor B = CoralColor.Blue;
        private const CoralColor G = CoralColor.Green;
        private const CoralColor Y = CoralColor.Yellow;

        private SeededRandom _random;
        private ItemFactory _factory;

        [SetUp]
        public void SetUp()
        {
            _random = new SeededRandom(7);
            _factory = new ItemFactory(_random, 5);
        }

        private static GridPosition At(int column, int row) => new GridPosition(column, row);

        /// <summary>Builds a board from rows. The first row is the top one, as seen on screen.</summary>
        private Board BoardOf(params CoralColor[][] rows)
        {
            var board = new Board(rows[0].Length, rows.Length);
            foreach (var p in board.AllPositions())
                board[p] = _factory.CreateCoral(rows[board.Height - 1 - p.Row][p.Column]);
            return board;
        }

        private BoardEngine EngineFor(Board board) => new BoardEngine(board, _factory, _random);

        [Test]
        public void Tap_SingleCoral_IsNotAMove()
        {
            var board = BoardOf(new[] { R, B, B });
            var before = board[At(0, 0)];

            Assert.IsNull(EngineFor(board).Tap(At(0, 0)));
            Assert.AreSame(before, board[At(0, 0)]);
        }

        [Test]
        public void Tap_OutsideBoard_IsNotAMove()
        {
            Assert.IsNull(EngineFor(BoardOf(new[] { R, R })).Tap(At(5, 5)));
        }

        [Test]
        public void Tap_Group_ExcludesDiagonalCorals()
        {
            var result = EngineFor(BoardOf(
                new[] { B, G, R },
                new[] { R, R, B })).Tap(At(0, 0));

            Assert.AreEqual(2, result.Destroyed.Count);
        }

        [Test]
        public void Gravity_DropsItemsAbove()
        {
            // The yellow pair keeps a move on the board, so it is not shuffled after the refill.
            var board = BoardOf(
                new[] { B, G, Y },
                new[] { R, R, Y });
            var blue = board[At(0, 1)];
            var green = board[At(1, 1)];

            EngineFor(board).Tap(At(0, 0));

            Assert.AreSame(blue, board[At(0, 0)]);
            Assert.AreSame(green, board[At(1, 0)]);
            Assert.IsTrue(board.AllPositions().All(p => board[p] != null));
        }

        [TestCase(4, null)]
        [TestCase(5, typeof(CurrentItem))]
        [TestCase(6, typeof(CurrentItem))]
        [TestCase(7, typeof(BubbleItem))]
        public void Tap_LargeGroup_CreatesBooster(int size, System.Type expected)
        {
            var board = BoardOf(Enumerable.Repeat(R, size).ToArray());

            var result = EngineFor(board).Tap(At(0, 0));

            Assert.AreEqual(expected, result.CreatedBooster?.GetType());
            if (expected != null) Assert.AreSame(result.CreatedBooster, board[At(0, 0)]);
        }

        [Test]
        public void Current_ClearsWholeRow_AndStartsBubble()
        {
            var board = BoardOf(
                new[] { G, B, R, G },
                new[] { R, G, B, R },
                new[] { G, B, G, B });
            board[At(0, 0)] = new CurrentItem(1000, true);
            board[At(3, 0)] = new BubbleItem(1001);

            var result = EngineFor(board).Tap(At(0, 0));

            // 4 cells of the bottom row, and the 2 cells of the bubble that are above that row.
            Assert.AreEqual(6, result.Destroyed.Count);
        }

        [Test]
        public void Waste_LosesOneHealthPerMove_AndCannotBeTapped()
        {
            var board = BoardOf(
                new[] { R, R },
                new[] { R, R });
            var waste = new WasteItem(1000, 2);
            board[At(0, 0)] = waste;
            var engine = EngineFor(board);

            Assert.IsNull(engine.Tap(At(0, 0)));

            // Two of the three corals touch the waste, but it is hit only once.
            var result = engine.Tap(At(1, 1));

            Assert.AreEqual(1, waste.Health);
            Assert.AreSame(waste, result.Damaged.Single());
        }

        [Test]
        public void Engine_AlwaysLeavesAMove()
        {
            var engine = EngineFor(BoardOf(
                new[] { R, B, R },
                new[] { B, R, B },
                new[] { R, B, R }));

            Assert.IsTrue(engine.HasMove());
        }

        [Test]
        public void Engine_ForcesAMove_WhenShufflingCannotHelp()
        {
            Assert.IsTrue(EngineFor(BoardOf(new[] { R, B, G })).HasMove());
        }
    }
}
