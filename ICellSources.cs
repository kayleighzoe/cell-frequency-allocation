namespace FreqPlan;

public interface ICellSource
{
    IReadOnlyList<Cell> Load();
}