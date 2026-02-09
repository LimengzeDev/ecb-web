using System;
using System.IO;
using log4net.Core;

namespace log4net.Util
{
	// Token: 0x020000E2 RID: 226
	public class QuietTextWriter : TextWriterAdapter
	{
		// Token: 0x060006A9 RID: 1705 RVA: 0x0001A984 File Offset: 0x00019984
		public QuietTextWriter(TextWriter writer, IErrorHandler errorHandler) : base(writer)
		{
			if (errorHandler == null)
			{
				throw new ArgumentNullException("errorHandler");
			}
			this.ErrorHandler = errorHandler;
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060006AA RID: 1706 RVA: 0x0001A9C4 File Offset: 0x000199C4
		// (set) Token: 0x060006AB RID: 1707 RVA: 0x0001A9DC File Offset: 0x000199DC
		public IErrorHandler ErrorHandler
		{
			get
			{
				return this.m_errorHandler;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_errorHandler = value;
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060006AC RID: 1708 RVA: 0x0001AA08 File Offset: 0x00019A08
		public bool Closed
		{
			get
			{
				return this.m_closed;
			}
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x0001AA20 File Offset: 0x00019A20
		public override void Write(char value)
		{
			try
			{
				base.Write(value);
			}
			catch (Exception e)
			{
				this.m_errorHandler.Error("Failed to write [" + value + "].", e, ErrorCode.WriteFailure);
			}
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x0001AA74 File Offset: 0x00019A74
		public override void Write(char[] buffer, int index, int count)
		{
			try
			{
				base.Write(buffer, index, count);
			}
			catch (Exception e)
			{
				this.m_errorHandler.Error("Failed to write buffer.", e, ErrorCode.WriteFailure);
			}
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x0001AABC File Offset: 0x00019ABC
		public override void Write(string value)
		{
			try
			{
				base.Write(value);
			}
			catch (Exception e)
			{
				this.m_errorHandler.Error("Failed to write [" + value + "].", e, ErrorCode.WriteFailure);
			}
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x0001AB0C File Offset: 0x00019B0C
		public override void Close()
		{
			this.m_closed = true;
			base.Close();
		}

		// Token: 0x04000296 RID: 662
		private IErrorHandler m_errorHandler;

		// Token: 0x04000297 RID: 663
		private bool m_closed = false;
	}
}
