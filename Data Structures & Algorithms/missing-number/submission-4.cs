public class Solution {
    public int MissingNumber(int[] nums) {
        int n = nums.Length;
        int expectedSum = (n + 1) * n / 2;
        int actualSum = 0;
        
        foreach (int num in nums) {
            actualSum += num;
        }

        if (expectedSum == actualSum) {
            return 0;
        }

        return expectedSum - actualSum;
    }
}
