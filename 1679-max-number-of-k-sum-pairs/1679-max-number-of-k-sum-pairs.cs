public class Solution {
    public int MaxOperations(int[] nums, int k) {
        int n = nums.Length;
        Array.Sort(nums);
        int i = 0;
        int j = n-1;
        int turns = 0;
        while(i < j){
            int val = nums[i] + nums[j];
            if(val == k){
                turns += 1;
                i++;
                j--;
            }
            else if(val < k){
                i++;
            }
            else{
                j--;
            }
        }
        return turns;
    }
}