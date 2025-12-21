//Lab1
string txt_input = Console.ReadLine();
char[] charArray = txt_input.ToCharArray();
for (var i = txt_input.Length - 1; i>=0 ; i--)
{
    Console.Write(txt_input[i]);
}

//Lab2
string txt_input2 = Console.ReadLine();
txt_input2 = txt_input2.Replace("-+", "0");
Console.WriteLine(txt_input2);