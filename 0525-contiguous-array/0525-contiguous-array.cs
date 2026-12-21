public class Solution {
    public int FindMaxLength(int[] nums) {
        int n = nums.Length;
        // Dictionary<int, int> valueMap = new Dictionary<int, int>();
        int[] arr = new int[(2 * n) + 2];
        Array.Fill(arr, int.MinValue);
        int curr = 0;
        int maxi = 0;
        // valueMap.Add(0,-1);
        arr[n] = -1;
        for(int i=0; i<n; i++){
            if(nums[i] == 0){
                curr -= 1;
            }
            else{
                curr += 1;
            }
            // if(valueMap.ContainsKey(curr)){
            //     int index = valueMap[curr];
            //     maxi = Math.Max(maxi, (i - index));
            // }
            // else{
            //     valueMap.Add(curr, i);
            // }
            Console.WriteLine(curr);
            if(arr[n + curr] != int.MinValue){
                int index = arr[n + curr];
                maxi = Math.Max(maxi, (i - index));
            }
            else{
                arr[n + curr] = i;
            }
        }
        return maxi;
    }
}