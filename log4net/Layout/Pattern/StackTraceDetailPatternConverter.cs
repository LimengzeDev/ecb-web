using System;
using System.Text;
using log4net.Core;
using log4net.Util;

namespace log4net.Layout.Pattern
{
	// Token: 0x020000A8 RID: 168
	internal class StackTraceDetailPatternConverter : StackTracePatternConverter
	{
		// Token: 0x060004DF RID: 1247 RVA: 0x00013E24 File Offset: 0x00012E24
		internal override string GetMethodInformation(MethodItem method)
		{
			string result = "";
			try
			{
				string str = "";
				string[] parameters = method.Parameters;
				StringBuilder stringBuilder = new StringBuilder();
				if (parameters != null && parameters.GetUpperBound(0) > 0)
				{
					for (int i = 0; i <= parameters.GetUpperBound(0); i++)
					{
						stringBuilder.AppendFormat("{0}, ", parameters[i]);
					}
				}
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Remove(stringBuilder.Length - 2, 2);
					str = stringBuilder.ToString();
				}
				result = base.GetMethodInformation(method) + "(" + str + ")";
			}
			catch (Exception exception)
			{
				LogLog.Error(StackTraceDetailPatternConverter.declaringType, "An exception ocurred while retreiving method information.", exception);
			}
			return result;
		}

		// Token: 0x0400020F RID: 527
		private static readonly Type declaringType = typeof(StackTracePatternConverter);
	}
}
