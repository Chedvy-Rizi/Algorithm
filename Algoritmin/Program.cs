
#region Q1
static int[] Question1(int[] arr)
{
    int max = arr[0], maxAll = arr[0], tmp = 0, start = 0, end = 0;
    for (int i = 1; i < arr.Length; i++)
    {
        if (arr[i] > arr[i] + max)
        {
            tmp = i;
            max = arr[i];
        }
        else
            max += arr[i];

        if (max > maxAll)
        {
            maxAll = max;
            end = i;
            start = tmp;

        }
    }

    int[] res = new int[end - start + 1];
    Array.Copy(arr, start, res, 0, res.Length);
    return res;
}
#endregion


#region Q3
static List<int> Question3(int[] arr)
{
    int n = arr.Length;
    if (n == 0) return new List<int>();

    int[] dp = new int[n], parent = new int[n];
    int maxLength = 0, lastIndex = -1;

    for (int i = 0; i < n; i++)
    {
        dp[i] = 1;
        parent[i] = -1;
        for (int j = 0; j < i; j++)
        {
            if (arr[i] >= arr[j] && dp[j] + 1 > dp[i])
            {
                dp[i] = dp[j] + 1;
                parent[i] = j;
            }
        }

        if (dp[i] > maxLength)
        {
            maxLength = dp[i];
            lastIndex = i;
        }
    }

    return ExtractResult(arr, parent, lastIndex);
}

static List<int> ExtractResult(int[] nums, int[] parent, int lastIndex)
{
    List<int> result = new List<int>();
    while (lastIndex != -1)
    {
        result.Add(nums[lastIndex]);
        lastIndex = parent[lastIndex];
    }
    result.Reverse();
    return result;
}
#endregion


#region Q4
static int Ouestion4(int[] arr, int x)
{
    Dictionary<int, int> dict = new Dictionary<int, int>();
    dict[0] = 1;
    int currentSum = 0, count = 0;

    foreach (int num in arr)
    {
        currentSum += num;
        int target = currentSum - x;

        if (dict.ContainsKey(target))
            count += dict[target];

        if (dict.ContainsKey(currentSum))
            dict[currentSum]++;
        else
            dict[currentSum] = 1;
    }
    return count;
}
#endregion


#region Q5
static int Ouestion5(int N, int T, int S)
{
    return Math.Max(N - T, N - S) + 1;
}

#endregion


#region Q2
class Question2
{
    struct Item
    {
        public int value;
        public int time;
    }

    private Dictionary<int, Item> items = new Dictionary<int, Item>();
    private int valueAll;
    private int timeAll = -1;
    private int counter = 0;

    public void SetAll(int value)
    {
        valueAll = value;
        timeAll = ++counter;
    }

    public void Set(int key, int value)
    {
        items[key] = new Item { value = value, time = ++counter };
    }

    public int Get(int key)
    {
        if (items.ContainsKey(key) && items[key].time > timeAll)
            return items[key].value;
        return valueAll;
    }
}

#endregion
