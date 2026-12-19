// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Buffers;
using System.Text;
using System.Text.Json;

namespace StrongOf.Json.UnitTests;

internal sealed class SegmentedJson : ReadOnlySequenceSegment<byte>
{
    private SegmentedJson(string text)
    {
        Memory = Encoding.UTF8.GetBytes(text);
    }

    public static Utf8JsonReader CreateReader(string firstPart, string secondPart)
    {
        SegmentedJson first = new(firstPart);
        SegmentedJson last = new(secondPart) { RunningIndex = first.Memory.Length };
        first.Next = last;
        return new Utf8JsonReader(new ReadOnlySequence<byte>(first, 0, last, last.Memory.Length));
    }
}
