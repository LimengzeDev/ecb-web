using System;
using System.IO;
using log4net.Core;
using log4net.Util;

namespace log4net.Layout.Pattern
{
	// Token: 0x020000A7 RID: 167
	internal class StackTracePatternConverter : PatternLayoutConverter, IOptionHandler
	{
		// Token: 0x060004DA RID: 1242 RVA: 0x00013CA4 File Offset: 0x00012CA4
		public void ActivateOptions()
		{
			if (this.Option != null)
			{
				string text = this.Option.Trim();
				if (text.Length != 0)
				{
					int num;
					if (SystemInfo.TryParse(text, out num))
					{
						if (num <= 0)
						{
							LogLog.Error(StackTracePatternConverter.declaringType, "StackTracePatternConverter: StackeFrameLevel option (" + text + ") isn't a positive integer.");
						}
						else
						{
							this.m_stackFrameLevel = num;
						}
					}
					else
					{
						LogLog.Error(StackTracePatternConverter.declaringType, "StackTracePatternConverter: StackFrameLevel option \"" + text + "\" not a decimal integer.");
					}
				}
			}
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x00013D40 File Offset: 0x00012D40
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			StackFrameItem[] stackFrames = loggingEvent.LocationInformation.StackFrames;
			if (stackFrames == null || stackFrames.Length <= 0)
			{
				LogLog.Error(StackTracePatternConverter.declaringType, "loggingEvent.LocationInformation.StackFrames was null or empty.");
			}
			else
			{
				int i = this.m_stackFrameLevel - 1;
				while (i >= 0)
				{
					if (i >= stackFrames.Length)
					{
						i--;
					}
					else
					{
						StackFrameItem stackFrameItem = stackFrames[i];
						writer.Write("{0}.{1}", stackFrameItem.ClassName, this.GetMethodInformation(stackFrameItem.Method));
						if (i > 0)
						{
							writer.Write(" > ");
						}
						i--;
					}
				}
			}
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x00013DE8 File Offset: 0x00012DE8
		internal virtual string GetMethodInformation(MethodItem method)
		{
			return method.Name;
		}

		// Token: 0x0400020D RID: 525
		private int m_stackFrameLevel = 1;

		// Token: 0x0400020E RID: 526
		private static readonly Type declaringType = typeof(StackTracePatternConverter);
	}
}
