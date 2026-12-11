using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace TransFlow.Fleet.VehicleGroups;

public class SeatLayoutDocument
{
    public int Version { get; set; } = 1;
    public bool SteeringOnLeft { get; set; } = true;
    public int DecksCount { get; set; } = 1;
    public bool AutoNumberSeats { get; set; } = true;
    public bool AlphanumericNumbering { get; set; } = true;
    public List<SeatDeckDefinition> Decks { get; set; } = new();
    public List<SeatCellDefinition> Cells { get; set; } = new();
}

public class SeatDeckDefinition
{
    public int DeckIndex { get; set; } = 1;
    public int Rows { get; set; }
    public int Columns { get; set; }
}

public class SeatCellDefinition
{
    public int DeckIndex { get; set; } = 1;
    public int Row { get; set; }
    public int Col { get; set; }
    public string CellType { get; set; } = SeatCellTypes.Seat;
    public string? SeatLabel { get; set; }
}

public static class SeatCellTypes
{
    public const string Seat = "Seat";
    public const string Aisle = "Aisle";
    public const string Empty = "Empty";
    public const string Door = "Door";
    public const string Driver = "Driver";

    public static readonly string[] All = { Seat, Aisle, Empty, Door, Driver };
}

public static class SeatLayoutHelper
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
    };

    public static bool TryParse(string? json, out SeatLayoutDocument? document)
    {
        document = null;
        if (string.IsNullOrWhiteSpace(json))
        {
            return false;
        }

        try
        {
            document = JsonSerializer.Deserialize<SeatLayoutDocument>(json, JsonOptions);
            return document != null && document.Cells != null;
        }
        catch
        {
            document = null;
            return false;
        }
    }

    public static int CountSeats(SeatLayoutDocument document)
    {
        if (document?.Cells == null)
        {
            return 0;
        }

        return document.Cells.Count(c =>
            string.Equals(c.CellType, SeatCellTypes.Seat, StringComparison.OrdinalIgnoreCase));
    }

    public static List<string> ExtractSeatLabels(string? json)
    {
        if (!TryParse(json, out var doc) || doc == null)
        {
            return new List<string>();
        }

        var seatCells = doc.Cells
            .Where(c => string.Equals(c.CellType, SeatCellTypes.Seat, StringComparison.OrdinalIgnoreCase))
            .OrderBy(c => c.DeckIndex)
            .ThenBy(c => c.Row)
            .ThenBy(c => c.Col)
            .ToList();

        var labels = new List<string>(seatCells.Count);
        var counter = 1;
        foreach (var cell in seatCells)
        {
            var label = !string.IsNullOrWhiteSpace(cell.SeatLabel)
                ? cell.SeatLabel.Trim()
                : counter.ToString();
            labels.Add(label);
            counter++;
        }

        return labels;
    }

    public static string Serialize(SeatLayoutDocument document)
    {
        return JsonSerializer.Serialize(document, JsonOptions);
    }

    public static string CreateBusGridLayoutJson(
        int rows,
        int columns = 5,
        int aisleColIndex = 2,
        bool steeringOnLeft = true,
        bool autoNumberSeats = true,
        bool alphanumericNumbering = true,
        bool fullBackRow = true,
        int? middleDoorRow = null,
        int decksCount = 1)
    {
        var cells = new List<SeatCellDefinition>();
        var decks = new List<SeatDeckDefinition>();
        var colsLetters = new[] { "A", "B", "C", "D", "E", "F" };

        for (var d = 1; d <= decksCount; d++)
        {
            decks.Add(new SeatDeckDefinition { DeckIndex = d, Rows = rows, Columns = columns });

            var seq = 1;
            for (var r = 0; r < rows; r++)
            {
                var isLastRow = fullBackRow && r == rows - 1;
                var isDoorRow = middleDoorRow.HasValue && r == middleDoorRow.Value;
                var seatLetterIdx = 0;

                for (var c = 0; c < columns; c++)
                {
                    if (!isLastRow && c == aisleColIndex)
                    {
                        cells.Add(new SeatCellDefinition
                        {
                            DeckIndex = d,
                            Row = r,
                            Col = c,
                            CellType = SeatCellTypes.Aisle,
                        });
                        continue;
                    }

                    if (isDoorRow && c >= columns - 2)
                    {
                        cells.Add(new SeatCellDefinition
                        {
                            DeckIndex = d,
                            Row = r,
                            Col = c,
                            CellType = c == columns - 1 ? SeatCellTypes.Door : SeatCellTypes.Empty,
                        });
                        continue;
                    }

                    string label;
                    if (alphanumericNumbering)
                    {
                        var prefix = decksCount > 1 ? $"D{d}-" : string.Empty;
                        var letter = seatLetterIdx < colsLetters.Length ? colsLetters[seatLetterIdx] : $"S{seatLetterIdx + 1}";
                        label = $"{prefix}{r + 1}{letter}";
                    }
                    else
                    {
                        var prefix = decksCount > 1 ? $"D{d}-" : string.Empty;
                        label = $"{prefix}{seq}";
                    }

                    seatLetterIdx++;
                    seq++;

                    cells.Add(new SeatCellDefinition
                    {
                        DeckIndex = d,
                        Row = r,
                        Col = c,
                        CellType = SeatCellTypes.Seat,
                        SeatLabel = label,
                    });
                }
            }
        }

        var doc = new SeatLayoutDocument
        {
            Version = 1,
            SteeringOnLeft = steeringOnLeft,
            DecksCount = decksCount,
            AutoNumberSeats = autoNumberSeats,
            AlphanumericNumbering = alphanumericNumbering,
            Decks = decks,
            Cells = cells,
        };

        return Serialize(doc);
    }
}
