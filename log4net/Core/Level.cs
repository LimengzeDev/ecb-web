using System;

namespace log4net.Core
{
	// Token: 0x02000062 RID: 98
	[Serializable]
	public sealed class Level : IComparable
	{
		// Token: 0x06000305 RID: 773 RVA: 0x0000DCD0 File Offset: 0x0000CCD0
		public Level(int level, string levelName, string displayName)
		{
			if (levelName == null)
			{
				throw new ArgumentNullException("levelName");
			}
			if (displayName == null)
			{
				throw new ArgumentNullException("displayName");
			}
			this.m_levelValue = level;
			this.m_levelName = string.Intern(levelName);
			this.m_levelDisplayName = displayName;
		}

		// Token: 0x06000306 RID: 774 RVA: 0x0000DD2E File Offset: 0x0000CD2E
		public Level(int level, string levelName) : this(level, levelName, levelName)
		{
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000307 RID: 775 RVA: 0x0000DD3C File Offset: 0x0000CD3C
		public string Name
		{
			get
			{
				return this.m_levelName;
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000308 RID: 776 RVA: 0x0000DD54 File Offset: 0x0000CD54
		public int Value
		{
			get
			{
				return this.m_levelValue;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000309 RID: 777 RVA: 0x0000DD6C File Offset: 0x0000CD6C
		public string DisplayName
		{
			get
			{
				return this.m_levelDisplayName;
			}
		}

		// Token: 0x0600030A RID: 778 RVA: 0x0000DD84 File Offset: 0x0000CD84
		public override string ToString()
		{
			return this.m_levelName;
		}

		// Token: 0x0600030B RID: 779 RVA: 0x0000DD9C File Offset: 0x0000CD9C
		public override bool Equals(object o)
		{
			Level level = o as Level;
			bool result;
			if (level != null)
			{
				result = (this.m_levelValue == level.m_levelValue);
			}
			else
			{
				result = base.Equals(o);
			}
			return result;
		}

		// Token: 0x0600030C RID: 780 RVA: 0x0000DDE0 File Offset: 0x0000CDE0
		public override int GetHashCode()
		{
			return this.m_levelValue;
		}

		// Token: 0x0600030D RID: 781 RVA: 0x0000DDF8 File Offset: 0x0000CDF8
		public int CompareTo(object r)
		{
			Level level = r as Level;
			if (level != null)
			{
				return Level.Compare(this, level);
			}
			throw new ArgumentException("Parameter: r, Value: [" + r + "] is not an instance of Level");
		}

		// Token: 0x0600030E RID: 782 RVA: 0x0000DE40 File Offset: 0x0000CE40
		public static bool operator >(Level l, Level r)
		{
			return l.m_levelValue > r.m_levelValue;
		}

		// Token: 0x0600030F RID: 783 RVA: 0x0000DE60 File Offset: 0x0000CE60
		public static bool operator <(Level l, Level r)
		{
			return l.m_levelValue < r.m_levelValue;
		}

		// Token: 0x06000310 RID: 784 RVA: 0x0000DE80 File Offset: 0x0000CE80
		public static bool operator >=(Level l, Level r)
		{
			return l.m_levelValue >= r.m_levelValue;
		}

		// Token: 0x06000311 RID: 785 RVA: 0x0000DEA4 File Offset: 0x0000CEA4
		public static bool operator <=(Level l, Level r)
		{
			return l.m_levelValue <= r.m_levelValue;
		}

		// Token: 0x06000312 RID: 786 RVA: 0x0000DEC8 File Offset: 0x0000CEC8
		public static bool operator ==(Level l, Level r)
		{
			bool result;
			if (l != null && r != null)
			{
				result = (l.m_levelValue == r.m_levelValue);
			}
			else
			{
				result = (l == r);
			}
			return result;
		}

		// Token: 0x06000313 RID: 787 RVA: 0x0000DF00 File Offset: 0x0000CF00
		public static bool operator !=(Level l, Level r)
		{
			return !(l == r);
		}

		// Token: 0x06000314 RID: 788 RVA: 0x0000DF1C File Offset: 0x0000CF1C
		public static int Compare(Level l, Level r)
		{
			int result;
			if (l == r)
			{
				result = 0;
			}
			else if (l == null && r == null)
			{
				result = 0;
			}
			else if (l == null)
			{
				result = -1;
			}
			else if (r == null)
			{
				result = 1;
			}
			else
			{
				result = l.m_levelValue.CompareTo(r.m_levelValue);
			}
			return result;
		}

		// Token: 0x0400016D RID: 365
		public static readonly Level Off = new Level(int.MaxValue, "OFF");

		// Token: 0x0400016E RID: 366
		public static readonly Level Log4Net_Debug = new Level(120000, "log4net:DEBUG");

		// Token: 0x0400016F RID: 367
		public static readonly Level Emergency = new Level(120000, "EMERGENCY");

		// Token: 0x04000170 RID: 368
		public static readonly Level Fatal = new Level(110000, "FATAL");

		// Token: 0x04000171 RID: 369
		public static readonly Level Alert = new Level(100000, "ALERT");

		// Token: 0x04000172 RID: 370
		public static readonly Level Critical = new Level(90000, "CRITICAL");

		// Token: 0x04000173 RID: 371
		public static readonly Level Severe = new Level(80000, "SEVERE");

		// Token: 0x04000174 RID: 372
		public static readonly Level Error = new Level(70000, "ERROR");

		// Token: 0x04000175 RID: 373
		public static readonly Level Warn = new Level(60000, "WARN");

		// Token: 0x04000176 RID: 374
		public static readonly Level Notice = new Level(50000, "NOTICE");

		// Token: 0x04000177 RID: 375
		public static readonly Level Info = new Level(40000, "INFO");

		// Token: 0x04000178 RID: 376
		public static readonly Level Debug = new Level(30000, "DEBUG");

		// Token: 0x04000179 RID: 377
		public static readonly Level Fine = new Level(30000, "FINE");

		// Token: 0x0400017A RID: 378
		public static readonly Level Trace = new Level(20000, "TRACE");

		// Token: 0x0400017B RID: 379
		public static readonly Level Finer = new Level(20000, "FINER");

		// Token: 0x0400017C RID: 380
		public static readonly Level Verbose = new Level(10000, "VERBOSE");

		// Token: 0x0400017D RID: 381
		public static readonly Level Finest = new Level(10000, "FINEST");

		// Token: 0x0400017E RID: 382
		public static readonly Level All = new Level(int.MinValue, "ALL");

		// Token: 0x0400017F RID: 383
		private readonly int m_levelValue;

		// Token: 0x04000180 RID: 384
		private readonly string m_levelName;

		// Token: 0x04000181 RID: 385
		private readonly string m_levelDisplayName;
	}
}
