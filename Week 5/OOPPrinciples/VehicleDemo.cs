namespace OOPPrinciples.VehicleDemo
{
    public class Vehicle
    {
        // TODO 1: Brand, Speed
        public string Brand = "";
        public double Speed;
        
        // TODO 2: Start(), Stop(), DisplayInfo()
        public void Start()
        {
            Console.WriteLine($"{Brand} is starting.");
            
        }

        public void Stop()
        {
            Console.WriteLine($"{Brand} is stopping.");
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Vehicle - Brand: {Brand}, Speed: {Speed} km/hr");
        }
    }

    public class Car : Vehicle
    {
        // TODO 3: unique field Seats; override DisplayInfo()
        public int Seats;

        public override void DisplayInfo()
        {
            Console.WriteLine($"Type: Car, Seats: {Seats}");
        }

        
    }
    

    public class Motorcycle : Vehicle
    {
        // TODO 4: unique field (e.g. HasFairing); override DisplayInfo()
        public bool HasFairing;

        public override void DisplayInfo()
        {
            Console.WriteLine($"Type: Motorcycle, Fairing: {HasFairing}");
        }
    }
}
