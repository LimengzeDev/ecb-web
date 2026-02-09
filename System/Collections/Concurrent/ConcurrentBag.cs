using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Threading;

namespace System.Collections.Concurrent
{
	// Token: 0x020003D1 RID: 977
	[ComVisible(false)]
	[DebuggerTypeProxy(typeof(SystemThreadingCollection_IProducerConsumerCollectionDebugView<>))]
	[DebuggerDisplay("Count = {Count}")]
	[__DynamicallyInvokable]
	[HostProtection(SecurityAction.LinkDemand, Synchronization = true, ExternalThreading = true)]
	[Serializable]
	public class ConcurrentBag<T> : IProducerConsumerCollection<T>, IEnumerable<!0>, IEnumerable, ICollection, IReadOnlyCollection<T>
	{
		// Token: 0x06002581 RID: 9601 RVA: 0x000AE3D6 File Offset: 0x000AC5D6
		[__DynamicallyInvokable]
		public ConcurrentBag()
		{
			this.Initialize(null);
		}

		// Token: 0x06002582 RID: 9602 RVA: 0x000AE3E5 File Offset: 0x000AC5E5
		[__DynamicallyInvokable]
		public ConcurrentBag(IEnumerable<T> collection)
		{
			if (collection == null)
			{
				throw new ArgumentNullException("collection", SR.GetString("ConcurrentBag_Ctor_ArgumentNullException"));
			}
			this.Initialize(collection);
		}

		// Token: 0x06002583 RID: 9603 RVA: 0x000AE40C File Offset: 0x000AC60C
		private void Initialize(IEnumerable<T> collection)
		{
			this.m_locals = new ThreadLocal<ConcurrentBag<T>.ThreadLocalList>();
			if (collection != null)
			{
				ConcurrentBag<T>.ThreadLocalList threadList = this.GetThreadList(true);
				foreach (T item in collection)
				{
					threadList.Add(item, false);
				}
			}
		}

		// Token: 0x06002584 RID: 9604 RVA: 0x000AE46C File Offset: 0x000AC66C
		[__DynamicallyInvokable]
		public void Add(T item)
		{
			ConcurrentBag<T>.ThreadLocalList threadList = this.GetThreadList(true);
			this.AddInternal(threadList, item);
		}

		// Token: 0x06002585 RID: 9605 RVA: 0x000AE48C File Offset: 0x000AC68C
		private void AddInternal(ConcurrentBag<T>.ThreadLocalList list, T item)
		{
			bool flag = false;
			try
			{
				Interlocked.Exchange(ref list.m_currentOp, 1);
				if (list.Count < 2 || this.m_needSync)
				{
					list.m_currentOp = 0;
					Monitor.Enter(list, ref flag);
				}
				list.Add(item, flag);
			}
			finally
			{
				list.m_currentOp = 0;
				if (flag)
				{
					Monitor.Exit(list);
				}
			}
		}

		// Token: 0x06002586 RID: 9606 RVA: 0x000AE4F8 File Offset: 0x000AC6F8
		[__DynamicallyInvokable]
		bool IProducerConsumerCollection<!0>.TryAdd(T item)
		{
			this.Add(item);
			return true;
		}

		// Token: 0x06002587 RID: 9607 RVA: 0x000AE502 File Offset: 0x000AC702
		[__DynamicallyInvokable]
		public bool TryTake(out T result)
		{
			return this.TryTakeOrPeek(out result, true);
		}

		// Token: 0x06002588 RID: 9608 RVA: 0x000AE50C File Offset: 0x000AC70C
		[__DynamicallyInvokable]
		public bool TryPeek(out T result)
		{
			return this.TryTakeOrPeek(out result, false);
		}

		// Token: 0x06002589 RID: 9609 RVA: 0x000AE518 File Offset: 0x000AC718
		private bool TryTakeOrPeek(out T result, bool take)
		{
			ConcurrentBag<T>.ThreadLocalList threadList = this.GetThreadList(false);
			if (threadList == null || threadList.Count == 0)
			{
				return this.Steal(out result, take);
			}
			bool flag = false;
			try
			{
				if (take)
				{
					Interlocked.Exchange(ref threadList.m_currentOp, 2);
					if (threadList.Count <= 2 || this.m_needSync)
					{
						threadList.m_currentOp = 0;
						Monitor.Enter(threadList, ref flag);
						if (threadList.Count == 0)
						{
							if (flag)
							{
								try
								{
								}
								finally
								{
									flag = false;
									Monitor.Exit(threadList);
								}
							}
							return this.Steal(out result, true);
						}
					}
					threadList.Remove(out result);
				}
				else if (!threadList.Peek(out result))
				{
					return this.Steal(out result, false);
				}
			}
			finally
			{
				threadList.m_currentOp = 0;
				if (flag)
				{
					Monitor.Exit(threadList);
				}
			}
			return true;
		}

		// Token: 0x0600258A RID: 9610 RVA: 0x000AE5E8 File Offset: 0x000AC7E8
		private ConcurrentBag<T>.ThreadLocalList GetThreadList(bool forceCreate)
		{
			ConcurrentBag<T>.ThreadLocalList threadLocalList = this.m_locals.Value;
			if (threadLocalList != null)
			{
				return threadLocalList;
			}
			if (forceCreate)
			{
				object globalListsLock = this.GlobalListsLock;
				lock (globalListsLock)
				{
					if (this.m_headList == null)
					{
						threadLocalList = new ConcurrentBag<T>.ThreadLocalList(Thread.CurrentThread);
						this.m_headList = threadLocalList;
						this.m_tailList = threadLocalList;
					}
					else
					{
						threadLocalList = this.GetUnownedList();
						if (threadLocalList == null)
						{
							threadLocalList = new ConcurrentBag<T>.ThreadLocalList(Thread.CurrentThread);
							this.m_tailList.m_nextList = threadLocalList;
							this.m_tailList = threadLocalList;
						}
					}
					this.m_locals.Value = threadLocalList;
					return threadLocalList;
				}
			}
			return null;
		}

		// Token: 0x0600258B RID: 9611 RVA: 0x000AE6A0 File Offset: 0x000AC8A0
		private ConcurrentBag<T>.ThreadLocalList GetUnownedList()
		{
			for (ConcurrentBag<T>.ThreadLocalList threadLocalList = this.m_headList; threadLocalList != null; threadLocalList = threadLocalList.m_nextList)
			{
				if (threadLocalList.m_ownerThread.ThreadState == System.Threading.ThreadState.Stopped)
				{
					threadLocalList.m_ownerThread = Thread.CurrentThread;
					return threadLocalList;
				}
			}
			return null;
		}

		// Token: 0x0600258C RID: 9612 RVA: 0x000AE6E4 File Offset: 0x000AC8E4
		private bool Steal(out T result, bool take)
		{
			if (take)
			{
				CDSCollectionETWBCLProvider.Log.ConcurrentBag_TryTakeSteals();
			}
			else
			{
				CDSCollectionETWBCLProvider.Log.ConcurrentBag_TryPeekSteals();
			}
			List<int> list = new List<int>();
			for (;;)
			{
				list.Clear();
				bool flag = false;
				ConcurrentBag<T>.ThreadLocalList threadLocalList;
				for (threadLocalList = this.m_headList; threadLocalList != null; threadLocalList = threadLocalList.m_nextList)
				{
					list.Add(threadLocalList.m_version);
					if (threadLocalList.m_head != null && this.TrySteal(threadLocalList, out result, take))
					{
						return true;
					}
				}
				threadLocalList = this.m_headList;
				foreach (int num in list)
				{
					if (num != threadLocalList.m_version)
					{
						flag = true;
						if (threadLocalList.m_head != null && this.TrySteal(threadLocalList, out result, take))
						{
							return true;
						}
					}
					threadLocalList = threadLocalList.m_nextList;
				}
				if (!flag)
				{
					goto Block_6;
				}
			}
			return true;
			Block_6:
			result = default(T);
			return false;
		}

		// Token: 0x0600258D RID: 9613 RVA: 0x000AE7DC File Offset: 0x000AC9DC
		private bool TrySteal(ConcurrentBag<T>.ThreadLocalList list, out T result, bool take)
		{
			bool result2;
			lock (list)
			{
				if (this.CanSteal(list))
				{
					list.Steal(out result, take);
					result2 = true;
				}
				else
				{
					result = default(T);
					result2 = false;
				}
			}
			return result2;
		}

		// Token: 0x0600258E RID: 9614 RVA: 0x000AE830 File Offset: 0x000ACA30
		private bool CanSteal(ConcurrentBag<T>.ThreadLocalList list)
		{
			if (list.Count <= 2 && list.m_currentOp != 0)
			{
				SpinWait spinWait = default(SpinWait);
				while (list.m_currentOp != 0)
				{
					spinWait.SpinOnce();
				}
			}
			return list.Count > 0;
		}

		// Token: 0x0600258F RID: 9615 RVA: 0x000AE878 File Offset: 0x000ACA78
		[__DynamicallyInvokable]
		public void CopyTo(T[] array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array", SR.GetString("ConcurrentBag_CopyTo_ArgumentNullException"));
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index", SR.GetString("ConcurrentBag_CopyTo_ArgumentOutOfRangeException"));
			}
			if (this.m_headList == null)
			{
				return;
			}
			bool lockTaken = false;
			try
			{
				this.FreezeBag(ref lockTaken);
				this.ToList().CopyTo(array, index);
			}
			finally
			{
				this.UnfreezeBag(lockTaken);
			}
		}

		// Token: 0x06002590 RID: 9616 RVA: 0x000AE8F4 File Offset: 0x000ACAF4
		[__DynamicallyInvokable]
		void ICollection.CopyTo(Array array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array", SR.GetString("ConcurrentBag_CopyTo_ArgumentNullException"));
			}
			bool lockTaken = false;
			try
			{
				this.FreezeBag(ref lockTaken);
				((ICollection)this.ToList()).CopyTo(array, index);
			}
			finally
			{
				this.UnfreezeBag(lockTaken);
			}
		}

		// Token: 0x06002591 RID: 9617 RVA: 0x000AE94C File Offset: 0x000ACB4C
		[__DynamicallyInvokable]
		public T[] ToArray()
		{
			if (this.m_headList == null)
			{
				return new T[0];
			}
			bool lockTaken = false;
			T[] result;
			try
			{
				this.FreezeBag(ref lockTaken);
				result = this.ToList().ToArray();
			}
			finally
			{
				this.UnfreezeBag(lockTaken);
			}
			return result;
		}

		// Token: 0x06002592 RID: 9618 RVA: 0x000AE99C File Offset: 0x000ACB9C
		[__DynamicallyInvokable]
		public IEnumerator<T> GetEnumerator()
		{
			if (this.m_headList == null)
			{
				return new List<T>().GetEnumerator();
			}
			bool lockTaken = false;
			IEnumerator<T> result;
			try
			{
				this.FreezeBag(ref lockTaken);
				result = this.ToList().GetEnumerator();
			}
			finally
			{
				this.UnfreezeBag(lockTaken);
			}
			return result;
		}

		// Token: 0x06002593 RID: 9619 RVA: 0x000AE9FC File Offset: 0x000ACBFC
		[__DynamicallyInvokable]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06002594 RID: 9620 RVA: 0x000AEA04 File Offset: 0x000ACC04
		[OnSerializing]
		private void OnSerializing(StreamingContext context)
		{
			this.m_serializationArray = this.ToArray();
		}

		// Token: 0x06002595 RID: 9621 RVA: 0x000AEA14 File Offset: 0x000ACC14
		[OnDeserialized]
		private void OnDeserialized(StreamingContext context)
		{
			this.m_locals = new ThreadLocal<ConcurrentBag<T>.ThreadLocalList>();
			ConcurrentBag<T>.ThreadLocalList threadList = this.GetThreadList(true);
			foreach (T item in this.m_serializationArray)
			{
				threadList.Add(item, false);
			}
			this.m_headList = threadList;
			this.m_tailList = threadList;
			this.m_serializationArray = null;
		}

		// Token: 0x1700095B RID: 2395
		// (get) Token: 0x06002596 RID: 9622 RVA: 0x000AEA74 File Offset: 0x000ACC74
		[__DynamicallyInvokable]
		public int Count
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.m_headList == null)
				{
					return 0;
				}
				bool lockTaken = false;
				int countInternal;
				try
				{
					this.FreezeBag(ref lockTaken);
					countInternal = this.GetCountInternal();
				}
				finally
				{
					this.UnfreezeBag(lockTaken);
				}
				return countInternal;
			}
		}

		// Token: 0x1700095C RID: 2396
		// (get) Token: 0x06002597 RID: 9623 RVA: 0x000AEABC File Offset: 0x000ACCBC
		[__DynamicallyInvokable]
		public bool IsEmpty
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.m_headList == null)
				{
					return true;
				}
				bool lockTaken = false;
				bool result;
				try
				{
					this.FreezeBag(ref lockTaken);
					for (ConcurrentBag<T>.ThreadLocalList threadLocalList = this.m_headList; threadLocalList != null; threadLocalList = threadLocalList.m_nextList)
					{
						if (threadLocalList.m_head != null)
						{
							return false;
						}
					}
					result = true;
				}
				finally
				{
					this.UnfreezeBag(lockTaken);
				}
				return result;
			}
		}

		// Token: 0x1700095D RID: 2397
		// (get) Token: 0x06002598 RID: 9624 RVA: 0x000AEB24 File Offset: 0x000ACD24
		[__DynamicallyInvokable]
		bool ICollection.IsSynchronized
		{
			[__DynamicallyInvokable]
			get
			{
				return false;
			}
		}

		// Token: 0x1700095E RID: 2398
		// (get) Token: 0x06002599 RID: 9625 RVA: 0x000AEB27 File Offset: 0x000ACD27
		[__DynamicallyInvokable]
		object ICollection.SyncRoot
		{
			[__DynamicallyInvokable]
			get
			{
				throw new NotSupportedException(SR.GetString("ConcurrentCollection_SyncRoot_NotSupported"));
			}
		}

		// Token: 0x1700095F RID: 2399
		// (get) Token: 0x0600259A RID: 9626 RVA: 0x000AEB38 File Offset: 0x000ACD38
		private object GlobalListsLock
		{
			get
			{
				return this.m_locals;
			}
		}

		// Token: 0x0600259B RID: 9627 RVA: 0x000AEB40 File Offset: 0x000ACD40
		private void FreezeBag(ref bool lockTaken)
		{
			Monitor.Enter(this.GlobalListsLock, ref lockTaken);
			this.m_needSync = true;
			this.AcquireAllLocks();
			this.WaitAllOperations();
		}

		// Token: 0x0600259C RID: 9628 RVA: 0x000AEB61 File Offset: 0x000ACD61
		private void UnfreezeBag(bool lockTaken)
		{
			this.ReleaseAllLocks();
			this.m_needSync = false;
			if (lockTaken)
			{
				Monitor.Exit(this.GlobalListsLock);
			}
		}

		// Token: 0x0600259D RID: 9629 RVA: 0x000AEB80 File Offset: 0x000ACD80
		private void AcquireAllLocks()
		{
			bool flag = false;
			for (ConcurrentBag<T>.ThreadLocalList threadLocalList = this.m_headList; threadLocalList != null; threadLocalList = threadLocalList.m_nextList)
			{
				try
				{
					Monitor.Enter(threadLocalList, ref flag);
				}
				finally
				{
					if (flag)
					{
						threadLocalList.m_lockTaken = true;
						flag = false;
					}
				}
			}
		}

		// Token: 0x0600259E RID: 9630 RVA: 0x000AEBD0 File Offset: 0x000ACDD0
		private void ReleaseAllLocks()
		{
			for (ConcurrentBag<T>.ThreadLocalList threadLocalList = this.m_headList; threadLocalList != null; threadLocalList = threadLocalList.m_nextList)
			{
				if (threadLocalList.m_lockTaken)
				{
					threadLocalList.m_lockTaken = false;
					Monitor.Exit(threadLocalList);
				}
			}
		}

		// Token: 0x0600259F RID: 9631 RVA: 0x000AEC0C File Offset: 0x000ACE0C
		private void WaitAllOperations()
		{
			for (ConcurrentBag<T>.ThreadLocalList threadLocalList = this.m_headList; threadLocalList != null; threadLocalList = threadLocalList.m_nextList)
			{
				if (threadLocalList.m_currentOp != 0)
				{
					SpinWait spinWait = default(SpinWait);
					while (threadLocalList.m_currentOp != 0)
					{
						spinWait.SpinOnce();
					}
				}
			}
		}

		// Token: 0x060025A0 RID: 9632 RVA: 0x000AEC58 File Offset: 0x000ACE58
		private int GetCountInternal()
		{
			int num = 0;
			checked
			{
				for (ConcurrentBag<T>.ThreadLocalList threadLocalList = this.m_headList; threadLocalList != null; threadLocalList = threadLocalList.m_nextList)
				{
					num += threadLocalList.Count;
				}
				return num;
			}
		}

		// Token: 0x060025A1 RID: 9633 RVA: 0x000AEC88 File Offset: 0x000ACE88
		private List<T> ToList()
		{
			List<T> list = new List<T>();
			for (ConcurrentBag<T>.ThreadLocalList threadLocalList = this.m_headList; threadLocalList != null; threadLocalList = threadLocalList.m_nextList)
			{
				for (ConcurrentBag<T>.Node node = threadLocalList.m_head; node != null; node = node.m_next)
				{
					list.Add(node.m_value);
				}
			}
			return list;
		}

		// Token: 0x0400203E RID: 8254
		[NonSerialized]
		private ThreadLocal<ConcurrentBag<T>.ThreadLocalList> m_locals;

		// Token: 0x0400203F RID: 8255
		[NonSerialized]
		private volatile ConcurrentBag<T>.ThreadLocalList m_headList;

		// Token: 0x04002040 RID: 8256
		[NonSerialized]
		private volatile ConcurrentBag<T>.ThreadLocalList m_tailList;

		// Token: 0x04002041 RID: 8257
		[NonSerialized]
		private bool m_needSync;

		// Token: 0x04002042 RID: 8258
		private T[] m_serializationArray;

		// Token: 0x0200080A RID: 2058
		[Serializable]
		internal class Node
		{
			// Token: 0x060044C4 RID: 17604 RVA: 0x0011F9B7 File Offset: 0x0011DBB7
			public Node(T value)
			{
				this.m_value = value;
			}

			// Token: 0x04003548 RID: 13640
			public readonly T m_value;

			// Token: 0x04003549 RID: 13641
			public ConcurrentBag<T>.Node m_next;

			// Token: 0x0400354A RID: 13642
			public ConcurrentBag<T>.Node m_prev;
		}

		// Token: 0x0200080B RID: 2059
		internal class ThreadLocalList
		{
			// Token: 0x060044C5 RID: 17605 RVA: 0x0011F9C6 File Offset: 0x0011DBC6
			internal ThreadLocalList(Thread ownerThread)
			{
				this.m_ownerThread = ownerThread;
			}

			// Token: 0x060044C6 RID: 17606 RVA: 0x0011F9D8 File Offset: 0x0011DBD8
			internal void Add(T item, bool updateCount)
			{
				ConcurrentBag<T>.Node node;
				checked
				{
					this.m_count++;
					node = new ConcurrentBag<T>.Node(item);
				}
				if (this.m_head == null)
				{
					this.m_head = node;
					this.m_tail = node;
					this.m_version++;
				}
				else
				{
					node.m_next = this.m_head;
					this.m_head.m_prev = node;
					this.m_head = node;
				}
				if (updateCount)
				{
					this.m_count -= this.m_stealCount;
					this.m_stealCount = 0;
				}
			}

			// Token: 0x060044C7 RID: 17607 RVA: 0x0011FA6C File Offset: 0x0011DC6C
			internal void Remove(out T result)
			{
				ConcurrentBag<T>.Node head = this.m_head;
				this.m_head = this.m_head.m_next;
				if (this.m_head != null)
				{
					this.m_head.m_prev = null;
				}
				else
				{
					this.m_tail = null;
				}
				this.m_count--;
				result = head.m_value;
			}

			// Token: 0x060044C8 RID: 17608 RVA: 0x0011FAD4 File Offset: 0x0011DCD4
			internal bool Peek(out T result)
			{
				ConcurrentBag<T>.Node head = this.m_head;
				if (head != null)
				{
					result = head.m_value;
					return true;
				}
				result = default(T);
				return false;
			}

			// Token: 0x060044C9 RID: 17609 RVA: 0x0011FB04 File Offset: 0x0011DD04
			internal void Steal(out T result, bool remove)
			{
				ConcurrentBag<T>.Node tail = this.m_tail;
				if (remove)
				{
					this.m_tail = this.m_tail.m_prev;
					if (this.m_tail != null)
					{
						this.m_tail.m_next = null;
					}
					else
					{
						this.m_head = null;
					}
					this.m_stealCount++;
				}
				result = tail.m_value;
			}

			// Token: 0x17000F98 RID: 3992
			// (get) Token: 0x060044CA RID: 17610 RVA: 0x0011FB6F File Offset: 0x0011DD6F
			internal int Count
			{
				get
				{
					return this.m_count - this.m_stealCount;
				}
			}

			// Token: 0x0400354B RID: 13643
			internal volatile ConcurrentBag<T>.Node m_head;

			// Token: 0x0400354C RID: 13644
			private volatile ConcurrentBag<T>.Node m_tail;

			// Token: 0x0400354D RID: 13645
			internal volatile int m_currentOp;

			// Token: 0x0400354E RID: 13646
			private int m_count;

			// Token: 0x0400354F RID: 13647
			internal int m_stealCount;

			// Token: 0x04003550 RID: 13648
			internal volatile ConcurrentBag<T>.ThreadLocalList m_nextList;

			// Token: 0x04003551 RID: 13649
			internal bool m_lockTaken;

			// Token: 0x04003552 RID: 13650
			internal Thread m_ownerThread;

			// Token: 0x04003553 RID: 13651
			internal volatile int m_version;
		}

		// Token: 0x0200080C RID: 2060
		internal enum ListOperation
		{
			// Token: 0x04003555 RID: 13653
			None,
			// Token: 0x04003556 RID: 13654
			Add,
			// Token: 0x04003557 RID: 13655
			Take
		}
	}
}
