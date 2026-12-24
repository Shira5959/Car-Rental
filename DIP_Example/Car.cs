namespace DIP_Example
{
    public class Car
    {
        public Car(IEngine eng)
        {
            CurrentEngine = eng;
        }
        public IEngine CurrentEngine { get; set; }
        public void Drive()
        {
            CurrentEngine.On();
        }
    }
}
