public class Solution {
    public long IncremovableSubarrayCount(int[] nums) {
        int n = nums.Length;
        if (n == 0) return 1;
        if (n == 1) return 1;

        int leftEnd = 0;
        while (leftEnd + 1 < n && nums[leftEnd] < nums[leftEnd + 1]) {
            leftEnd++;
        }

        // Whole array is strictly increasing: every non-empty subarray is valid.
        if (leftEnd == n - 1) {
            return (long)n * (n + 1) / 2;
        }

        int rightStart = n - 1;
        while (rightStart - 1 >= 0 && nums[rightStart - 1] < nums[rightStart]) {
            rightStart--;
        }

        long answer = 0;
        int r = rightStart;

        // L = -1 means empty prefix; L = 0..leftEnd means keeping nums[0..L].
        for (int l = -1; l <= leftEnd; l++) {
            if (l >= 0) {
                while (r < n && nums[r] <= nums[l]) {
                    r++;
                }
            }
            // Valid right starts are r, r+1, ..., n-1 (count = n - r),
            // plus n (empty suffix, i.e., removing everything from l+1 to n-1).
            answer += (n - r) + 1;
        }

        return answer;
    }
}