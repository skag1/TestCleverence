using System;
using System.Threading;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TestCleverence
{
    public static class Task2
    {
        private static int _count = 0;
        private static readonly ReaderWriterLockSlim _lock = new ReaderWriterLockSlim();

        public static int GetCount()
        {
            _lock.EnterReadLock();
            try
            {
                Thread.Sleep(10);
                return _count;
            }
            finally
            {
                _lock.ExitReadLock();
            }
        }

        public static void AddToCount(int value)
        {
            _lock.EnterWriteLock();
            try
            {
                Thread.Sleep(20);
                _count += value;
            }
            finally
            {
                _lock.ExitWriteLock();
            }
        }

        public static void Reset()
        {
            _lock.EnterWriteLock();
            try
            {
                _count = 0;
            }
            finally
            {
                _lock.ExitWriteLock();
            }
        }
    }
}
