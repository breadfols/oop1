using System.Collections.Generic;
using System.Linq;
using ChessMovesApp;

namespace ConsoleApp1.Tests;

[TestClass]
public class ChessMovesTests
{
    // ---------- ParseInput ----------

    // Проверяет, что корректный ввод "King e4" разбирается на пару (фигура, позиция).
    [TestMethod]
    public void ParseInput_ValidInput_ReturnsPieceAndPosition()
    {
        var (piece, position) = Program.ParseInput("King e4");

        Assert.AreEqual("King", piece);
        Assert.AreEqual("e4", position);
    }

    // Проверяет, что пустая строка считается некорректным вводом и оба значения - null.
    [TestMethod]
    public void ParseInput_EmptyString_ReturnsNulls()
    {
        var (piece, position) = Program.ParseInput("");

        Assert.IsNull(piece);
        Assert.IsNull(position);
    }

    // Проверяет, что строка только из пробелов также считается некорректным вводом.
    [TestMethod]
    public void ParseInput_WhitespaceOnly_ReturnsNulls()
    {
        var (piece, position) = Program.ParseInput("   ");

        Assert.IsNull(piece);
        Assert.IsNull(position);
    }

    // Проверяет, что ввод без позиции (только название фигуры) отклоняется.
    [TestMethod]
    public void ParseInput_MissingPosition_ReturnsNulls()
    {
        var (piece, position) = Program.ParseInput("King");

        Assert.IsNull(piece);
        Assert.IsNull(position);
    }

    // Проверяет, что ввод с лишними частями (более двух токенов) отклоняется.
    [TestMethod]
    public void ParseInput_TooManyTokens_ReturnsNulls()
    {
        var (piece, position) = Program.ParseInput("King e4 extra");

        Assert.IsNull(piece);
        Assert.IsNull(position);
    }

    // Проверяет, что позиция неправильной длины (например, "e44") отклоняется.
    [TestMethod]
    public void ParseInput_PositionWithWrongLength_ReturnsNulls()
    {
        var (piece, position) = Program.ParseInput("King e44");

        Assert.IsNull(piece);
        Assert.IsNull(position);
    }

    // Проверяет, что вертикаль вне диапазона a-h ("i4") отклоняется.
    [TestMethod]
    public void ParseInput_FileOutOfRange_ReturnsNulls()
    {
        var (piece, position) = Program.ParseInput("King i4");

        Assert.IsNull(piece);
        Assert.IsNull(position);
    }

    // Проверяет, что горизонталь вне диапазона 1-8 ("e9") отклоняется.
    [TestMethod]
    public void ParseInput_RankOutOfRange_ReturnsNulls()
    {
        var (piece, position) = Program.ParseInput("King e9");

        Assert.IsNull(piece);
        Assert.IsNull(position);
    }

    // ---------- Король (King) ----------

    // Проверяет, что король в углу a1 имеет ровно 3 хода: a2, b1, b2.
    [TestMethod]
    public void KingMoves_FromCornerA1_HasThreeMoves()
    {
        var moves = Program.GetKingMoves("a1");

        CollectionAssert.AreEquivalent(new[] { "a2", "b1", "b2" }, moves);
    }

    // Проверяет, что король в противоположном углу h8 имеет 3 хода: g7, g8, h7.
    [TestMethod]
    public void KingMoves_FromCornerH8_HasThreeMoves()
    {
        var moves = Program.GetKingMoves("h8");

        CollectionAssert.AreEquivalent(new[] { "g7", "g8", "h7" }, moves);
    }

    // Проверяет, что король на краю (a4) имеет 5 ходов - крайний столбец срезает половину окрестности.
    [TestMethod]
    public void KingMoves_FromEdgeA4_HasFiveMoves()
    {
        var moves = Program.GetKingMoves("a4");

        CollectionAssert.AreEquivalent(new[] { "a3", "a5", "b3", "b4", "b5" }, moves);
    }

    // Проверяет, что король в центре e4 имеет полный набор из 8 соседних клеток.
    [TestMethod]
    public void KingMoves_FromCenterE4_HasEightMoves()
    {
        var moves = Program.GetKingMoves("e4");

        var expected = new[] { "d3", "e3", "f3", "d4", "f4", "d5", "e5", "f5" };
        CollectionAssert.AreEquivalent(expected, moves);
    }

    // Проверяет, что среди возможных ходов короля нет его текущей позиции.
    [TestMethod]
    public void KingMoves_DoesNotIncludeOwnPosition()
    {
        var moves = Program.GetKingMoves("e4");

        CollectionAssert.DoesNotContain(moves, "e4");
    }

    // ---------- Ладья (Rook) ----------

    // Проверяет, что ладья из любой позиции имеет 14 ходов (7 по горизонтали + 7 по вертикали).
    [TestMethod]
    public void RookMoves_FromAnyPosition_HasFourteenMoves()
    {
        Assert.AreEqual(14, Program.GetRookMoves("a1").Count);
        Assert.AreEqual(14, Program.GetRookMoves("d4").Count);
        Assert.AreEqual(14, Program.GetRookMoves("h8").Count);
    }

    // Проверяет, что ладья из a1 покрывает всю первую горизонталь и всю a-вертикаль (кроме самой клетки).
    [TestMethod]
    public void RookMoves_FromA1_CoversFirstRankAndAFile()
    {
        var moves = Program.GetRookMoves("a1");

        var expected = new[]
        {
            "b1", "c1", "d1", "e1", "f1", "g1", "h1",
            "a2", "a3", "a4", "a5", "a6", "a7", "a8"
        };
        CollectionAssert.AreEquivalent(expected, moves);
    }

    // Проверяет, что ладья не "перепрыгивает" на диагональные клетки.
    [TestMethod]
    public void RookMoves_DoesNotIncludeDiagonalSquares()
    {
        var moves = Program.GetRookMoves("d4");

        CollectionAssert.DoesNotContain(moves, "e5");
        CollectionAssert.DoesNotContain(moves, "c3");
        CollectionAssert.DoesNotContain(moves, "e3");
        CollectionAssert.DoesNotContain(moves, "c5");
    }

    // Проверяет, что среди ходов ладьи нет её собственной позиции.
    [TestMethod]
    public void RookMoves_DoesNotIncludeOwnPosition()
    {
        var moves = Program.GetRookMoves("d4");

        CollectionAssert.DoesNotContain(moves, "d4");
    }

    // ---------- Слон (Bishop) ----------

    // Проверяет, что слон в углу a1 имеет 7 ходов по большой диагонали.
    [TestMethod]
    public void BishopMoves_FromA1_HasSevenDiagonalMoves()
    {
        var moves = Program.GetBishopMoves("a1");

        var expected = new[] { "b2", "c3", "d4", "e5", "f6", "g7", "h8" };
        CollectionAssert.AreEquivalent(expected, moves);
    }

    // Проверяет, что слон в центре d4 имеет 13 ходов по всем четырём диагоналям.
    [TestMethod]
    public void BishopMoves_FromD4_HasThirteenMoves()
    {
        var moves = Program.GetBishopMoves("d4");

        var expected = new[]
        {
            // вверх-вправо
            "e5", "f6", "g7", "h8",
            // вниз-вправо
            "e3", "f2", "g1",
            // вверх-влево
            "c5", "b6", "a7",
            // вниз-влево
            "c3", "b2", "a1"
        };
        CollectionAssert.AreEquivalent(expected, moves);
    }

    // Проверяет, что среди ходов слона нет ходов по горизонтали или вертикали.
    [TestMethod]
    public void BishopMoves_DoesNotIncludeStraightMoves()
    {
        var moves = Program.GetBishopMoves("d4");

        CollectionAssert.DoesNotContain(moves, "d5");
        CollectionAssert.DoesNotContain(moves, "d3");
        CollectionAssert.DoesNotContain(moves, "e4");
        CollectionAssert.DoesNotContain(moves, "c4");
    }

    // Проверяет, что у слона все ходы лежат на диагонали - разность по файлу и рангу равны по модулю.
    [TestMethod]
    public void BishopMoves_AllMovesAreOnDiagonal()
    {
        var moves = Program.GetBishopMoves("d4");

        foreach (var m in moves)
        {
            int df = System.Math.Abs(m[0] - 'd');
            int dr = System.Math.Abs((m[1] - '0') - 4);
            Assert.AreEqual(df, dr, $"Ход {m} не лежит на диагонали от d4");
        }
    }

    // ---------- Ферзь (Queen) ----------

    // Проверяет, что ходы ферзя - это объединение ходов ладьи и слона из той же позиции.
    [TestMethod]
    public void QueenMoves_IsUnionOfRookAndBishop()
    {
        var queen = Program.GetQueenMoves("d4");
        var rook = Program.GetRookMoves("d4");
        var bishop = Program.GetBishopMoves("d4");

        var expected = rook.Concat(bishop).ToList();
        CollectionAssert.AreEquivalent(expected, queen);
    }

    // Проверяет, что ферзь в центре d4 имеет 27 ходов (14 от ладьи + 13 от слона).
    [TestMethod]
    public void QueenMoves_FromD4_HasTwentySevenMoves()
    {
        var moves = Program.GetQueenMoves("d4");

        Assert.AreEqual(27, moves.Count);
    }

    // Проверяет, что ферзь в углу a1 имеет 21 ход (14 от ладьи + 7 от слона по большой диагонали).
    [TestMethod]
    public void QueenMoves_FromA1_HasTwentyOneMoves()
    {
        var moves = Program.GetQueenMoves("a1");

        Assert.AreEqual(21, moves.Count);
    }

    // ---------- GetPossibleMoves (диспетчер) ----------

    // Проверяет, что неподдерживаемая фигура (например, "Pawn") возвращает пустой список ходов.
    [TestMethod]
    public void GetPossibleMoves_UnsupportedPiece_ReturnsEmptyList()
    {
        var moves = Program.GetPossibleMoves("Pawn", "e4");

        Assert.AreEqual(0, moves.Count);
    }

    // Проверяет, что распознавание фигуры регистронезависимо: "king", "King", "KING" дают одинаковый результат.
    [TestMethod]
    public void GetPossibleMoves_PieceNameIsCaseInsensitive()
    {
        var lower = Program.GetPossibleMoves("king", "e4");
        var mixed = Program.GetPossibleMoves("King", "e4");
        var upper = Program.GetPossibleMoves("KING", "e4");

        CollectionAssert.AreEquivalent(lower, mixed);
        CollectionAssert.AreEquivalent(lower, upper);
    }

    // Проверяет, что диспетчер для "Queen" возвращает ровно те же ходы, что и GetQueenMoves напрямую.
    [TestMethod]
    public void GetPossibleMoves_QueenDispatchesToQueenMoves()
    {
        var viaDispatch = Program.GetPossibleMoves("Queen", "d4");
        var direct = Program.GetQueenMoves("d4");

        CollectionAssert.AreEquivalent(direct, viaDispatch);
    }

    // Проверяет, что все возвращаемые ходы лежат внутри доски (a-h, 1-8) для каждой из трёх+ фигур.
    [TestMethod]
    public void AllMoves_StayWithinBoard()
    {
        string[] pieces = { "King", "Queen", "Rook", "Bishop" };
        string[] positions = { "a1", "h8", "d4", "e2", "a4" };

        foreach (var p in pieces)
        foreach (var pos in positions)
        {
            var moves = Program.GetPossibleMoves(p, pos);
            foreach (var m in moves)
            {
                Assert.AreEqual(2, m.Length, $"Ход {m} имеет неверную длину");
                Assert.IsTrue(m[0] >= 'a' && m[0] <= 'h', $"Ход {m} вне доски по вертикали");
                Assert.IsTrue(m[1] >= '1' && m[1] <= '8', $"Ход {m} вне доски по горизонтали");
            }
        }
    }
}
