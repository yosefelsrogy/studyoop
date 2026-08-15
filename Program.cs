using studyoop;
namespace studyoop;

internal class program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        #region q1

        //DelivaryAddress d1 = new DelivaryAddress("qalag", "pap", 10);
        //DelivaryAddress d2 = new DelivaryAddress("salam", "town", 20);
        //d2 = d1;
        //Console.WriteLine(d1);
        //Console.WriteLine(d2); 
        #endregion        
        DelivaryCinter cinter1 = new DelivaryCinter();
        for (int i = 0; i <= 2; i++)
        {
            Console.WriteLine($"EnterShipment{i}Data");

            string inputTrack;
            do
            {
                Console.Write("Tracking code:\t");
                inputTrack = Console.ReadLine();
            } while (string.IsNullOrWhiteSpace(inputTrack));

            string inputDesc;
            do
            {
                Console.Write("Description:\t");
                inputDesc = Console.ReadLine();
            } while (string.IsNullOrWhiteSpace(inputDesc));

            Boolean valid;
            double inputWeight;
            do
            {
                Console.Write("Weight:\t");
                valid = double.TryParse(Console.ReadLine(), out inputWeight);
            } while (!valid || inputWeight <= 0);

            decimal inputFee;
            do
            {
                Console.Write("DelivaryFee:\t");
                valid = decimal.TryParse(Console.ReadLine(), out inputFee);
            } while (!valid);

            String c;
            String s;
            int b;
            do
            {
                Console.Write("City:\t");
                c = Console.ReadLine();
            } while (string.IsNullOrEmpty(c));

            do
            {
                Console.Write("street:\t");
                s = Console.ReadLine();
            } while (string.IsNullOrEmpty(s));

            do
            {
                Console.Write("buildingNumber:\t");
                valid = int.TryParse(Console.ReadLine(), out b);
            } while (!valid);

            //Address1

            DelivaryAddress addr = new DelivaryAddress(c, s, b);
            Shipment sh1 = new Shipment(inputTrack, inputDesc, inputWeight, inputFee, addr);


            if (cinter1.AddShipment(sh1))
                Console.WriteLine("Shipment Added successfully.");
            else
                Console.WriteLine("Shipment not added.");
         }
            
            Console.WriteLine("---AllShipments---");
            for (int i = 0; i <= 2; i++)
            {
                Shipment ship = cinter1[i]; 
                if (ship != null)
                {
                    ship.printShipment();
                    Console.WriteLine("--------------------");
                }
            }
            //search by tracking code
            Console.Write("Enter a tracking code to search: ");
            string UserTrackingCode = Console.ReadLine();

            Shipment found = cinter1[UserTrackingCode]; 
            if (found != null)
            {
                Console.WriteLine($"Shipment found: {found.TrackingCode} - {found.Description}");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            // 5. تجربة نسخ الـ Struct لإثبات إن الأصلي مبيتغيرش
            Console.WriteLine("\n---StructCopyTest---");
            DelivaryAddress originalAddr = new DelivaryAddress("Cairo", "Tahrir Street", 15);
            DelivaryAddress copiedAddr = originalAddr; // نسَخ القيمة

            copiedAddr.Street = "Makram Ebeid Street"; // تعديل النسخة فقط
            copiedAddr.BuildingNumber = 20;

            Console.WriteLine($"Original Address: {originalAddr.GetFullAddress()}");
            Console.WriteLine($"Copied Address  : {copiedAddr.GetFullAddress()}");
        }

    }
}fb
