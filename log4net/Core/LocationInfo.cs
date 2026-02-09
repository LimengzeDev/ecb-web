using System;
using System.Collections;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Security;
using log4net.Util;

namespace log4net.Core
{
	// Token: 0x0200006A RID: 106
	[Serializable]
	public class LocationInfo
	{
		// Token: 0x0600036D RID: 877 RVA: 0x0000EFD8 File Offset: 0x0000DFD8
		public LocationInfo(Type callerStackBoundaryDeclaringType)
		{
			this.m_className = "?";
			this.m_fileName = "?";
			this.m_lineNumber = "?";
			this.m_methodName = "?";
			this.m_fullInfo = "?";
			if (callerStackBoundaryDeclaringType != null)
			{
				try
				{
					StackTrace stackTrace = new StackTrace(true);
					int i;
					for (i = 0; i < stackTrace.FrameCount; i++)
					{
						StackFrame frame = stackTrace.GetFrame(i);
						if (frame != null && frame.GetMethod().DeclaringType == callerStackBoundaryDeclaringType)
						{
							break;
						}
					}
					while (i < stackTrace.FrameCount)
					{
						StackFrame frame = stackTrace.GetFrame(i);
						if (frame != null && frame.GetMethod().DeclaringType != callerStackBoundaryDeclaringType)
						{
							break;
						}
						i++;
					}
					if (i < stackTrace.FrameCount)
					{
						int num = stackTrace.FrameCount - i;
						ArrayList arrayList = new ArrayList(num);
						this.m_stackFrames = new StackFrameItem[num];
						for (int j = i; j < stackTrace.FrameCount; j++)
						{
							arrayList.Add(new StackFrameItem(stackTrace.GetFrame(j)));
						}
						arrayList.CopyTo(this.m_stackFrames, 0);
						StackFrame frame2 = stackTrace.GetFrame(i);
						if (frame2 != null)
						{
							MethodBase method = frame2.GetMethod();
							if (method != null)
							{
								this.m_methodName = method.Name;
								if (method.DeclaringType != null)
								{
									this.m_className = method.DeclaringType.FullName;
								}
							}
							this.m_fileName = frame2.GetFileName();
							this.m_lineNumber = frame2.GetFileLineNumber().ToString(NumberFormatInfo.InvariantInfo);
							this.m_fullInfo = string.Concat(new object[]
							{
								this.m_className,
								'.',
								this.m_methodName,
								'(',
								this.m_fileName,
								':',
								this.m_lineNumber,
								')'
							});
						}
					}
				}
				catch (SecurityException)
				{
					LogLog.Debug(LocationInfo.declaringType, "Security exception while trying to get caller stack frame. Error Ignored. Location Information Not Available.");
				}
			}
		}

		// Token: 0x0600036E RID: 878 RVA: 0x0000F274 File Offset: 0x0000E274
		public LocationInfo(string className, string methodName, string fileName, string lineNumber)
		{
			this.m_className = className;
			this.m_fileName = fileName;
			this.m_lineNumber = lineNumber;
			this.m_methodName = methodName;
			this.m_fullInfo = string.Concat(new object[]
			{
				this.m_className,
				'.',
				this.m_methodName,
				'(',
				this.m_fileName,
				':',
				this.m_lineNumber,
				')'
			});
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600036F RID: 879 RVA: 0x0000F308 File Offset: 0x0000E308
		public string ClassName
		{
			get
			{
				return this.m_className;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000370 RID: 880 RVA: 0x0000F320 File Offset: 0x0000E320
		public string FileName
		{
			get
			{
				return this.m_fileName;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000371 RID: 881 RVA: 0x0000F338 File Offset: 0x0000E338
		public string LineNumber
		{
			get
			{
				return this.m_lineNumber;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000372 RID: 882 RVA: 0x0000F350 File Offset: 0x0000E350
		public string MethodName
		{
			get
			{
				return this.m_methodName;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000373 RID: 883 RVA: 0x0000F368 File Offset: 0x0000E368
		public string FullInfo
		{
			get
			{
				return this.m_fullInfo;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000374 RID: 884 RVA: 0x0000F380 File Offset: 0x0000E380
		public StackFrameItem[] StackFrames
		{
			get
			{
				return this.m_stackFrames;
			}
		}

		// Token: 0x0400018E RID: 398
		private const string NA = "?";

		// Token: 0x0400018F RID: 399
		private readonly string m_className;

		// Token: 0x04000190 RID: 400
		private readonly string m_fileName;

		// Token: 0x04000191 RID: 401
		private readonly string m_lineNumber;

		// Token: 0x04000192 RID: 402
		private readonly string m_methodName;

		// Token: 0x04000193 RID: 403
		private readonly string m_fullInfo;

		// Token: 0x04000194 RID: 404
		private readonly StackFrameItem[] m_stackFrames;

		// Token: 0x04000195 RID: 405
		private static readonly Type declaringType = typeof(LocationInfo);
	}
}
