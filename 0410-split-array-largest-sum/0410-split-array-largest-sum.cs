public class Solution {

    private int subarrayFit(long M, int K, int N, int[] nums){
        long split = M;
        for(int i=0; i<N; i++){
            int item = nums[i];
            split -= item;
            while(split < 0){
                if(K <= 1){
                    return 0;
                }
                split = M;
                K--;
                split -= item;
            }
        }
        if(K > 1){
            return K;
        }
        return 1;
    }

    private void print(string str, long v){
        Console.Write(" " + str + " : " + v + " | ");
    }

    private void printL(string str, long v){
        Console.WriteLine(" " + str + " : " + v + " | ");
    }

    public int SplitArray(int[] nums, int k) {
        int N = nums.Length;
        if(N < k){
            return 0;
        }
        long H = nums.Sum();
        long L = 0;
        // long curr = 0;
        long ans = 0;
        while(L <= H){
            long M = (L + (H - L)/2);
            // print("L", L);
            // print("H", H);
            // printL("M", M);
            int isFit = subarrayFit(M, k, N, nums);
            if(isFit >= 1){
                ans = M;
                H = M-1;
            }
            // else if(isFit > 1){
            //     H = M-1;
            //     ans = M;
            // }
            else{
                L = M + 1;
            }
        }
        return (int)ans;
    }
}