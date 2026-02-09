using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;

namespace System.Net
{
	// Token: 0x02000054 RID: 84
	internal static class TimerThread
	{
		// Token: 0x0600046B RID: 1131 RVA: 0x0001199C File Offset: 0x0000FB9C
		static TimerThread()
		{
			TimerThread.s_ThreadEvents = new WaitHandle[]
			{
				TimerThread.s_ThreadShutdownEvent,
				TimerThread.s_ThreadReadyEvent
			};
			AppDomain.CurrentDomain.DomainUnload += TimerThread.OnDomainUnload;
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x00011A18 File Offset: 0x0000FC18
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
			TimerThread.TimerQueue timerQueue;
			lock (TimerThread.s_NewQueues)
			{
				timerQueue = new TimerThread.TimerQueue(durationMilliseconds);
				WeakReference value = new WeakReference(timerQueue);
				TimerThread.s_NewQueues.AddLast(value);
			}
			return timerQueue;
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x00011A88 File Offset: 0x0000FC88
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
				lock (TimerThread.s_NewQueues)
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

		// Token: 0x0600046E RID: 1134 RVA: 0x00011C2C File Offset: 0x0000FE2C
		private static void Prod()
		{
			TimerThread.s_ThreadReadyEvent.Set();
			if (Interlocked.CompareExchange(ref TimerThread.s_ThreadState, 1, 0) == 0)
			{
				new Thread(new ThreadStart(TimerThread.ThreadProc)).Start();
			}
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x00011C6C File Offset: 0x0000FE6C
		private static void ThreadProc()
		{
			Thread.CurrentThread.IsBackground = true;
			lock (TimerThread.s_Queues)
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
									lock (TimerThread.s_NewQueues)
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
										goto IL_1A5;
									}
								}
							}
							flag2 = false;
							continue;
							IL_1A5:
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

		// Token: 0x06000470 RID: 1136 RVA: 0x00011EDC File Offset: 0x000100DC
		private static void StopTimerThread()
		{
			Interlocked.Exchange(ref TimerThread.s_ThreadState, 2);
			TimerThread.s_ThreadShutdownEvent.Set();
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x00011EF5 File Offset: 0x000100F5
		private static bool IsTickBetween(int start, int end, int comparand)
		{
			return start <= comparand == end <= comparand != start <= end;
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x00011F14 File Offset: 0x00010114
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

		// Token: 0x040001A4 RID: 420
		private const int c_ThreadIdleTimeoutMilliseconds = 30000;

		// Token: 0x040001A5 RID: 421
		private const int c_CacheScanPerIterations = 32;

		// Token: 0x040001A6 RID: 422
		private const int c_TickCountResolution = 15;

		// Token: 0x040001A7 RID: 423
		private static LinkedList<WeakReference> s_Queues = new LinkedList<WeakReference>();

		// Token: 0x040001A8 RID: 424
		private static LinkedList<WeakReference> s_NewQueues = new LinkedList<WeakReference>();

		// Token: 0x040001A9 RID: 425
		private static int s_ThreadState = 0;

		// Token: 0x040001AA RID: 426
		private static AutoResetEvent s_ThreadReadyEvent = new AutoResetEvent(false);

		// Token: 0x040001AB RID: 427
		private static ManualResetEvent s_ThreadShutdownEvent = new ManualResetEvent(false);

		// Token: 0x040001AC RID: 428
		private static WaitHandle[] s_ThreadEvents;

		// Token: 0x040001AD RID: 429
		private static int s_CacheScanIteration;

		// Token: 0x040001AE RID: 430
		private static Hashtable s_QueuesCache = new Hashtable();

		// Token: 0x02000055 RID: 85
		internal abstract class Queue
		{
			// Token: 0x06000473 RID: 1139 RVA: 0x00011F3C File Offset: 0x0001013C
			internal Queue(int durationMilliseconds)
			{
				this.m_DurationMilliseconds = durationMilliseconds;
			}

			// Token: 0x17000115 RID: 277
			// (get) Token: 0x06000474 RID: 1140 RVA: 0x00011F4B File Offset: 0x0001014B
			internal int Duration
			{
				get
				{
					return this.m_DurationMilliseconds;
				}
			}

			// Token: 0x06000475 RID: 1141 RVA: 0x00011F53 File Offset: 0x00010153
			internal TimerThread.Timer CreateTimer()
			{
				return this.CreateTimer(null, null);
			}

			// Token: 0x06000476 RID: 1142
			internal abstract TimerThread.Timer CreateTimer(TimerThread.Callback callback, object context);

			// Token: 0x040001AF RID: 431
			private readonly int m_DurationMilliseconds;
		}

		// Token: 0x02000056 RID: 86
		internal abstract class Timer : IDisposable
		{
			// Token: 0x06000477 RID: 1143 RVA: 0x00011F5D File Offset: 0x0001015D
			internal Timer(int durationMilliseconds)
			{
				this.m_DurationMilliseconds = durationMilliseconds;
				this.m_StartTimeMilliseconds = Environment.TickCount;
			}

			// Token: 0x17000116 RID: 278
			// (get) Token: 0x06000478 RID: 1144 RVA: 0x00011F77 File Offset: 0x00010177
			internal int Duration
			{
				get
				{
					return this.m_DurationMilliseconds;
				}
			}

			// Token: 0x17000117 RID: 279
			// (get) Token: 0x06000479 RID: 1145 RVA: 0x00011F7F File Offset: 0x0001017F
			internal int StartTime
			{
				get
				{
					return this.m_StartTimeMilliseconds;
				}
			}

			// Token: 0x17000118 RID: 280
			// (get) Token: 0x0600047A RID: 1146 RVA: 0x00011F87 File Offset: 0x00010187
			internal int Expiration
			{
				get
				{
					return this.m_StartTimeMilliseconds + this.m_DurationMilliseconds;
				}
			}

			// Token: 0x17000119 RID: 281
			// (get) Token: 0x0600047B RID: 1147 RVA: 0x00011F98 File Offset: 0x00010198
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

			// Token: 0x0600047C RID: 1148
			internal abstract bool Cancel();

			// Token: 0x1700011A RID: 282
			// (get) Token: 0x0600047D RID: 1149
			internal abstract bool HasExpired { get; }

			// Token: 0x0600047E RID: 1150 RVA: 0x00011FF3 File Offset: 0x000101F3
			public void Dispose()
			{
				this.Cancel();
			}

			// Token: 0x040001B0 RID: 432
			private readonly int m_StartTimeMilliseconds;

			// Token: 0x040001B1 RID: 433
			private readonly int m_DurationMilliseconds;
		}

		// Token: 0x02000057 RID: 87
		// (Invoke) Token: 0x06000480 RID: 1152
		internal delegate void Callback(TimerThread.Timer timer, int timeNoticed, object context);

		// Token: 0x02000058 RID: 88
		private enum TimerThreadState
		{
			// Token: 0x040001B3 RID: 435
			Idle,
			// Token: 0x040001B4 RID: 436
			Running,
			// Token: 0x040001B5 RID: 437
			Stopped
		}

		// Token: 0x02000059 RID: 89
		private class TimerQueue : TimerThread.Queue
		{
			// Token: 0x06000483 RID: 1155 RVA: 0x00011FFC File Offset: 0x000101FC
			internal TimerQueue(int durationMilliseconds) : base(durationMilliseconds)
			{
				this.m_Timers = new TimerThread.TimerNode();
				this.m_Timers.Next = this.m_Timers;
				this.m_Timers.Prev = this.m_Timers;
			}

			// Token: 0x06000484 RID: 1156 RVA: 0x00012034 File Offset: 0x00010234
			internal override TimerThread.Timer CreateTimer(TimerThread.Callback callback, object context)
			{
				TimerThread.TimerNode timerNode = new TimerThread.TimerNode(callback, context, base.Duration, this.m_Timers);
				bool flag = false;
				lock (this.m_Timers)
				{
					if (this.m_Timers.Next == this.m_Timers)
					{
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

			// Token: 0x06000485 RID: 1157 RVA: 0x000120DC File Offset: 0x000102DC
			internal bool Fire(out int nextExpiration)
			{
				TimerThread.TimerNode next;
				do
				{
					next = this.m_Timers.Next;
					if (next == this.m_Timers)
					{
						lock (this.m_Timers)
						{
							next = this.m_Timers.Next;
							if (next == this.m_Timers)
							{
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

			// Token: 0x040001B6 RID: 438
			private readonly TimerThread.TimerNode m_Timers;
		}

		// Token: 0x0200005A RID: 90
		private class InfiniteTimerQueue : TimerThread.Queue
		{
			// Token: 0x06000486 RID: 1158 RVA: 0x0001215C File Offset: 0x0001035C
			internal InfiniteTimerQueue() : base(-1)
			{
			}

			// Token: 0x06000487 RID: 1159 RVA: 0x00012165 File Offset: 0x00010365
			internal override TimerThread.Timer CreateTimer(TimerThread.Callback callback, object context)
			{
				return new TimerThread.InfiniteTimer();
			}
		}

		// Token: 0x0200005B RID: 91
		private class TimerNode : TimerThread.Timer
		{
			// Token: 0x06000488 RID: 1160 RVA: 0x0001216C File Offset: 0x0001036C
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

			// Token: 0x06000489 RID: 1161 RVA: 0x00012195 File Offset: 0x00010395
			internal TimerNode() : base(0)
			{
				this.m_TimerState = TimerThread.TimerNode.TimerState.Sentinel;
			}

			// Token: 0x1700011B RID: 283
			// (get) Token: 0x0600048A RID: 1162 RVA: 0x000121A5 File Offset: 0x000103A5
			internal override bool HasExpired
			{
				get
				{
					return this.m_TimerState == TimerThread.TimerNode.TimerState.Fired;
				}
			}

			// Token: 0x1700011C RID: 284
			// (get) Token: 0x0600048B RID: 1163 RVA: 0x000121B0 File Offset: 0x000103B0
			// (set) Token: 0x0600048C RID: 1164 RVA: 0x000121B8 File Offset: 0x000103B8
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

			// Token: 0x1700011D RID: 285
			// (get) Token: 0x0600048D RID: 1165 RVA: 0x000121C1 File Offset: 0x000103C1
			// (set) Token: 0x0600048E RID: 1166 RVA: 0x000121C9 File Offset: 0x000103C9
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

			// Token: 0x0600048F RID: 1167 RVA: 0x000121D4 File Offset: 0x000103D4
			internal override bool Cancel()
			{
				if (this.m_TimerState == TimerThread.TimerNode.TimerState.Ready)
				{
					lock (this.m_QueueLock)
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

			// Token: 0x06000490 RID: 1168 RVA: 0x0001226C File Offset: 0x0001046C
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
				lock (this.m_QueueLock)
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
							Logging.PrintError(Logging.Web, string.Concat(new object[]
							{
								"TimerThreadTimer#",
								base.StartTime.ToString(NumberFormatInfo.InvariantInfo),
								"::Fire() - ",
								ex
							}));
						}
					}
				}
				return true;
			}

			// Token: 0x040001B7 RID: 439
			private TimerThread.TimerNode.TimerState m_TimerState;

			// Token: 0x040001B8 RID: 440
			private TimerThread.Callback m_Callback;

			// Token: 0x040001B9 RID: 441
			private object m_Context;

			// Token: 0x040001BA RID: 442
			private object m_QueueLock;

			// Token: 0x040001BB RID: 443
			private TimerThread.TimerNode next;

			// Token: 0x040001BC RID: 444
			private TimerThread.TimerNode prev;

			// Token: 0x0200005C RID: 92
			private enum TimerState
			{
				// Token: 0x040001BE RID: 446
				Ready,
				// Token: 0x040001BF RID: 447
				Fired,
				// Token: 0x040001C0 RID: 448
				Cancelled,
				// Token: 0x040001C1 RID: 449
				Sentinel
			}
		}

		// Token: 0x0200005D RID: 93
		private class InfiniteTimer : TimerThread.Timer
		{
			// Token: 0x06000491 RID: 1169 RVA: 0x000123B8 File Offset: 0x000105B8
			internal InfiniteTimer() : base(-1)
			{
			}

			// Token: 0x1700011E RID: 286
			// (get) Token: 0x06000492 RID: 1170 RVA: 0x000123C1 File Offset: 0x000105C1
			internal override bool HasExpired
			{
				get
				{
					return false;
				}
			}

			// Token: 0x06000493 RID: 1171 RVA: 0x000123C4 File Offset: 0x000105C4
			internal override bool Cancel()
			{
				return Interlocked.Exchange(ref this.cancelled, 1) == 0;
			}

			// Token: 0x040001C2 RID: 450
			private int cancelled;
		}
	}
}
