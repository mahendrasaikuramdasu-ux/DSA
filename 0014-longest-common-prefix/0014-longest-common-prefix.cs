public class Solution {

    private string CompareBoth(string a, string b){
        int n = a.Length;
        int m = b.Length;
        int i = 0;
        int smallLen = Math.Min(n, m);
        string answer = "";
        while(i < smallLen && a[i] == b[i]){
            answer += a[i];
            i++;
        }
        return answer;
    }

    public string LongestCommonPrefix(string[] strs) {
        int N = strs.Length;
        // length of array
        // 1. empty
        if(N == 0){
            return "";
        }
        // 2. N == 1
        if(N == 1){
            return strs[0];
        }
        // 3. multiple
        string curr = strs[0];
        for(int i=1; i<N; i++){
            string currB = strs[i];
            curr = CompareBoth(curr, currB);
        }
        return curr;
    }
}