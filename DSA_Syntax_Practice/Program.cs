using System;
using System.Collections.Generic;

// Dictionary<int, int> dict = new();

// dict[10] = 100;
// dict[20] = 200;
// dict[30] = 300;

// Console.WriteLine(dict[20]);
// Console.WriteLine(dict[30]);

/* if(dict.ContainsKey(10)){
    Console.WriteLine("Key 10 exists in Dictionary");
    Console.WriteLine("Value of current key is: {0}",dict[10]);
} */

// if(dict.TryGetValue(50, out int value)){
//   Console.WriteLine("The given value is:{0}",value);
// }

string str = "aabbcddefffff123gggggggggggggggggff";
Dictionary<char, int> dict1 = new();
// dict1['A'] = 2;
// dict1['B'] = 3;
// dict1['C'] = 4;

// if(dict1.TryGetValue('A', out int value)){
//     Console.WriteLine("The given value is:{0}",value);
// }else{
//     Console.WriteLine("The given key is not present in the dictionary");
// }

// foreach(var item in str){

//     if(dict1.TryGetValue(char.ToUpper(item), out int value)){
//          dict1[char.ToUpper(item)] +=1;
//     }else{
//         dict1[char.ToUpper(item)] = 1;
//     }
// }




foreach(var item in str){
    if(dict1.ContainsKey(char.ToUpper(item))){

        dict1[char.ToUpper(item)] +=1;
    }
    else{
        dict1[char.ToUpper(item)] = 1;
    }
}
    int count = 0;
    char key = ' ';
    int firstUniqueCount = 1;
    char firstUniqueKey = ' ';

    int target = 7;
    int[] arr = {1,2,3,4,5,6,7,8,9,9,8};
    Dictionary<int,int> dict2 = new();

foreach(var item in dict1){
   
    if(count < item.Value){
        count = item.Value;
        key = item.Key;
    }
    if(firstUniqueCount == item.Value ){
        firstUniqueCount = item.Value;
        firstUniqueKey = item.Key;
    }
    Console.WriteLine("Key is: {0}, Value is: {1}",item.Key,item.Value);
  
}

for(int i=0; i<arr.Length; i++){
   int  complement = target - arr[i];

    if(dict2.ContainsKey(complement)){
        //return (dict2[complement],i);
        Console.WriteLine("Target index are is: {0},{1}",dict2[complement],i);

    }
    else{
       dict2[arr[i]] = i;
    }

}
var dict3 = new HashSet<int>();
for(int i=0; i<arr.Length; i++){
   
    if(dict3.Contains(arr[i])){
        //return (dict2[complement],i);
        Console.WriteLine("Duplicate found: {0}", arr[i]);
    }
    else{
       dict3.Add(arr[i]);
    }

}

int[] arr1 = { 4, 2, 7, 2, 4, 9 };
int[] arr2 = { 10, 5, 20, 8, 15 };

HashSet<int> uniqueNumbers = new HashSet<int>();
HashSet<int> result = new HashSet<int>();

for(int i=0; i<arr1.Length; i++){
    if(uniqueNumbers.Contains(arr1[i])){
       result.Add(arr1[i]);
       Console.WriteLine("Hashset duplicate found: {0}", arr1[i]);

    }else{
        uniqueNumbers.Add(arr1[i]);
    }
}
int n2 = arr2.Length;
int max = int.MinValue;
int secondMax = 0;

for (int i = 0; i < n2; i++)
{
    // Your logic
    if(arr2[i]>max){
        int temp = max;
        max = arr2[i];
        secondMax = temp;
    }
    else if(arr2[i] > secondMax){
        secondMax = arr2[i];
    }

}
  Console.WriteLine("First Max is: {0}, Second max is: {1}",max,secondMax);  
  Console.WriteLine("Heighest Key is: {0}, Heighest Value is: {1}",key,count);  
  Console.WriteLine("First occurance Key is: {0}, Value is: {1}",firstUniqueKey,firstUniqueCount);


