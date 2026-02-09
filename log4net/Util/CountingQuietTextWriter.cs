using System;
using System.IO;
using log4net.Core;

namespace log4net.Util
{
	// Token: 0x020000E3 RID: 227
	public class CountingQuietTextWriter : QuietTextWriter
	{
		// Token: 0x060006B1 RID: 1713 RVA: 0x0001AB1D File Offset: 0x00019B1D
		public CountingQuietTextWriter(TextWriter writer, IErrorHandler errorHandler) : base(writer, errorHandler)
		{
			this.m_countBytes = 0L;
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x0001AB34 File Offset: 0x00019B34
		public override void Write(char value)
		{
			try
			{
				base.Write(value);
				this.m_countBytes += (long)this.Encoding.GetByteCount(new char[]
				{
					value
				});
			}
			catch (Exception e)
			{
				base.ErrorHandler.Error("Failed to write [" + value + "].", e, ErrorCode.WriteFailure);
			}
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x0001ABAC File Offset: 0x00019BAC
		public override void Write(char[] buffer, int index, int count)
		{
			if (count > 0)
			{
				try
				{
					base.Write(buffer, index, count);
					this.m_countBytes += (long)this.Encoding.GetByteCount(buffer, index, count);
				}
				catch (Exception e)
				{
					base.ErrorHandler.Error("Failed to write buffer.", e, ErrorCode.WriteFailure);
				}
			}
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x0001AC1C File Offset: 0x00019C1C
		public override void Write(string str)
		{
			if (str != null && str.Length > 0)
			{
				try
				{
					base.Write(str);
					this.m_countBytes += (long)this.Encoding.GetByteCount(str);
				}
				catch (Exception e)
				{
					base.ErrorHandler.Error("Failed to write [" + str + "].", e, ErrorCode.WriteFailure);
				}
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060006B5 RID: 1717 RVA: 0x0001ACA0 File Offset: 0x00019CA0
		// (set) Token: 0x060006B6 RID: 1718 RVA: 0x0001ACB8 File Offset: 0x00019CB8
		public long Count
		{
			get
			{
				return this.m_countBytes;
			}
			set
			{
				this.m_countBytes = value;
			}
		}

		// Token: 0x04000298 RID: 664
		private long m_countBytes;
	}
}
