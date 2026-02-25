#region Ex1
static int MaxSum(int[] a, int n, int max_sum = 0, int max_res = 0)
{
    if (n < 0)
        return max_res;
    max_sum = Math.Max(a[n], max_sum + a[n]);
    max_res = Math.Max(max_res, max_sum);
    return MaxSum(a, n - 1, max_sum, max_res);
}
static void printArr(int[] a, int[] res, int max_sum)
{
    for (int i = a.Length - 1; i >= 0; i--)
    {
        if (res[i] == max_sum)
        {
            Console.WriteLine(a[i] + " , ");
            max_sum -= a[i];
        }
    }
}
static int MaxSumDP(int[] a)
{
    if (a == null || a.Length == 0)
        return 0;
    int[] dp = new int[a.Length];
    dp[0] = a[0];
    int max_res = dp[0];
    for (int i = 1; i < a.Length; i++)
    {
        dp[i] = Math.Max(a[i], dp[i - 1] + a[i]);
        max_res = Math.Max(max_res, dp[i]);
    }
    printArr(a, dp, max_res);
    return max_res;
}

#endregion
#region Ex3
static int Up_Seq(int[] a, int n, int prev)
{
    if (n < 0 || n == a.Length)
        return 0;
    int with = 0;
    if (a[n] < prev)
    {
        with = Up_Seq(a, n - 1, a[n]) + 1;
    }
    int without = Up_Seq(a, n - 1, prev);
    return Math.Max(with, without);
}
static List<int> printList(int[] a, int[,] res)
{
    int n = a.Length;
    List<int> result = new List<int>();
    int i = n;
    int p = n;
    while (i > 0)
    {
        int prevVal = (p == n) ? int.MaxValue : a[p];
        bool wasTaken = (a[i - 1] < prevVal) && (res[i, p] == res[i - 1, i - 1] + 1);
        if (wasTaken)
        {
            result.Add(a[i - 1]);
            Console.WriteLine(a[i - 1] + " , ");
            p = i - 1;
        }
        i--;
    }
    result.Reverse();

    return result;
}
static int Up_Seq_Dynamic_Single(int[] a)
{
    int n = a.Length;
    if (n == 0) return 0;
    int[,] res = new int[n + 1, n + 1];
    for (int i = 1; i <= n; i++)
    {
        for (int j = 0; j <= n; j++)
        {
            int without = res[i - 1, j];
            int with = 0;
            int prevVal = (j == n) ? int.MaxValue : a[j];
            if (a[i - 1] < prevVal)
            {
                with = res[i - 1, i - 1] + 1;
            }
            res[i, j] = Math.Max(with, without);
        }
    }
    printList(a, res);
    return res[n, n];
}
#endregion
#region Ex4
static int CountSubarraysWithSumX(int[] nums, int x)
{
    Dictionary<int, int> prefixSumCounts = new Dictionary<int, int>();
    prefixSumCounts[0] = 1;
    int currentSum = 0;
    int count = 0;
    foreach (int num in nums)
    {
        currentSum += num;
        if (prefixSumCounts.ContainsKey(currentSum - x))
        {
            count += prefixSumCounts[currentSum - x];
        }

        if (prefixSumCounts.ContainsKey(currentSum))
        {
            prefixSumCounts[currentSum]++;
        }
        else
        {
            prefixSumCounts[currentSum] = 1;
        }
    }
    return count;
}

#endregion
#region Ex5
static int Ex5(int N,int T,int S)
{
    return Math.Max(N - T ,N-S)+1;
}
#endregion
#region Ex2
class Ex2
{
    Dictionary<int, int> keyValues = new Dictionary<int, int>();
    Dictionary<int, int> keyCount = new Dictionary<int, int>();
    private int globalValue;
    private int lastSetAllCount = -1; 
    private int timer = 0; 

    public void Set(int key, int val)
    {
        timer++; 
        keyValues[key] = val;
        keyCount[key] = timer;
    }
    public int Get(int key)
    {
        if (!keyValues.ContainsKey(key))
            return lastSetAllCount == -1 ? 0 : globalValue;
        if (keyCount[key] < lastSetAllCount)
            return globalValue;
        return keyValues[key];
    }
    public void SetAll(int val)
    {
        timer++;
        lastSetAllCount = timer; 
        globalValue = val;
    }
}

#endregion
