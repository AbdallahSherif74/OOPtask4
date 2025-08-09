namespace OOPtask4
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Duration D1 = new Duration(7802);
           Console.WriteLine( D1.ToString());

            
            
            Duration D2 = new Duration(10272);
            Duration D3 = new Duration();
            D3=D1 + D2;
            Console.WriteLine( D3.ToString());
            Console.WriteLine(D1++);
            Console.WriteLine(D1<D2);
            Console.WriteLine((DateTime)D1);
        }
    }
}
