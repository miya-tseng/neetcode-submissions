public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        var dict = new Dictionary<int,int>();

        foreach (int num in nums) {
            dict[num] = dict.GetValueOrDefault(num) + 1;
        }

        return dict.OrderByDescending(o => o.Value)
                    .Take(k)
                    .Select(o => o.Key)
                    .ToArray();
    }
}
