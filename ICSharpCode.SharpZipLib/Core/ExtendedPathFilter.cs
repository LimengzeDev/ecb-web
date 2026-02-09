using System;
using System.IO;

namespace ICSharpCode.SharpZipLib.Core
{
	// Token: 0x0200001B RID: 27
	public class ExtendedPathFilter : PathFilter
	{
		// Token: 0x060000C4 RID: 196 RVA: 0x00007838 File Offset: 0x00006838
		public ExtendedPathFilter(string filter, long minSize, long maxSize) : base(filter)
		{
			this.MinSize = minSize;
			this.MaxSize = maxSize;
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00007880 File Offset: 0x00006880
		public ExtendedPathFilter(string filter, DateTime minDate, DateTime maxDate) : base(filter)
		{
			this.MinDate = minDate;
			this.MaxDate = maxDate;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x000078C8 File Offset: 0x000068C8
		public ExtendedPathFilter(string filter, long minSize, long maxSize, DateTime minDate, DateTime maxDate) : base(filter)
		{
			this.MinSize = minSize;
			this.MaxSize = maxSize;
			this.MinDate = minDate;
			this.MaxDate = maxDate;
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00007920 File Offset: 0x00006920
		public override bool IsMatch(string name)
		{
			bool flag = base.IsMatch(name);
			if (flag)
			{
				FileInfo fileInfo = new FileInfo(name);
				flag = (this.MinSize <= fileInfo.Length && this.MaxSize >= fileInfo.Length && this.MinDate <= fileInfo.LastWriteTime && this.MaxDate >= fileInfo.LastWriteTime);
			}
			return flag;
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00007984 File Offset: 0x00006984
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x00007998 File Offset: 0x00006998
		public long MinSize
		{
			get
			{
				return this.minSize_;
			}
			set
			{
				if (value < 0L || this.maxSize_ < value)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.minSize_ = value;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000CA RID: 202 RVA: 0x000079C8 File Offset: 0x000069C8
		// (set) Token: 0x060000CB RID: 203 RVA: 0x000079DC File Offset: 0x000069DC
		public long MaxSize
		{
			get
			{
				return this.maxSize_;
			}
			set
			{
				if (value < 0L || this.minSize_ > value)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.maxSize_ = value;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00007A0C File Offset: 0x00006A0C
		// (set) Token: 0x060000CD RID: 205 RVA: 0x00007A20 File Offset: 0x00006A20
		public DateTime MinDate
		{
			get
			{
				return this.minDate_;
			}
			set
			{
				if (value > this.maxDate_)
				{
					throw new ArgumentOutOfRangeException("value", "Exceeds MaxDate");
				}
				this.minDate_ = value;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000CE RID: 206 RVA: 0x00007A54 File Offset: 0x00006A54
		// (set) Token: 0x060000CF RID: 207 RVA: 0x00007A68 File Offset: 0x00006A68
		public DateTime MaxDate
		{
			get
			{
				return this.maxDate_;
			}
			set
			{
				if (this.minDate_ > value)
				{
					throw new ArgumentOutOfRangeException("value", "Exceeds MinDate");
				}
				this.maxDate_ = value;
			}
		}

		// Token: 0x04000083 RID: 131
		private long minSize_;

		// Token: 0x04000084 RID: 132
		private long maxSize_ = long.MaxValue;

		// Token: 0x04000085 RID: 133
		private DateTime minDate_ = DateTime.MinValue;

		// Token: 0x04000086 RID: 134
		private DateTime maxDate_ = DateTime.MaxValue;
	}
}
