public class Solution {
    public int RemoveDuplicates(int[] nums) {
        int[] newNums = nums.Distinct().ToArray();
        for (int i = 0; i < newNums.Length; i++) {
            nums[i] = newNums[i];
        }
        return newNums.Length;
    }
}
