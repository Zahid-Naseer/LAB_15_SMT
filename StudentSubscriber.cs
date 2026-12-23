namespace LAB_15_SMT
{
    internal class StudentSubscriber : IObserver
    {
        private string name;

        public StudentSubscriber(string name)
        {
            this.name = name;
        }

        public void Update(string lectureTitle)
        {
            Console.WriteLine(name + " received notification: " + lectureTitle);
        }
    }
}
