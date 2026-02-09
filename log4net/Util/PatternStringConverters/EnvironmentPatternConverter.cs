using System;
using System.IO;
using System.Security;

namespace log4net.Util.PatternStringConverters
{
	// Token: 0x020000FC RID: 252
	internal sealed class EnvironmentPatternConverter : PatternConverter
	{
		// Token: 0x0600079A RID: 1946 RVA: 0x0001E3F4 File Offset: 0x0001D3F4
		protected override void Convert(TextWriter writer, object state)
		{
			try
			{
				if (this.Option != null && this.Option.Length > 0)
				{
					string environmentVariable = Environment.GetEnvironmentVariable(this.Option);
					if (environmentVariable == null)
					{
						environmentVariable = Environment.GetEnvironmentVariable(this.Option, EnvironmentVariableTarget.User);
					}
					if (environmentVariable == null)
					{
						environmentVariable = Environment.GetEnvironmentVariable(this.Option, EnvironmentVariableTarget.Machine);
					}
					if (environmentVariable != null && environmentVariable.Length > 0)
					{
						writer.Write(environmentVariable);
					}
				}
			}
			catch (SecurityException exception)
			{
				LogLog.Debug(EnvironmentPatternConverter.declaringType, "Security exception while trying to expand environment variables. Error Ignored. No Expansion.", exception);
			}
			catch (Exception exception2)
			{
				LogLog.Error(EnvironmentPatternConverter.declaringType, "Error occurred while converting environment variable.", exception2);
			}
		}

		// Token: 0x040002D9 RID: 729
		private static readonly Type declaringType = typeof(EnvironmentPatternConverter);
	}
}
