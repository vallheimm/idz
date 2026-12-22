using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Threading;

namespace EventListener
{
    public interface IObserver 
    {
        void Update(ISubject subject);
    }

    public interface ISubject
    {
        void Attach(IObserver observer);
        void Detach(IObserver observer);
        void Notify();
    }

    public class Subject : ISubject
    {
        public int State { get; set; }
        private List<IObserver> _observers = new List<IObserver>();
        public void Attach(IObserver observer)
        {
            Console.WriteLine("Subject: Attached an observer.");
            this._observers.Add(observer);
        }
        public void Detach(IObserver observer)
        {
            this._observers.Remove(observer);
            Console.WriteLine("Subject: Detached an observer.");
        }
        public void Notify()
        {
            Console.WriteLine("Subject: Notifying observers...");

            foreach (var observer in _observers)
            {
                observer.Update(this);
            }
        }
    }

    public class AutoSaveObserver : IObserver
    {
        private readonly Action _save;

        public AutoSaveObserver(Action save)
        {
            _save = save;
        }

        public void Update(ISubject subject)
        {
            _save();
        }
    }

    public class ParagraphObserver : IObserver
    {
        private readonly Action<string> _showMessage;

        public ParagraphObserver(Action<string> showMessage)
        {
            _showMessage = showMessage;
        }

        public void Update(ISubject subject)
        {
            if (subject is Subject s)
            {
                _showMessage($"Кiлькiсть абзацiв: {s.State}");
            }
        }
    }
}
