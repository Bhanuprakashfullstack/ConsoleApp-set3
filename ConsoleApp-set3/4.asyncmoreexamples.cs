using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASyncOtherExmapleContainer
{
    class Coffeshop
    {
        public static async Task CallingFreindBhanuAtCoffeshop()
        {
            Console.WriteLine("Calling bhanu freind");
            await Task.Delay(5000);
            Console.WriteLine("bhanu - Freind came");
        }

        public static async Task CallingFreindKalaAtCoffeshop()
        {
            Console.WriteLine("Calling kala freind");
            await Task.Delay(10000);
            Console.WriteLine("Freind kala came");
        }

        public static async Task CallingFreindEswariAtCoffeshop()
        {
            Console.WriteLine("Calling Eswari freind");
            await Task.Delay(8000);
            Console.WriteLine("Freind Eswari came");
        }

    }

    class Program
    {
        public static async Task Main()
        {
            //await Coffeshop.CallingFreindPeterAtCoffeshop();  // Correct the way you are calling ayync method thats correct.


            Task callingbhanu = Coffeshop.CallingFreindBhanuAtCoffeshop();
            Task callingkala = Coffeshop.CallingFreindKalaAtCoffeshop();
            Task callingeswari = Coffeshop.CallingFreindEswariAtCoffeshop();

            await Task.WhenAll(callingbhanu, callingkala, callingeswari);









            //await Coffeshop.CallingFreindBhanuAtCoffeshop();
            //await Coffeshop.CallingFreindKalaAtCoffeshop();  /*these methods hold the way we are telling await
            //                                                   one after one arrive one will come 
            //                                                  */

            //await Coffeshop.CallingFreindEswariAtCoffeshop();


        }
    }
}


    //Task:Cokking , Task:chatfreind , Task:lisitnmusic -- concurenlty i can do that 

