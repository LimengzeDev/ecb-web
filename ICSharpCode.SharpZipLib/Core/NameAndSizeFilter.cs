using System;
using System.IO;

namespace ICSharpCode.SharpZipLib.Core
{
	// Token: 0x0200001C RID: 28
	[Obsolete("Use ExtendedPathFilter instead")]
	public class NameAndSizeFilter : PathFilter
	{
		// Token: 0x060000D0 RID: 208 RVA: 0x00007A9C File Offset: 0x00006A9C
		public NameAndSizeFilter(string filter, long minSize, long maxSize) : base(filter)
		{
			this.MinSize = minSize;
			this.MaxSize = maxSize;
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00007AD0 File Offset: 0x00006AD0
		public override bool IsMatch(string name)
		{
			bool flag = base.IsMatch(name);
			if (flag)
			{
				FileInfo fileInfo = new FileInfo(name);
				long length = fileInfo.Length;
				flag = (this.MinSize <= length && this.MaxSize >= length);
			}
			return flag;
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x00007B10 File Offset: 0x00006B10
		// (set) Token: 0x060000D3 RID: 211 RVA: 0x00007B24 File Offset: 0x00006B24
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

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x00007B54 File Offset: 0x00006B54
		// (set) Token: 0x060000D5 RID: 213 RVA: 0x00007B68 File Offset: 0x00006B68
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

		// Token: 0x04000087 RID: 135
		private long minSize_;

		// Token: 0x04000088 RID: 136
		private long maxSize_ = long.MaxValue;
	}
}
