static class AttemptQueue
{
    public static List<int> DefenseOrder(List<int> teams, List<int> failFirst)
    {
        Queue<int> queue = new Queue<int>(teams);
        HashSet<int> fail = new HashSet<int>(failFirst);
        List<int> attempts = new List<int>();

        while (queue.Count > 0)
        {
            int team = queue.Dequeue();
            attempts.Add(team);

            if (fail.Remove(team))
                queue.Enqueue(team);
        }

        return attempts;
    }
}