public class Solution {
    public long IncremovableSubarrayCount(int[] nums) {
        int N = nums.Length;
        // Console.Write(" N : " + N);
        int left = 0;
        while(left + 1 < N && nums[left] < nums[left+1]){
            left++;
        }
        // Console.Write(" l : " + left);
        if(left == N-1){return ((long)N * (N + 1)) / 2;}
        int right = N-1;
        while(right - 1 > 0 && nums[right-1] < nums[right]){
            right--;
        }
        // Console.Write(" R : " + right);
        long ans = 0;
        for(int l=-1; l<=left; l++){
            if(l >= 0){
                while(right < N && nums[l] >= nums[right]){
                    right++;
                }
            }
            // why this formula (l = 0, r = 7, N = 10)
            // [0+1 ... 7-1][0+1 .... 7][0+1 .... 8][0+1 ... 9] : total = 4
            // N-r = (10 - 7) = 3 + 1(l+1 ... r-1)
            ans = ans + (N-right)+1;
            // Console.Write(" l : " + l);
            // Console.Write(" R : " + right);
            // Console.Write(" Ans : " + ans);
        }
        return ans;
    }
}