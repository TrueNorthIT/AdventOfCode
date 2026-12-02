var t=File.ReadAllText("i");
int f(int x)=>"roygbv".IndexOf(("r"+t)[x]);
int a=0;
for(int x=0;;x++)
{
    var d=(f(x+1)-f(x)+6)%6;
    Console.WriteLine((a+=d==0?6:d,t.Length*6-5));
}