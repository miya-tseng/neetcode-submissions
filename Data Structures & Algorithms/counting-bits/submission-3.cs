public class Solution {
    public int[] CountBits(int n) {
        var dp = new int[n+1];

        for (int i=1; i<=n; i++) {
            dp[i] = dp[i & (i-1)] + 1;
        }

        return dp;
    }
}
