var t=File.ReadAllText("i");
int f(int x)=>"roygbv".IndexOf(("r"+t)[x]);
for(int a=0,x=0;;x++)
 Console.WriteLine((a+=f(x+1)==f(x)?6:(f(x+1)-f(x)+6)%6,t.Length*6-5));