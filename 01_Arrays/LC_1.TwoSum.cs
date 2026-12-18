public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int,int> dict = new Dictionary<int,int>(); 
        int[] result = new int[2];    
        
        for(int i=0; i<nums.Length ; i++){
            int remaining = target - nums[i];

            if(dict.ContainsKey(remaining)){
                result = new int[]{dict[remaining], i};
                return result;
            }

            dict[nums[i]] = i;
        }

        return result;
    }
    }