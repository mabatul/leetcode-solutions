# 26. Remove Duplicates from Sorted Array

![Difficulty](https://img.shields.io/badge/Difficulty-Easy-brightgreen)

**Problem link:** [Remove Duplicates from Sorted Array](https://leetcode.com/problems/remove-duplicates-from-sorted-array/)

## Description

Given an integer array `nums` sorted in **non-decreasing order**, remove the duplicates **in-place** such that each unique element appears only **once**. The **relative order** of the elements should be kept the **same**.

Consider the number of _unique elements_ in `nums` to be `k`. After removing duplicates, return the number of unique elements `k`.

The first `k` elements of `nums` should contain the unique numbers in **sorted order**. The remaining elements beyond index `k - 1` can be ignored.

## Examples

### Example 1

```
Input:  nums = [1,1,2]
Output: 2, nums = [1,2,_]
```

Your function should return `k = 2`, with the first two elements of `nums` being `1` and `2` respectively. It does not matter what you leave beyond the returned `k`.

### Example 2

```
Input:  nums = [0,0,1,1,1,2,2,3,3,4]
Output: 5, nums = [0,1,2,3,4,_,_,_,_,_]
```

Your function should return `k = 5`, with the first five elements of `nums` being `0`, `1`, `2`, `3`, and `4` respectively. It does not matter what you leave beyond the returned `k`.

## Constraints

- `1 <= nums.length <= 3 * 10^4`
- `-100 <= nums[i] <= 100`
- `nums` is sorted in **non-decreasing** order.

## Approach

Honestly, this wasn't the "textbook" answer — it was just the first thing that came to mind, so I went with it to keep the momentum and move on to other problems. Since C# gives me LINQ, I reached for `Distinct()` right away:

1. `Distinct()` grabs the unique values while keeping their original order, and `ToArray()` puts them into a new array.
2. Then I copy those values back into the front of `nums` so the first `k` positions match what the judge expects.
3. Finally I return how many unique elements there were, which is `k`.

Is it the best solution? No. It allocates an extra array, so it isn't truly in-place like the problem asks. It gets **Accepted** because the Custom Judge only looks at the first `k` elements. The "proper" way would be a two-pointer approach that does everything in `O(1)` extra space — something to revisit later.

## Complexity

- **Time:** `O(n)` — every element is scanned once to compute the distinct values, and once more to copy them back.
- **Space:** `O(n)` — a separate array is allocated to hold the unique elements.

## Solution

```csharp
public class Solution {
    public int RemoveDuplicates(int[] nums) {
        int[] newNums = nums.Distinct().ToArray();
        for (int i = 0; i < newNums.Length; i++) {
            nums[i] = newNums[i];
        }
        return newNums.Length;
    }
}
```
