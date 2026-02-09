using System;
using log4net.Core;

namespace log4net.Util
{
	// Token: 0x020000E4 RID: 228
	public class CyclicBuffer
	{
		// Token: 0x060006B7 RID: 1719 RVA: 0x0001ACC4 File Offset: 0x00019CC4
		public CyclicBuffer(int maxSize)
		{
			if (maxSize < 1)
			{
				throw SystemInfo.CreateArgumentOutOfRangeException("maxSize", maxSize, "Parameter: maxSize, Value: [" + maxSize + "] out of range. Non zero positive integer required");
			}
			this.m_maxSize = maxSize;
			this.m_events = new LoggingEvent[maxSize];
			this.m_first = 0;
			this.m_last = 0;
			this.m_numElems = 0;
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x0001AD34 File Offset: 0x00019D34
		public LoggingEvent Append(LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			LoggingEvent result;
			lock (this)
			{
				LoggingEvent loggingEvent2 = this.m_events[this.m_last];
				this.m_events[this.m_last] = loggingEvent;
				if (++this.m_last == this.m_maxSize)
				{
					this.m_last = 0;
				}
				if (this.m_numElems < this.m_maxSize)
				{
					this.m_numElems++;
				}
				else if (++this.m_first == this.m_maxSize)
				{
					this.m_first = 0;
				}
				if (this.m_numElems < this.m_maxSize)
				{
					result = null;
				}
				else
				{
					result = loggingEvent2;
				}
			}
			return result;
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x0001AE44 File Offset: 0x00019E44
		public LoggingEvent PopOldest()
		{
			LoggingEvent result;
			lock (this)
			{
				LoggingEvent loggingEvent = null;
				if (this.m_numElems > 0)
				{
					this.m_numElems--;
					loggingEvent = this.m_events[this.m_first];
					this.m_events[this.m_first] = null;
					if (++this.m_first == this.m_maxSize)
					{
						this.m_first = 0;
					}
				}
				result = loggingEvent;
			}
			return result;
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x0001AEF8 File Offset: 0x00019EF8
		public LoggingEvent[] PopAll()
		{
			LoggingEvent[] result;
			lock (this)
			{
				LoggingEvent[] array = new LoggingEvent[this.m_numElems];
				if (this.m_numElems > 0)
				{
					if (this.m_first < this.m_last)
					{
						Array.Copy(this.m_events, this.m_first, array, 0, this.m_numElems);
					}
					else
					{
						Array.Copy(this.m_events, this.m_first, array, 0, this.m_maxSize - this.m_first);
						Array.Copy(this.m_events, 0, array, this.m_maxSize - this.m_first, this.m_last);
					}
				}
				this.Clear();
				result = array;
			}
			return result;
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x0001AFDC File Offset: 0x00019FDC
		public void Clear()
		{
			lock (this)
			{
				Array.Clear(this.m_events, 0, this.m_events.Length);
				this.m_first = 0;
				this.m_last = 0;
				this.m_numElems = 0;
			}
		}

		// Token: 0x17000169 RID: 361
		public LoggingEvent this[int i]
		{
			get
			{
				LoggingEvent result;
				lock (this)
				{
					if (i < 0 || i >= this.m_numElems)
					{
						result = null;
					}
					else
					{
						result = this.m_events[(this.m_first + i) % this.m_maxSize];
					}
				}
				return result;
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060006BD RID: 1725 RVA: 0x0001B0BC File Offset: 0x0001A0BC
		public int MaxSize
		{
			get
			{
				int maxSize;
				lock (this)
				{
					maxSize = this.m_maxSize;
				}
				return maxSize;
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060006BE RID: 1726 RVA: 0x0001B104 File Offset: 0x0001A104
		public int Length
		{
			get
			{
				int numElems;
				lock (this)
				{
					numElems = this.m_numElems;
				}
				return numElems;
			}
		}

		// Token: 0x04000299 RID: 665
		private LoggingEvent[] m_events;

		// Token: 0x0400029A RID: 666
		private int m_first;

		// Token: 0x0400029B RID: 667
		private int m_last;

		// Token: 0x0400029C RID: 668
		private int m_numElems;

		// Token: 0x0400029D RID: 669
		private int m_maxSize;
	}
}
