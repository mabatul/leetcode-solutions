# 21. Merge Two Sorted Lists

![Difficulty](https://img.shields.io/badge/Difficulty-Easy-brightgreen)

**Problem link:** [Merge Two Sorted Lists](https://leetcode.com/problems/merge-two-sorted-lists/)

## Description

You are given the heads of two sorted linked lists `list1` and `list2`.

Merge the two lists into one **sorted** list. The list should be made by splicing together the nodes of the first two lists.

Return _the head of the merged linked list_.

## Examples

### Example 1

![Example 1](https://assets.leetcode.com/uploads/2020/10/03/merge_ex1.jpg)

```
Input:  list1 = [1,2,4], list2 = [1,3,4]
Output: [1,1,2,3,4,4]
```

### Example 2

```
Input:  list1 = [], list2 = []
Output: []
```

### Example 3

```
Input:  list1 = [], list2 = [0]
Output: [0]
```

## Constraints

- The number of nodes in both lists is in the range `[0, 50]`.
- `-100 <= Node.val <= 100`
- Both `list1` and `list2` are sorted in **non-decreasing** order.

## Approach

This solution uses a **dummy (sentinel) node** together with a **two-pointer** merge:

1. Create a sentinel node `aux` and keep a `result` pointer to remember the head of the merged list.
2. Walk through both lists at the same time. Compare the current values and append the node with the **smaller** value to the merged list, then advance that list's pointer.
3. When one list is exhausted, attach the remaining tail of the other list directly.
4. Return `result.next`, skipping the sentinel node.

The sentinel node removes the need for special-casing the head of the merged list, which keeps the loop clean.

## Complexity

- **Time:** `O(n + m)` — each node from both lists is visited once, where `n` and `m` are the lengths of `list1` and `list2`.
- **Space:** `O(n + m)` — the implementation allocates a new node for each merged element.

## Solution

```csharp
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
```
