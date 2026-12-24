static class WaitingTime
{
    public static int LastFinish(List<int> arrivals, int length)
    {
        int time = 0;

        foreach (int arrival in arrivals)
            time = Math.Max(time, arrival) + length;

        return time;
    }

    public static int LongestWait(List<int> arrivals, int length)
    {
        int time = 0;
        int longest = 0;

        foreach (int arrival in arrivals)
        {
            int start = Math.Max(time, arrival);
            longest = Math.Max(longest, start - arrival);
            time = start + length;
        }

        return longest;
    }
}