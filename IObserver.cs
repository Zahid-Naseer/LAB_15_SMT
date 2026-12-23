namespace LAB_15_SMT
{
    // Every subscriber must have an Update method.
    internal interface IObserver
    {
        void Update(string lectureTitle);
    }
}
