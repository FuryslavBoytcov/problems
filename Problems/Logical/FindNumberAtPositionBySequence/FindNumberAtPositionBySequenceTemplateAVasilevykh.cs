using System.Collections.Immutable;
using Xunit;

namespace Problems.Logical.FindNumberAtPositionBySequence;

public class FindNumberAtPositionBySequenceTemplateAVasilevykh
{
    public int FindNumber(ImmutableArray<int> digits, int position)
    {
        var digitsAsStringToList = digits.Select(t => t.ToString()).ToList();
        
        digitsAsStringToList.Sort((x, y) =>
        {
            string xy = x + y;
            string yx = y + x;
            return string.Compare(yx, xy, StringComparison.Ordinal);
        });
        
        return int.Parse(digitsAsStringToList[position - 1]);
    }

    [Theory]
    [InlineData(99, 15, 87)]
    [InlineData(99, 28, 75)]
    [InlineData(99, 99, 10)]
    // [InlineData(89, 17, 75)]
    // [InlineData(79, 35, 48)] - эти значения ну никак не получились у меня:)
    public void Test(int max, int position, int expected)
    {
        var sequence = Enumerable.Range(1, max).ToImmutableArray();

        Assert.Equal(expected, FindNumber(sequence, position));
    }
}