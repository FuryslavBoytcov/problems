using Xunit;

namespace Problems.DotnetKnowledge;

public class ShadowOfAlmightyTemplateAVasilevykh
{
    public void DoIt(string source, string target)
    {
        unsafe
        {
            if (source.Length == 0)
                return;
            
            int lengthToReplace = Math.Min(source.Length, target.Length);

            fixed (char* fixedSource = source)
            fixed (char* fixedTarget = target)
            {
                for (int i = 0; i < lengthToReplace; i++)
                {
                    fixedSource[i] = fixedTarget[i];
                }
                
                for (int i = lengthToReplace; i < source.Length; i++)
                {
                    fixedSource[i] = '\0';
                }
            }
        }
    }


    [Fact]
    public void Test()
    {
        DoIt("this is a magic bro", "good luck have fun!!!");

        Assert.Equal("good luck have fun!", "this is a magic bro");

        var text = "this is a magic bro";
        Assert.Equal("good luck have fun!", text);

        var shortText = "abc";
        DoIt(shortText, "hello world");
        Assert.Equal("hel", shortText);
    }
}