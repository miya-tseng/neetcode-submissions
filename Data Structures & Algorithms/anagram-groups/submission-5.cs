public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        var dict = new Dictionary<string,List<string>>();
        
        foreach (var str in strs) {
            var sortedKey = new string(str.OrderBy(o => o).ToArray());

            if (dict.ContainsKey(sortedKey)) {
                dict[sortedKey].Add(str);
            } else {
                dict.Add(sortedKey, [str]);
            }
        }

        return dict.Values.ToList();
    }
}
