//1.Print Hello and Name
//Write a C# Sharp program to print Hello and your name in a separate line.
string hoten = "Tran Thi Dieu Chau";
Console.WriteLine($"Hello: {hoten}");
//2.Sum of Two Numbers
//Write a C# Sharp program to print the sum of two numbers.
Console.Write("Nhap gia tri a:");
int a = int.Parse(Console.ReadLine());
Console.Write("Nhap gia tri b:");
int b = int.Parse(Console.ReadLine());
int result = a + b;
Console.WriteLine($"Ket qua la : {a}+{b}={result}");
//3. Divide Two Numbers
//Write a C# Sharp program to print the result of dividing two numbers.
Console.Write("Nhap gia tri c:");
float c=float.Parse(Console.ReadLine());
Console.Write("Nhap gia tri d:");
float d=float.Parse(Console.ReadLine());
float kqua = c / d;
Console.WriteLine($"Ket qua la :{c}/{d}={kqua:f2} ");
//4. Specified Operations Results
//Write a C# Sharp program to print the results of the specified operations.
Console.WriteLine($"{-1 + 4 * 6}");
Console.WriteLine($"{-1 + 4 * 6}");
Console.WriteLine($"{14 + -4 * 6 / 11}");
Console.WriteLine($"{2 + 15 / 6 * 1 - 7 % 2}");
//5.Swap Two Numbers
//Write a C# Sharp program to swap two numbers.
int e = 22, f = 10;
Console.WriteLine($"Truoc khi hoan doi: e= {e},f={f}");
int temp = e;
e = f;
f = temp; 
Console.WriteLine($"Ket qua sau khi hoan doi: e={e}, f={f}");
//6.Multiply Three Numbers
//Write a C# Sharp program to print the output of the multiplication of three numbers entered by the user.
int m = 2, n = 3, p = 4;
int kq = m * n * p;
Console.WriteLine($"{ m} x {n} x {p} = {kq}");
//7. Arithmetic Operations
//Write a C# Sharp program to print on screen the output of adding, subtracting, multiplying and dividing
//two numbers entered by the user.
int l = 25, k = 4;
Console.WriteLine($"{l} + {k} = {l + k}");
Console.WriteLine($"{l} - {k} = {l - k}");
Console.WriteLine($"{l} x {k} = {l * k}");
Console.WriteLine($"{l} / {k} = {l / k}");
Console.WriteLine($"{l} mod {k} = {l % k}");
//8 (9). Average of Four Numbers
//Write a C# Sharp program that takes four numbers as input to calculate and print the average.
int h1= 10,h2=15,h3=20,h4=30;
Console.WriteLine($"The average of {h1}, {h2}, {h3}, {h4} is: {(h1 + h2 + h3 + h4) / 4}");
//9 (10).Specified Formula with Three Numbers
//Write a C# Sharp program that takes three numbers (x,y,z) as input and outputs (x+y).z and x.y + y.z.
int x= 5, y= 6, z=7;
Console.WriteLine($"Result of specified numbers {x}, {y} and {z}, (x+y).z is {(x + y) * z} and x.y + y.z is {x * y + y * z}");
//10 (12). Repeat Number in Rows
//Write a C# program that takes a number as input and displays it four times in a row (separated by blank
//spaces), and then four times in the next row, with no separation. You should do it twice: Use the
//console.Write and use {0}.
Console.Write("Nhap gia tri u:");
int u = int.Parse(Console.ReadLine());
Console.WriteLine("{0}{0}{0}{0}", u);
Console.WriteLine("{0} {0} {0} {0}", u);
Console.WriteLine("{0}{0}{0}{0}", u);
Console.WriteLine("{0} {0} {0} {0}", u);
//11 (13).Rectangle Pattern with Number
//Write a C# program that takes a number as input and displays a rectangle of 3 columns wide and 5 rows
//tall using that digit.
Console.Write("Nhap gia tri v:");
int v= int.Parse(Console.ReadLine());
Console.WriteLine("{0}{0}{0}", v);
Console.WriteLine("{0} {0}", v);
Console.WriteLine("{0} {0}", v);
Console.WriteLine("{0} {0}", v);
Console.WriteLine("{0}{0}{0}", v);
//12 (14).Celsius to Kelvin and Fahrenheit
//Write a C# program to convert Celsius degrees to Kelvin and Fahrenheit.
Console.Write("Nhap gia tri cua do C:");
int w= int.Parse(Console.ReadLine());
Console.WriteLine($"Kelvin= {w + 273}");
Console.WriteLine($"Fahrenheit = {w * 9/5 + 32}");
//13 (15).Remove Character by Index
//Write a C# program that removes a specified character from a non-empty string using the index of a
//character.
//Test Data:
//w3resource
//Sample Output:
//wresource
//w3resourc
//3resource
string str = "w3resource";
Console.WriteLine(str.Remove(1, 1));
Console.WriteLine(str.Remove(8, 1));
Console.WriteLine(str.Remove(0,1));
//14 (16). Swap First and Last Characters
//Write a C# program to create a new string from a given string where the first and last characters change
//their positions.
//Test Data:
//w3resource
//Python
//Sample Output:
//e3resourcw
//nythoP
//x
string s = "w3resource";
Console.WriteLine(s[s.Length - 1] + s.Substring(1, s.Length - 2) + s[0]);
//15 (20). Absolute Difference or Double It
//Write a C# program to get the absolute value of the difference between two given numbers. Return
//double the absolute value of the difference if the first number is greater than the second number
Console.Write("Nhap so n1:");
int n1 = int.Parse(Console.ReadLine());
Console.Write("Nhap so n2:");
int n2 = int.Parse(Console.ReadLine());
int diff = Math.Abs(n1 - n2);
int res = (n1 > n2) ? (diff * 2) : diff;
Console.WriteLine(res);
//16 (62). Reverse Strings in Parentheses
//Write a C# program to reverse the strings contained in each pair of matching parentheses in a given
//string. It should also remove the parentheses from the given string.
Console.Write("Nhap gia tri q:");
int q = int.Parse(Console.ReadLine());
int sum = (q / 100) + (q / 10 % 10) + (q % 10);
Console.WriteLine(sum);
//17 (76). Get ASCII Value of Character
//Write a C# Sharp program to get the ASCII value of a given character.
//Sample Output:
//Ascii value of 1 is: 49
//Ascii value of A is: 65
//Ascii value of a is: 97
//Ascii value of # is: 35
char g = Console.ReadLine()[0];
Console.WriteLine((int)g);
//18 (79). Integer to String and Vice Versa
//Write a C# Sharp program to convert an integer to a string and a string to an integer.
//Sample Output:
//Original value and type: 50, System.String
//Convert string to integer:
//Return value and type: 50, System.Int32
//Original value and type: 122, System.Int32
//Convert integer to string:
//Return value and type: 122, System.String
string j = "123";
int res1 = Convert.ToInt32(j);
Console.WriteLine(res1);
//19 (82). Remove Non-Letter Characters
string input = "C#@!is_Cool";
string output = input.Replace("@", "").Replace("!", "").Replace("_", "");
Console.WriteLine(output);
//20 (100).Equality of Value and Type
//Write a C# Sharp program to check the equality comparison (value and type) of two parameters. Return
//true if they are equal otherwise false.
//Sample Data:
//("AAA", "BBB")->False
//(true, false)->False
//(true, "true")->False
//(10, 10)->True
object v1 = 10, v2 = 10;
Console.WriteLine(v1.Equals(v2) && v1.GetType() == v2.GetType());