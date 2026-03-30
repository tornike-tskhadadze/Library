namespace Crud.Api
{
    public interface IMyInterface
    {
        int Value { get; }
    }

    public class MyClass : IMyInterface
    {
        public MyClass()
        {
            Value = Random.Shared.Next(1, 1000);
        }

        public int Value { get; }
    }
}
