using System;
using log4net.Core;

namespace log4net.Util
{
	// Token: 0x020000F4 RID: 244
	public class OnlyOnceErrorHandler : IErrorHandler
	{
		// Token: 0x06000763 RID: 1891 RVA: 0x0001CF1B File Offset: 0x0001BF1B
		public OnlyOnceErrorHandler()
		{
			this.m_prefix = "";
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x0001CF4D File Offset: 0x0001BF4D
		public OnlyOnceErrorHandler(string prefix)
		{
			this.m_prefix = prefix;
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x0001CF7B File Offset: 0x0001BF7B
		public void Reset()
		{
			this.m_enabledDate = DateTime.MinValue;
			this.m_errorCode = ErrorCode.GenericFailure;
			this.m_exception = null;
			this.m_message = null;
			this.m_firstTime = true;
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x0001CFA8 File Offset: 0x0001BFA8
		public void Error(string message, Exception e, ErrorCode errorCode)
		{
			if (this.m_firstTime)
			{
				this.FirstError(message, e, errorCode);
			}
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x0001CFD0 File Offset: 0x0001BFD0
		public virtual void FirstError(string message, Exception e, ErrorCode errorCode)
		{
			this.m_enabledDate = DateTime.Now;
			this.m_errorCode = errorCode;
			this.m_exception = e;
			this.m_message = message;
			this.m_firstTime = false;
			if (LogLog.InternalDebugging && !LogLog.QuietMode)
			{
				LogLog.Error(OnlyOnceErrorHandler.declaringType, string.Concat(new string[]
				{
					"[",
					this.m_prefix,
					"] ErrorCode: ",
					errorCode.ToString(),
					". ",
					message
				}), e);
			}
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x0001D067 File Offset: 0x0001C067
		public void Error(string message, Exception e)
		{
			this.Error(message, e, ErrorCode.GenericFailure);
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x0001D074 File Offset: 0x0001C074
		public void Error(string message)
		{
			this.Error(message, null, ErrorCode.GenericFailure);
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x0600076A RID: 1898 RVA: 0x0001D084 File Offset: 0x0001C084
		public bool IsEnabled
		{
			get
			{
				return this.m_firstTime;
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x0600076B RID: 1899 RVA: 0x0001D09C File Offset: 0x0001C09C
		public DateTime EnabledDate
		{
			get
			{
				return this.m_enabledDate;
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x0600076C RID: 1900 RVA: 0x0001D0B4 File Offset: 0x0001C0B4
		public string ErrorMessage
		{
			get
			{
				return this.m_message;
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x0600076D RID: 1901 RVA: 0x0001D0CC File Offset: 0x0001C0CC
		public Exception Exception
		{
			get
			{
				return this.m_exception;
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x0600076E RID: 1902 RVA: 0x0001D0E4 File Offset: 0x0001C0E4
		public ErrorCode ErrorCode
		{
			get
			{
				return this.m_errorCode;
			}
		}

		// Token: 0x040002BF RID: 703
		private DateTime m_enabledDate;

		// Token: 0x040002C0 RID: 704
		private bool m_firstTime = true;

		// Token: 0x040002C1 RID: 705
		private string m_message = null;

		// Token: 0x040002C2 RID: 706
		private Exception m_exception = null;

		// Token: 0x040002C3 RID: 707
		private ErrorCode m_errorCode = ErrorCode.GenericFailure;

		// Token: 0x040002C4 RID: 708
		private readonly string m_prefix;

		// Token: 0x040002C5 RID: 709
		private static readonly Type declaringType = typeof(OnlyOnceErrorHandler);
	}
}
