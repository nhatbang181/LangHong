namespace LangHong.Foundation.ApplicationAbstractions
{
    public interface IRandomSource
    {
        int Next(int inclusiveMinimum, int exclusiveMaximum);
    }
}
