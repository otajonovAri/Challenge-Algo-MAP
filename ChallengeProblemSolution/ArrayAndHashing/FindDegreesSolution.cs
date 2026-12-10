namespace ChallengeProblemSolution.ArrayAndHashing;

public class FindDegreesSolution
{
    public int[] FindDegrees(int[][] matrix)
    {
        var list = new List<int>();
        foreach (var item in matrix)
            list.Add(item.Sum());


        return list.ToArray();
    }
}
