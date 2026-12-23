namespace LAB_15_SMT
{
    // The subject: it keeps a list of observers and notifies all of them.
    internal class StudyChannel
    {
        private string channelName;
        private List<IObserver> subscribers = new List<IObserver>();

        public StudyChannel(string channelName)
        {
            this.channelName = channelName;
        }

        public void Subscribe(IObserver observer, string studentName)
        {
            subscribers.Add(observer);
            Console.WriteLine(studentName + " subscribed to " + channelName + ".");
        }

        public void Unsubscribe(IObserver observer, string studentName)
        {
            subscribers.Remove(observer);
            Console.WriteLine(studentName + " unsubscribed from " + channelName + ".");
        }

        public void UploadLecture(string lectureTitle)
        {
            Console.WriteLine();
            Console.WriteLine("New lecture uploaded: " + lectureTitle);
            NotifySubscribers(lectureTitle);
        }

        private void NotifySubscribers(string lectureTitle)
        {
            foreach (IObserver subscriber in subscribers)
            {
                subscriber.Update(lectureTitle);
            }
        }
    }
}
