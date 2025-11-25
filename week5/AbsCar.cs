namespace Week5
{
    public class AbsCar : AbsVehicle
    {
        public override void StartEngine()
        {
            Console.WriteLine("Abstract Car engine started.");
        }

        public override void StopEngine()
        {
            Console.WriteLine("Abstract Car engine stopped.");
        }
    }
}
