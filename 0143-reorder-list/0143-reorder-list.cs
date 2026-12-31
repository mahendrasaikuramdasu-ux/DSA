/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */
public class Solution {

    private void print(string str, int i){
        Console.Write(str + " : " + i + " , ");
    }

    private int findN(ListNode head){
        if(head == null){
            return 0;
        }
        int n = 1;
        ListNode temp = head;
        while(temp.next != null){
            n++;
            temp = temp.next;
        }
        // print("len", n);
        return n;
    }

    private ListNode reverseList(ListNode head){
        if(head == null){
            return head;
        }
        if(head.next == null){
            return head;
        }
        ListNode pre = null;
        ListNode curr = head;
        ListNode nst = null;
        while(curr != null){
            nst = curr.next;
            curr.next = pre;
            pre = curr;
            curr = nst;
        }
        return pre;
    }

    private ListNode reverseHalf(ListNode head, int len, int n){
        ListNode temp = null;
        ListNode pre = null;
        int rem = n - len;
        while(rem >= 0){
            rem--;
            pre = temp;
            if(temp == null){
                temp = head;
            }
            else{
                temp = temp.next;
            }
        }
        pre.next = null;
        return reverseList(temp);
    }

    private void setNode(ListNode temp, ListNode nxt, ListNode mid){
        temp.next = mid;
        mid.next = nxt;
    }

    private void buildPattern(ListNode head, ListNode head_2){
        ListNode temp = head;
        ListNode temp2 = head_2;
        while(temp != null && temp2 != null){
            ListNode nxt = temp.next;
            ListNode nxt2 = temp2.next;
            setNode(temp, nxt, temp2);
            temp = nxt;
            temp2 = nxt2;
        }
    }

    public void ReorderList(ListNode head) {
        int n = 0;
        n = findN(head);
        int len = n/2;
        ListNode head_2 = reverseHalf(head, len, n);
        buildPattern(head, head_2);
    }
}