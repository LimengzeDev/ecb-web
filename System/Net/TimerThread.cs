using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading;

namespace System.Net
{
	// Token: 0x0200021C RID: 540
	internal static class TimerThread
	{
		// Token: 0x060013D4 RID: 5076 RVA: 0x00069084 File Offset: 0x00067284
		static TimerThread()
		{
			TimerThread.s_ThreadEvents = new WaitHandle[]
			{
				TimerThread.s_ThreadShutdownEvent,
				TimerThread.s_ThreadReadyEvent
			};
			AppDomain.CurrentDomain.DomainUnload += TimerThread.OnDomainUnload;
		}

		// Token: 0x060013D5 RID: 5077 RVA: 0x000690FC File Offset: 0x000672FC
		internal static TimerThread.Queue CreateQueue(int durationMilliseconds)
		{
			if (durationMilliseconds == -1)
			{
				return new TimerThread.InfiniteTimerQueue();
			}
			if (durationMilliseconds < 0)
			{
				throw new ArgumentOutOfRangeException("durationMilliseconds");
			}
			LinkedList<WeakReference> obj = TimerThread.s_NewQueues;
			TimerThread.TimerQueue timerQueue;
			lock (obj)
			{
				timerQueue = new TimerThread.TimerQueue(durationMilliseconds);
				WeakReference value = new WeakReference(timerQueue);
				TimerThread.s_NewQueues.AddLast(value);
			}
			return timerQueue;
		}

		// Token: 0x060013D6 RID: 5078 RVA: 0x0006916C File Offset: 0x0006736C
		internal static TimerThread.Queue GetOrCreateQueue(int durationMilliseconds)
		{
			if (durationMilliseconds == -1)
			{
				return new TimerThread.InfiniteTimerQueue();
			}
			if (durationMilliseconds < 0)
			{
				throw new ArgumentOutOfRangeException("durationMilliseconds");
			}
			WeakReference weakReference = (WeakReference)TimerThread.s_QueuesCache[durationMilliseconds];
			TimerThread.TimerQueue timerQueue;
			if (weakReference == null || (timerQueue = (TimerThread.TimerQueue)weakReference.Target) == null)
			{
				LinkedList<WeakReference> obj = TimerThread.s_NewQueues;
				lock (obj)
				{
					weakReference = (WeakReference)TimerThread.s_QueuesCache[durationMilliseconds];
					if (weakReference == null || (timerQueue = (TimerThread.TimerQueue)weakReference.Target) == null)
					{
						timerQueue = new TimerThread.TimerQueue(durationMilliseconds);
						weakReference = new WeakReference(timerQueue);
						TimerThread.s_NewQueues.AddLast(weakReference);
						TimerThread.s_QueuesCache[durationMilliseconds] = weakReference;
						if (++TimerThread.s_CacheScanIteration % 32 == 0)
						{
							List<int> list = new List<int>();
							foreach (object obj2 in TimerThread.s_QueuesCache)
							{
								DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
								if (((WeakReference)dictionaryEntry.Value).Target == null)
								{
									list.Add((int)dictionaryEntry.Key);
								}
							}
							for (int i = 0; i < list.Count; i++)
							{
								TimerThread.s_QueuesCache.Remove(list[i]);
							}
						}
					}
				}
			}
			return timerQueue;
		}

		// Token: 0x060013D7 RID: 5079 RVA: 0x00069310 File Offset: 0x00067510
		private static void Prod()
		{
			TimerThread.s_ThreadReadyEvent.Set();
			if (Interlocked.CompareExchange(ref TimerThread.s_ThreadState, 1, 0) == 0)
			{
				new Thread(new ThreadStart(TimerThread.ThreadProc)).Start();
			}
		}

		// Token: 0x060013D8 RID: 5080 RVA: 0x00069350 File Offset: 0x00067550
		private static void ThreadProc()
		{
			Thread.CurrentThread.IsBackground = true;
			LinkedList<WeakReference> obj = TimerThread.s_Queues;
			lock (obj)
			{
				if (Interlocked.CompareExchange(ref TimerThread.s_ThreadState, 1, 1) == 1)
				{
					bool flag2 = true;
					while (flag2)
					{
						try
						{
							TimerThread.s_ThreadReadyEvent.Reset();
							for (;;)
							{
								if (TimerThread.s_NewQueues.Count > 0)
								{
									LinkedList<WeakReference> obj2 = TimerThread.s_NewQueues;
									lock (obj2)
									{
										for (LinkedListNode<WeakReference> first = TimerThread.s_NewQueues.First; first != null; first = TimerThread.s_NewQueues.First)
										{
											TimerThread.s_NewQueues.Remove(first);
											TimerThread.s_Queues.AddLast(first);
										}
									}
								}
								int tickCount = Environment.TickCount;
								int num = 0;
								bool flag4 = false;
								LinkedListNode<WeakReference> linkedListNode = TimerThread.s_Queues.First;
								while (linkedListNode != null)
								{
									TimerThread.TimerQueue timerQueue = (TimerThread.TimerQueue)linkedListNode.Value.Target;
									if (timerQueue == null)
									{
										LinkedListNode<WeakReference> next = linkedListNode.Next;
										TimerThread.s_Queues.Remove(linkedListNode);
										linkedListNode = next;
									}
									else
									{
										int num2;
										if (timerQueue.Fire(out num2) && (!flag4 || TimerThread.IsTickBetween(tickCount, num, num2)))
										{
											num = num2;
											flag4 = true;
										}
										linkedListNode = linkedListNode.Next;
									}
								}
								int tickCount2 = Environment.TickCount;
								int millisecondsTimeout = (int)(flag4 ? (TimerThread.IsTickBetween(tickCount, num, tickCount2) ? (Math.Min((uint)(num - tickCount2), 2147483632U) + 15U) : 0U) : 30000U);
								int num3 = WaitHandle.WaitAny(TimerThread.s_ThreadEvents, millisecondsTimeout, false);
								if (num3 == 0)
								{
									break;
								}
								if (num3 == 258 && !flag4)
								{
									Interlocked.CompareExchange(ref TimerThread.s_ThreadState, 0, 1);
									if (!TimerThread.s_ThreadReadyEvent.WaitOne(0, false) || Interlocked.CompareExchange(ref TimerThread.s_ThreadState, 1, 0) != 0)
									{
										goto IL_1AC;
									}
								}
							}
							flag2 = false;
							continue;
							IL_1AC:
							flag2 = false;
						}
						catch (Exception ex)
						{
							if (NclUtilities.IsFatal(ex))
							{
								throw;
							}
							if (Logging.On)
							{
								Logging.PrintError(Logging.Web, "TimerThread#" + Thread.CurrentThread.ManagedThreadId.ToString(NumberFormatInfo.InvariantInfo) + "::ThreadProc() - Exception:" + ex.ToString());
							}
							Thread.Sleep(1000);
						}
					}
				}
			}
		}

		// Token: 0x060013D9 RID: 5081 RVA: 0x000695C4 File Offset: 0x000677C4
		private static void StopTimerThread()
		{
			Interlocked.Exchange(ref TimerThread.s_ThreadState, 2);
			TimerThread.s_ThreadShutdownEvent.Set();
		}

		// Token: 0x060013DA RID: 5082 RVA: 0x000695DD File Offset: 0x000677DD
		private static bool IsTickBetween(int start, int end, int comparand)
		{
			return start <= comparand == end <= comparand != start <= end;
		}

		// Token: 0x060013DB RID: 5083 RVA: 0x000695FC File Offset: 0x000677FC
		private static void OnDomainUnload(object sender, EventArgs e)
		{
			try
			{
				TimerThread.StopTimerThread();
			}
			catch
			{
			}
		}

		// Token: 0x040015D0 RID: 5584
		private const int c_ThreadIdleTimeoutMilliseconds = 30000;

		// Token: 0x040015D1 RID: 5585
		private const int c_CacheScanPerIterations = 32;

		// Token: 0x040015D2 RID: 5586
		private const int c_TickCountResolution = 15;

		// Token: 0x040015D3 RID: 5587
		private static LinkedList<WeakReference> s_Queues = new LinkedList<WeakReference>();

		// Token: 0x040015D4 RID: 5588
		private static LinkedList<WeakReference> s_NewQueues = new LinkedList<WeakReference>();

		// Token: 0x040015D5 RID: 5589
		private static int s_ThreadState = 0;

		// Token: 0x040015D6 RID: 5590
		private static AutoResetEvent s_ThreadReadyEvent = new AutoResetEvent(false);

		// Token: 0x040015D7 RID: 5591
		private static ManualResetEvent s_ThreadShutdownEvent = new ManualResetEvent(false);

		// Token: 0x040015D8 RID: 5592
		private static WaitHandle[] s_ThreadEvents;

		// Token: 0x040015D9 RID: 5593
		private static int s_CacheScanIteration;

		// Token: 0x040015DA RID: 5594
		private static Hashtable s_QueuesCache = new Hashtable();

		// Token: 0x0200075B RID: 1883
		internal abstract class Queue
		{
			// Token: 0x060041FB RID: 16891 RVA: 0x001119C4 File Offset: 0x0010FBC4
			internal Queue(int durationMilliseconds)
			{
				this.m_DurationMilliseconds = durationMilliseconds;
			}

			// Token: 0x17000F14 RID: 3860
			// (get) Token: 0x060041FC RID: 16892 RVA: 0x001119D3 File Offset: 0x0010FBD3
			internal int Duration
			{
				get
				{
					return this.m_DurationMilliseconds;
				}
			}

			// Token: 0x060041FD RID: 16893 RVA: 0x001119DB File Offset: 0x0010FBDB
			internal TimerThread.Timer CreateTimer()
			{
				return this.CreateTimer(null, null);
			}

			// Token: 0x060041FE RID: 16894
			internal abstract TimerThread.Timer CreateTimer(TimerThread.Callback callback, object context);

			// Token: 0x0400320C RID: 12812
			private readonly int m_DurationMilliseconds;
		}

		// Token: 0x0200075C RID: 1884
		internal abstract class Timer : IDisposable
		{
			// Token: 0x060041FF RID: 16895 RVA: 0x001119E5 File Offset: 0x0010FBE5
			internal Timer(int durationMilliseconds)
			{
				this.m_DurationMilliseconds = durationMilliseconds;
				this.m_StartTimeMilliseconds = Environment.TickCount;
			}

			// Token: 0x17000F15 RID: 3861
			// (get) Token: 0x06004200 RID: 16896 RVA: 0x001119FF File Offset: 0x0010FBFF
			internal int Duration
			{
				get
				{
					return this.m_DurationMilliseconds;
				}
			}

			// Token: 0x17000F16 RID: 3862
			// (get) Token: 0x06004201 RID: 16897 RVA: 0x00111A07 File Offset: 0x0010FC07
			internal int StartTime
			{
				get
				{
					return this.m_StartTimeMilliseconds;
				}
			}

			// Token: 0x17000F17 RID: 3863
			// (get) Token: 0x06004202 RID: 16898 RVA: 0x00111A0F File Offset: 0x0010FC0F
			internal int Expiration
			{
				get
				{
					return this.m_StartTimeMilliseconds + this.m_DurationMilliseconds;
				}
			}

			// Token: 0x17000F18 RID: 3864
			// (get) Token: 0x06004203 RID: 16899 RVA: 0x00111A20 File Offset: 0x0010FC20
			internal int TimeRemaining
			{
				get
				{
					if (this.HasExpired)
					{
						return 0;
					}
					if (this.Duration == -1)
					{
						return -1;
					}
					int tickCount = Environment.TickCount;
					int num = (int)(TimerThread.IsTickBetween(this.StartTime, this.Expiration, tickCount) ? Math.Min((uint)(this.Expiration - tickCount), 2147483647U) : 0U);
					if (num >= 2)
					{
						return num;
					}
					return num + 1;
				}
			}

			// Token: 0x06004204 RID: 16900
			internal abstract bool Cancel();

			// Token: 0x17000F19 RID: 3865
			// (get) Token: 0x06004205 RID: 16901
			internal abstract bool HasExpired { get; }

			// Token: 0x06004206 RID: 16902 RVA: 0x00111A7B File Offset: 0x0010FC7B
			public void Dispose()
			{
				this.Cancel();
			}

			// Token: 0x0400320D RID: 12813
			private readonly int m_StartTimeMilliseconds;

			// Token: 0x0400320E RID: 12814
			private readonly int m_DurationMilliseconds;
		}

		// Token: 0x0200075D RID: 1885
		// (Invoke) Token: 0x06004208 RID: 16904
		internal delegate void Callback(TimerThread.Timer timer, int timeNoticed, object context);

		// Token: 0x0200075E RID: 1886
		private enum TimerThreadState
		{
			// Token: 0x04003210 RID: 12816
			Idle,
			// Token: 0x04003211 RID: 12817
			Running,
			// Token: 0x04003212 RID: 12818
			Stopped
		}

		// Token: 0x0200075F RID: 1887
		private class TimerQueue : TimerThread.Queue
		{
			// Token: 0x0600420B RID: 16907 RVA: 0x00111A84 File Offset: 0x0010FC84
			internal TimerQueue(int durationMilliseconds) : base(durationMilliseconds)
			{
				this.m_Timers = new TimerThread.TimerNode();
				this.m_Timers.Next = this.m_Timers;
				this.m_Timers.Prev = this.m_Timers;
			}

			// Token: 0x0600420C RID: 16908 RVA: 0x00111ABC File Offset: 0x0010FCBC
			internal override TimerThread.Timer CreateTimer(TimerThread.Callback callback, object context)
			{
				TimerThread.TimerNode timerNode = new TimerThread.TimerNode(callback, context, base.Duration, this.m_Timers);
				bool flag = false;
				TimerThread.TimerNode timers = this.m_Timers;
				lock (timers)
				{
					if (this.m_Timers.Next == this.m_Timers)
					{
						if (this.m_ThisHandle == IntPtr.Zero)
						{
							this.m_ThisHandle = (IntPtr)GCHandle.Alloc(this);
						}
						flag = true;
					}
					timerNode.Next = this.m_Timers;
					timerNode.Prev = this.m_Timers.Prev;
					this.m_Timers.Prev.Next = timerNode;
					this.m_Timers.Prev = timerNode;
				}
				if (flag)
				{
					TimerThread.Prod();
				}
				return timerNode;
			}

			// Token: 0x0600420D RID: 16909 RVA: 0x00111B88 File Offset: 0x0010FD88
			internal bool Fire(out int nextExpiration)
			{
				TimerThread.TimerNode next;
				do
				{
					next = this.m_Timers.Next;
					if (next == this.m_Timers)
					{
						TimerThread.TimerNode timers = this.m_Timers;
						lock (timers)
						{
							next = this.m_Timers.Next;
							if (next == this.m_Timers)
							{
								if (this.m_ThisHandle != IntPtr.Zero)
								{
									((GCHandle)this.m_ThisHandle).Free();
									this.m_ThisHandle = IntPtr.Zero;
								}
								nextExpiration = 0;
								return false;
							}
						}
					}
				}
				while (next.Fire());
				nextExpiration = next.Expiration;
				return true;
			}

			// Token: 0x04003213 RID: 12819
			private IntPtr m_ThisHandle;

			// Token: 0x04003214 RID: 12820
			private readonly TimerThread.TimerNode m_Timers;
		}

		// Token: 0x02000760 RID: 1888
		private class InfiniteTimerQueue : TimerThread.Queue
		{
			// Token: 0x0600420E RID: 16910 RVA: 0x00111C3C File Offset: 0x0010FE3C
			internal InfiniteTimerQueue() : base(-1)
			{
			}

			// Token: 0x0600420F RID: 16911 RVA: 0x00111C45 File Offset: 0x0010FE45
			internal override TimerThread.Timer CreateTimer(TimerThread.Callback callback, object context)
			{
				return new TimerThread.InfiniteTimer();
			}
		}

		// Token: 0x02000761 RID: 1889
		private class TimerNode : TimerThread.Timer
		{
			// Token: 0x06004210 RID: 16912 RVA: 0x00111C4C File Offset: 0x0010FE4C
			internal TimerNode(TimerThread.Callback callback, object context, int durationMilliseconds, object queueLock) : base(durationMilliseconds)
			{
				if (callback != null)
				{
					this.m_Callback = callback;
					this.m_Context = context;
				}
				this.m_TimerState = TimerThread.TimerNode.TimerState.Ready;
				this.m_QueueLock = queueLock;
			}

			// Token: 0x06004211 RID: 16913 RVA: 0x00111C75 File Offset: 0x0010FE75
			internal TimerNode() : base(0)
			{
				this.m_TimerState = TimerThread.TimerNode.TimerState.Sentinel;
			}

			// Token: 0x17000F1A RID: 3866
			// (get) Token: 0x06004212 RID: 16914 RVA: 0x00111C85 File Offset: 0x0010FE85
			internal override bool HasExpired
			{
				get
				{
					return this.m_TimerState == TimerThread.TimerNode.TimerState.Fired;
				}
			}

			// Token: 0x17000F1B RID: 3867
			// (get) Token: 0x06004213 RID: 16915 RVA: 0x00111C90 File Offset: 0x0010FE90
			// (set) Token: 0x06004214 RID: 16916 RVA: 0x00111C98 File Offset: 0x0010FE98
			internal TimerThread.TimerNode Next
			{
				get
				{
					return this.next;
				}
				set
				{
					this.next = value;
				}
			}

			// Token: 0x17000F1C RID: 3868
			// (get) Token: 0x06004215 RID: 16917 RVA: 0x00111CA1 File Offset: 0x0010FEA1
			// (set) Token: 0x06004216 RID: 16918 RVA: 0x00111CA9 File Offset: 0x0010FEA9
			internal TimerThread.TimerNode Prev
			{
				get
				{
					return this.prev;
				}
				set
				{
					this.prev = value;
				}
			}

			// Token: 0x06004217 RID: 16919 RVA: 0x00111CB4 File Offset: 0x0010FEB4
			internal override bool Cancel()
			{
				if (this.m_TimerState == TimerThread.TimerNode.TimerState.Ready)
				{
					object queueLock = this.m_QueueLock;
					lock (queueLock)
					{
						if (this.m_TimerState == TimerThread.TimerNode.TimerState.Ready)
						{
							this.Next.Prev = this.Prev;
							this.Prev.Next = this.Next;
							this.Next = null;
							this.Prev = null;
							this.m_Callback = null;
							this.m_Context = null;
							this.m_TimerState = TimerThread.TimerNode.TimerState.Cancelled;
							return true;
						}
					}
					return false;
				}
				return false;
			}

			// Token: 0x06004218 RID: 16920 RVA: 0x00111D4C File Offset: 0x0010FF4C
			internal bool Fire()
			{
				if (this.m_TimerState != TimerThread.TimerNode.TimerState.Ready)
				{
					return true;
				}
				int tickCount = Environment.TickCount;
				if (TimerThread.IsTickBetween(base.StartTime, base.Expiration, tickCount))
				{
					return false;
				}
				bool flag = false;
				object queueLock = this.m_QueueLock;
				lock (queueLock)
				{
					if (this.m_TimerState == TimerThread.TimerNode.TimerState.Ready)
					{
						this.m_TimerState = TimerThread.TimerNode.TimerState.Fired;
						this.Next.Prev = this.Prev;
						this.Prev.Next = this.Next;
						this.Next = null;
						this.Prev = null;
						flag = (this.m_Callback != null);
					}
				}
				if (flag)
				{
					try
					{
						TimerThread.Callback callback = this.m_Callback;
						object context = this.m_Context;
						this.m_Callback = null;
						this.m_Context = null;
						callback(this, tickCount, context);
					}
					catch (Exception ex)
					{
						if (NclUtilities.IsFatal(ex))
						{
							throw;
						}
						if (Logging.On)
						{
							Logging.PrintError(Logging.Web, "TimerThreadTimer#" + base.StartTime.ToString(NumberFormatInfo.InvariantInfo) + "::Fire() - " + SR.GetString("net_log_exception_in_callback", new object[]
							{
								ex
							}));
						}
					}
				}
				return true;
			}

			// Token: 0x04003215 RID: 12821
			private TimerThread.TimerNode.TimerState m_TimerState;

			// Token: 0x04003216 RID: 12822
			private TimerThread.Callback m_Callback;

			// Token: 0x04003217 RID: 12823
			private object m_Context;

			// Token: 0x04003218 RID: 12824
			private object m_QueueLock;

			// Token: 0x04003219 RID: 12825
			private TimerThread.TimerNode next;

			// Token: 0x0400321A RID: 12826
			private TimerThread.TimerNode prev;

			// Token: 0x02000914 RID: 2324
			private enum TimerState
			{
				// Token: 0x04003D5B RID: 15707
				Ready,
				// Token: 0x04003D5C RID: 15708
				Fired,
				// Token: 0x04003D5D RID: 15709
				Cancelled,
				// Token: 0x04003D5E RID: 15710
				Sentinel
			}
		}

		// Token: 0x02000762 RID: 1890
		private class InfiniteTimer : TimerThread.Timer
		{
			// Token: 0x06004219 RID: 16921 RVA: 0x00111E90 File Offset: 0x00110090
			internal InfiniteTimer() : base(-1)
			{
			}

			// Token: 0x17000F1D RID: 3869
			// (get) Token: 0x0600421A RID: 16922 RVA: 0x00111E99 File Offset: 0x00110099
			internal override bool HasExpired
			{
				get
				{
					return false;
				}
			}

			// Token: 0x0600421B RID: 16923 RVA: 0x00111E9C File Offset: 0x0011009C
			internal override bool Cancel()
			{
				return Interlocked.Exchange(ref this.cancelled, 1) == 0;
			}

			// Token: 0x0400321B RID: 12827
			private int cancelled;
		}
	}
}
