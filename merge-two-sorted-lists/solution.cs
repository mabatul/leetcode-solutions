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
    public ListNode MergeTwoLists(ListNode list1, ListNode list2) {
        ListNode aux = new ListNode();
        ListNode result = aux;
        while( list1 != null && list2 != null){
            if(list1.val > list2.val){
                aux.next = new ListNode(list2.val);
                list2 = list2.next;
            }
            else{
                aux.next = new ListNode(list1.val);
                list1 = list1.next;
            }
            aux = aux.next;
        }
        
        if(list1 != null) aux.next = list1;
        if(list2 != null) aux.next = list2;

        return result.next;
    }
}