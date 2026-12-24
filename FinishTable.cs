static class FinishTable
{
    public static Dictionary<int, int> FinishTimes(List<int> attempts, int length)
    {
        Dictionary<int, int> finish = new Dictionary<int, int>();
        int time = 0;

        foreach (int team in attempts)
        {
            time += length;
            finish[team] = time;
        }

        return finish;
    }
}