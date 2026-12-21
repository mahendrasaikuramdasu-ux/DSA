public class Solution {
    public int FindMaxLength(int[] nums) {
        int n = nums.Length;
        Dictionary<int, int> valueMap = new Dictionary<int, int>();
        int curr = 0;
        int maxi = 0;
        valueMap.Add(0,-1);
        for(int i=0; i<n; i++){
            if(nums[i] == 0){
                curr -= 1;
            }
            else{
                curr += 1;
            }
            if(valueMap.ContainsKey(curr)){
                int index = valueMap[curr];
                maxi = Math.Max(maxi, (i - index));
            }
            else{
                valueMap.Add(curr, i);
            }
            // Console.WriteLine(curr);
        }
        return maxi;
    }
}