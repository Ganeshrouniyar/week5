namespace Week5
{
    public class AbsBike : AbsVehicle
    {
        public override void StartEngine()
        {
            Console.WriteLine("Abstract Bike engine started.");
        }

        public override void StopEngine()
        {
            Console.WriteLine("Abstract Bike engine stopped.");
        }
    }
}
