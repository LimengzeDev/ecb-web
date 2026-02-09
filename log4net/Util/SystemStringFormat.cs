using System;
using System.Text;

namespace log4net.Util
{
	// Token: 0x0200010C RID: 268
	public sealed class SystemStringFormat
	{
		// Token: 0x06000811 RID: 2065 RVA: 0x0001FAB4 File Offset: 0x0001EAB4
		public SystemStringFormat(IFormatProvider provider, string format, params object[] args)
		{
			this.m_provider = provider;
			this.m_format = format;
			this.m_args = args;
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x0001FAD4 File Offset: 0x0001EAD4
		public override string ToString()
		{
			return SystemStringFormat.StringFormat(this.m_provider, this.m_format, this.m_args);
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x0001FB00 File Offset: 0x0001EB00
		private static string StringFormat(IFormatProvider provider, string format, params object[] args)
		{
			string result;
			try
			{
				if (format == null)
				{
					result = null;
				}
				else if (args == null)
				{
					result = format;
				}
				else
				{
					result = string.Format(provider, format, args);
				}
			}
			catch (Exception ex)
			{
				LogLog.Warn(SystemStringFormat.declaringType, "Exception while rendering format [" + format + "]", ex);
				result = SystemStringFormat.StringFormatError(ex, format, args);
			}
			return result;
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x0001FB78 File Offset: 0x0001EB78
		private static string StringFormatError(Exception formatException, string format, object[] args)
		{
			string result;
			try
			{
				StringBuilder stringBuilder = new StringBuilder("<log4net.Error>");
				if (formatException != null)
				{
					stringBuilder.Append("Exception during StringFormat: ").Append(formatException.Message);
				}
				else
				{
					stringBuilder.Append("Exception during StringFormat");
				}
				stringBuilder.Append(" <format>").Append(format).Append("</format>");
				stringBuilder.Append("<args>");
				SystemStringFormat.RenderArray(args, stringBuilder);
				stringBuilder.Append("</args>");
				stringBuilder.Append("</log4net.Error>");
				result = stringBuilder.ToString();
			}
			catch (Exception exception)
			{
				LogLog.Error(SystemStringFormat.declaringType, "INTERNAL ERROR during StringFormat error handling", exception);
				result = "<log4net.Error>Exception during StringFormat. See Internal Log.</log4net.Error>";
			}
			return result;
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x0001FC44 File Offset: 0x0001EC44
		private static void RenderArray(Array array, StringBuilder buffer)
		{
			if (array == null)
			{
				buffer.Append(SystemInfo.NullText);
			}
			else if (array.Rank != 1)
			{
				buffer.Append(array.ToString());
			}
			else
			{
				buffer.Append("{");
				int length = array.Length;
				if (length > 0)
				{
					SystemStringFormat.RenderObject(array.GetValue(0), buffer);
					for (int i = 1; i < length; i++)
					{
						buffer.Append(", ");
						SystemStringFormat.RenderObject(array.GetValue(i), buffer);
					}
				}
				buffer.Append("}");
			}
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x0001FCF8 File Offset: 0x0001ECF8
		private static void RenderObject(object obj, StringBuilder buffer)
		{
			if (obj == null)
			{
				buffer.Append(SystemInfo.NullText);
			}
			else
			{
				try
				{
					buffer.Append(obj);
				}
				catch (Exception ex)
				{
					buffer.Append("<Exception: ").Append(ex.Message).Append(">");
				}
			}
		}

		// Token: 0x040002EE RID: 750
		private readonly IFormatProvider m_provider;

		// Token: 0x040002EF RID: 751
		private readonly string m_format;

		// Token: 0x040002F0 RID: 752
		private readonly object[] m_args;

		// Token: 0x040002F1 RID: 753
		private static readonly Type declaringType = typeof(SystemStringFormat);
	}
}
