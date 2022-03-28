using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace IctSkCommon.Utils
{
    namespace ThreadSafe
    {
        public class ConcurrentList<T>
        {
            object LockList = new object();
            List<T> _List = new List<T>();

            public int Count
            {
                get
                {
                    int _Count = -1;
                    bool lockTaken = false;
                    try
                    {
                        Monitor.Enter(LockList, ref lockTaken);
                        _Count = _List.Count;
                    }
                    catch (Exception e) { _Count = -1; }
                    finally { if (lockTaken) Monitor.Exit(LockList); }

                    return _Count;
                }
            }

            public T this[int index]
            {
                get
                {
                    object item = null;

                    bool lockTaken = false;
                    try
                    {
                        Monitor.Enter(LockList, ref lockTaken);
                        item = _List[index];
                    }
                    catch (Exception e) { item = null; }
                    finally { if (lockTaken) Monitor.Exit(LockList); }

                    return (T)item;
                }
                set
                {
                    bool lockTaken = false;
                    try
                    {
                        Monitor.Enter(LockList, ref lockTaken);
                        _List[index] = value;
                    }
                    catch (Exception e) { Console.WriteLine("Exception  ConcurrentList[index]"); }
                    finally { if (lockTaken) Monitor.Exit(LockList); }
                }
            }

            public bool Add(T item)
            {
                bool IsSuccess = true;
                bool lockTaken = false;
                try
                {
                    Monitor.Enter(LockList, ref lockTaken);
                    _List.Add(item);
                }
                catch (Exception e) { IsSuccess = false; }
                finally { if (lockTaken) Monitor.Exit(LockList); }

                return IsSuccess;
            }

            public bool Remove(T item)
            {
                bool IsSuccess = true;
                bool lockTaken = false;
                try
                {
                    Monitor.Enter(LockList, ref lockTaken);
                    _List.Remove(item);
                }
                catch (Exception e) { IsSuccess = false; }
                finally { if (lockTaken) Monitor.Exit(LockList); }

                return IsSuccess;
            }

            public bool RemoveAt(int index)
            {
                bool IsSuccess = true;
                bool lockTaken = false;
                try
                {
                    Monitor.Enter(LockList, ref lockTaken);
                    _List.RemoveAt(index);
                }
                catch (Exception e) { IsSuccess = false; }
                finally { if (lockTaken) Monitor.Exit(LockList); }

                return IsSuccess;
            }

            public bool Clear()
            {
                bool IsSuccess = true;
                bool lockTaken = false;
                try
                {
                    Monitor.Enter(LockList, ref lockTaken);
                    _List.Clear();
                }
                catch (Exception e) { IsSuccess = false; }
                finally { if (lockTaken) Monitor.Exit(LockList); }

                return IsSuccess;
            }

            // Enumerator 불가능
            // 구조상 멀티 쓰레드 불가능 판단
        }

    }
}
