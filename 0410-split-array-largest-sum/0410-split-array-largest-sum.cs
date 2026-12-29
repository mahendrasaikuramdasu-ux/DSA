public class Solution {

    private bool subarrayFit(long M, int K, int N, int[] nums){
        long split = M;
        for(int i=0; i<N; i++){
            int item = nums[i];
            split -= item;
            while(split < 0){
                if(K <= 1){
                    return false;
                }
                split = M;
                K--;
                split -= item;
            }
        }
        return true;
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
            bool isFit = subarrayFit(M, k, N, nums);
            if(isFit == true){
                ans = M;
                H = M-1;
            }
            else{
                L = M + 1;
            }
        }
        return (int)ans;
    }
}