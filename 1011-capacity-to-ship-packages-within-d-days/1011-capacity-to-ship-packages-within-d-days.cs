public class Solution {

    private bool checkMid(int m, int N, int days, ref int[] weights){
        int curr = m;
        for(int i=0; i<N; i++){
            int ele = weights[i];
            curr -= ele;
            while(curr < 0){
                if(days <= 1){
                    return false;
                }
                days--;
                curr = m;
                curr -= ele;
            }
        }
        return true;
    }

    private void print(string str, int v){
        Console.Write(" " + str + " : " + v + ", ");
    }

    public int ShipWithinDays(int[] weights, int days) {
        int N = weights.Length;
        int total_days = 0;
        int least = -1;
        for(int i=0; i<N; i++){
            total_days += weights[i];
            least = Math.Max(weights[i], least);
        }
        int highest = total_days;
        int ans = 0;
        // print("least", least);
        // print("high", highest);
        while(least <= highest){
            int mid = ((highest - least)/2)+least;
            // print("mid", mid);
            bool isFit = checkMid(mid, N, days, ref weights);
            if(isFit == true){
                ans = mid;
                highest = mid-1;
            }
            else{
                least = mid + 1;
            }
            // print("least", least);
            // print("high", highest);
            // Console.WriteLine(" /");
        }
        return ans;
    }
}