using System;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using log4net.Util;

namespace log4net.Core
{
	// Token: 0x02000075 RID: 117
	[Serializable]
	public class StackFrameItem
	{
		// Token: 0x0600041F RID: 1055 RVA: 0x00011678 File Offset: 0x00010678
		public StackFrameItem(StackFrame frame)
		{
			this.m_lineNumber = "?";
			this.m_fileName = "?";
			this.m_method = new MethodItem();
			this.m_className = "?";
			try
			{
				this.m_lineNumber = frame.GetFileLineNumber().ToString(NumberFormatInfo.InvariantInfo);
				this.m_fileName = frame.GetFileName();
				MethodBase method = frame.GetMethod();
				if (method != null)
				{
					if (method.DeclaringType != null)
					{
						this.m_className = method.DeclaringType.FullName;
					}
					this.m_method = new MethodItem(method);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(StackFrameItem.declaringType, "An exception ocurred while retreiving stack frame information.", exception);
			}
			this.m_fullInfo = string.Concat(new object[]
			{
				this.m_className,
				'.',
				this.m_method.Name,
				'(',
				this.m_fileName,
				':',
				this.m_lineNumber,
				')'
			});
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000420 RID: 1056 RVA: 0x000117C0 File Offset: 0x000107C0
		public string ClassName
		{
			get
			{
				return this.m_className;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000421 RID: 1057 RVA: 0x000117D8 File Offset: 0x000107D8
		public string FileName
		{
			get
			{
				return this.m_fileName;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000422 RID: 1058 RVA: 0x000117F0 File Offset: 0x000107F0
		public string LineNumber
		{
			get
			{
				return this.m_lineNumber;
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000423 RID: 1059 RVA: 0x00011808 File Offset: 0x00010808
		public MethodItem Method
		{
			get
			{
				return this.m_method;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000424 RID: 1060 RVA: 0x00011820 File Offset: 0x00010820
		public string FullInfo
		{
			get
			{
				return this.m_fullInfo;
			}
		}

		// Token: 0x040001CA RID: 458
		private const string NA = "?";

		// Token: 0x040001CB RID: 459
		private readonly string m_lineNumber;

		// Token: 0x040001CC RID: 460
		private readonly string m_fileName;

		// Token: 0x040001CD RID: 461
		private readonly string m_className;

		// Token: 0x040001CE RID: 462
		private readonly string m_fullInfo;

		// Token: 0x040001CF RID: 463
		private readonly MethodItem m_method;

		// Token: 0x040001D0 RID: 464
		private static readonly Type declaringType = typeof(StackFrameItem);
	}
}
