using System;
using System.IO;
using log4net.Core;
using log4net.Util;

namespace log4net.Layout.Pattern
{
	// Token: 0x0200009A RID: 154
	internal sealed class ExceptionPatternConverter : PatternLayoutConverter
	{
		// Token: 0x060004BC RID: 1212 RVA: 0x000137C1 File Offset: 0x000127C1
		public ExceptionPatternConverter()
		{
			this.IgnoresException = false;
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x000137D4 File Offset: 0x000127D4
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			if (loggingEvent.ExceptionObject != null && this.Option != null && this.Option.Length > 0)
			{
				string text = this.Option.ToLower();
				if (text != null)
				{
					if (!(text == "message"))
					{
						if (!(text == "source"))
						{
							if (!(text == "stacktrace"))
							{
								if (!(text == "targetsite"))
								{
									if (text == "helplink")
									{
										PatternConverter.WriteObject(writer, loggingEvent.Repository, loggingEvent.ExceptionObject.HelpLink);
									}
								}
								else
								{
									PatternConverter.WriteObject(writer, loggingEvent.Repository, loggingEvent.ExceptionObject.TargetSite);
								}
							}
							else
							{
								PatternConverter.WriteObject(writer, loggingEvent.Repository, loggingEvent.ExceptionObject.StackTrace);
							}
						}
						else
						{
							PatternConverter.WriteObject(writer, loggingEvent.Repository, loggingEvent.ExceptionObject.Source);
						}
					}
					else
					{
						PatternConverter.WriteObject(writer, loggingEvent.Repository, loggingEvent.ExceptionObject.Message);
					}
				}
			}
			else
			{
				string exceptionString = loggingEvent.GetExceptionString();
				if (exceptionString != null && exceptionString.Length > 0)
				{
					writer.WriteLine(exceptionString);
				}
			}
		}
	}
}
