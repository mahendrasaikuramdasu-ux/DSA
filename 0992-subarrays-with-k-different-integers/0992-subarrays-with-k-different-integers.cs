using System.Linq;

public class Solution {

    private void print(string str, int val){
        Console.Write(" " + str + " : " + val + ", ");
    }

    private void printL(string str, int val){
        Console.WriteLine(" " + str + " : " + val + ",  //");
    }

    private int checkBack(int l, int e, int N, int curr_k, int k, int[] freq, int[] nums){
        int curr_ans_val = 0;
        while(l<=e && curr_k == k){
            int curr_ele = nums[l];
            freq[curr_ele]--;
            if(freq[curr_ele] == 0){
                curr_k--;
            }
            if(curr_k == k){
                curr_ans_val++;
            }
            l++;
        }
        return curr_ans_val;
    }

    public int SubarraysWithKDistinct(int[] nums, int k) {
        int N = nums.Length;
        if(N == 0 || N < k || k == 0) {return 0;}
        int[] freq = new int[2*10000 + 1];
        Array.Fill(freq, 0);
        // for(int i=0; i<2000; i++){
        //     print("i", i);
        //     print("freq", freq[i]);
        // }
        int curr_k = 0;
        int l = 0;
        int ans = 0;
        for(int i=0; i<N; i++){
            int item = nums[i];
            // print("curr_i", i);
            // print("curr_i_item", item);
            if(freq[item] == 0){
                curr_k++;
            }
            freq[item]++;
            // print("k",curr_k);
            // Console.Write("freq_item : " + freq[item]);
            while(l <= i && curr_k > k){
                int curr_item = nums[l];
                freq[curr_item]--;
                if(freq[curr_item] == 0){
                    curr_k--;
                }
                l++;
            }
            // print("l", l);
            if(curr_k == k){
                ans++;
                ans += checkBack(l, i, N, curr_k, k, freq.ToArray(), nums);
                // printL("ans", ans);
            }
            // printL("//", 0000000);
        }
        return ans;
    }
}