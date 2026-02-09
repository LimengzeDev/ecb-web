using System;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Text;
using log4net.Core;
using log4net.Util.TypeConverters;

namespace log4net.Util
{
	// Token: 0x020000F5 RID: 245
	public sealed class OptionConverter
	{
		// Token: 0x06000770 RID: 1904 RVA: 0x0001D10D File Offset: 0x0001C10D
		private OptionConverter()
		{
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x0001D118 File Offset: 0x0001C118
		public static bool ToBoolean(string argValue, bool defaultValue)
		{
			if (argValue != null && argValue.Length > 0)
			{
				try
				{
					return bool.Parse(argValue);
				}
				catch (Exception exception)
				{
					LogLog.Error(OptionConverter.declaringType, "[" + argValue + "] is not in proper bool form.", exception);
				}
			}
			return defaultValue;
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x0001D184 File Offset: 0x0001C184
		public static long ToFileSize(string argValue, long defaultValue)
		{
			long result;
			if (argValue == null)
			{
				result = defaultValue;
			}
			else
			{
				string text = argValue.Trim().ToUpper(CultureInfo.InvariantCulture);
				long num = 1L;
				int length;
				if ((length = text.IndexOf("KB")) != -1)
				{
					num = 1024L;
					text = text.Substring(0, length);
				}
				else if ((length = text.IndexOf("MB")) != -1)
				{
					num = 1048576L;
					text = text.Substring(0, length);
				}
				else if ((length = text.IndexOf("GB")) != -1)
				{
					num = 1073741824L;
					text = text.Substring(0, length);
				}
				if (text != null)
				{
					text = text.Trim();
					long num2;
					if (SystemInfo.TryParse(text, out num2))
					{
						return num2 * num;
					}
					LogLog.Error(OptionConverter.declaringType, "OptionConverter: [" + text + "] is not in the correct file size syntax.");
				}
				result = defaultValue;
			}
			return result;
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x0001D288 File Offset: 0x0001C288
		public static object ConvertStringTo(Type target, string txt)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			object result;
			if (typeof(string) == target || typeof(object) == target)
			{
				result = txt;
			}
			else
			{
				IConvertFrom convertFrom = ConverterRegistry.GetConvertFrom(target);
				if (convertFrom != null && convertFrom.CanConvertFrom(typeof(string)))
				{
					result = convertFrom.ConvertFrom(txt);
				}
				else if (target.IsEnum)
				{
					result = OptionConverter.ParseEnum(target, txt, true);
				}
				else
				{
					MethodInfo method = target.GetMethod("Parse", new Type[]
					{
						typeof(string)
					});
					if (method != null)
					{
						result = method.Invoke(null, BindingFlags.InvokeMethod, null, new object[]
						{
							txt
						}, CultureInfo.InvariantCulture);
					}
					else
					{
						result = null;
					}
				}
			}
			return result;
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x0001D390 File Offset: 0x0001C390
		public static bool CanConvertTypeTo(Type sourceType, Type targetType)
		{
			bool result;
			if (sourceType == null || targetType == null)
			{
				result = false;
			}
			else if (targetType.IsAssignableFrom(sourceType))
			{
				result = true;
			}
			else
			{
				IConvertTo convertTo = ConverterRegistry.GetConvertTo(sourceType, targetType);
				if (convertTo != null)
				{
					if (convertTo.CanConvertTo(targetType))
					{
						return true;
					}
				}
				IConvertFrom convertFrom = ConverterRegistry.GetConvertFrom(targetType);
				if (convertFrom != null)
				{
					if (convertFrom.CanConvertFrom(sourceType))
					{
						return true;
					}
				}
				result = false;
			}
			return result;
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x0001D420 File Offset: 0x0001C420
		public static object ConvertTypeTo(object sourceInstance, Type targetType)
		{
			Type type = sourceInstance.GetType();
			if (!targetType.IsAssignableFrom(type))
			{
				IConvertTo convertTo = ConverterRegistry.GetConvertTo(type, targetType);
				if (convertTo != null)
				{
					if (convertTo.CanConvertTo(targetType))
					{
						return convertTo.ConvertTo(sourceInstance, targetType);
					}
				}
				IConvertFrom convertFrom = ConverterRegistry.GetConvertFrom(targetType);
				if (convertFrom != null)
				{
					if (convertFrom.CanConvertFrom(type))
					{
						return convertFrom.ConvertFrom(sourceInstance);
					}
				}
				throw new ArgumentException(string.Concat(new string[]
				{
					"Cannot convert source object [",
					sourceInstance.ToString(),
					"] to target type [",
					targetType.Name,
					"]"
				}), "sourceInstance");
			}
			return sourceInstance;
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x0001D4F8 File Offset: 0x0001C4F8
		public static object InstantiateByClassName(string className, Type superClass, object defaultValue)
		{
			if (className != null)
			{
				try
				{
					Type typeFromString = SystemInfo.GetTypeFromString(className, true, true);
					if (!superClass.IsAssignableFrom(typeFromString))
					{
						LogLog.Error(OptionConverter.declaringType, string.Concat(new string[]
						{
							"OptionConverter: A [",
							className,
							"] object is not assignable to a [",
							superClass.FullName,
							"] variable."
						}));
						return defaultValue;
					}
					return Activator.CreateInstance(typeFromString);
				}
				catch (Exception exception)
				{
					LogLog.Error(OptionConverter.declaringType, "Could not instantiate class [" + className + "].", exception);
				}
			}
			return defaultValue;
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x0001D5B4 File Offset: 0x0001C5B4
		public static string SubstituteVariables(string value, IDictionary props)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			int num2;
			for (;;)
			{
				num2 = value.IndexOf("${", num);
				if (num2 == -1)
				{
					break;
				}
				stringBuilder.Append(value.Substring(num, num2 - num));
				int num3 = value.IndexOf('}', num2);
				if (num3 == -1)
				{
					goto Block_3;
				}
				num2 += 2;
				string key = value.Substring(num2, num3 - num2);
				string text = props[key] as string;
				if (text != null)
				{
					stringBuilder.Append(text);
				}
				num = num3 + 1;
			}
			string result;
			if (num == 0)
			{
				result = value;
			}
			else
			{
				stringBuilder.Append(value.Substring(num, value.Length - num));
				result = stringBuilder.ToString();
			}
			return result;
			Block_3:
			throw new LogException(string.Concat(new object[]
			{
				"[",
				value,
				"] has no closing brace. Opening brace at position [",
				num2,
				"]"
			}));
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x0001D6D8 File Offset: 0x0001C6D8
		private static object ParseEnum(Type enumType, string value, bool ignoreCase)
		{
			return Enum.Parse(enumType, value, ignoreCase);
		}

		// Token: 0x040002C6 RID: 710
		private const string DELIM_START = "${";

		// Token: 0x040002C7 RID: 711
		private const char DELIM_STOP = '}';

		// Token: 0x040002C8 RID: 712
		private const int DELIM_START_LEN = 2;

		// Token: 0x040002C9 RID: 713
		private const int DELIM_STOP_LEN = 1;

		// Token: 0x040002CA RID: 714
		private static readonly Type declaringType = typeof(OptionConverter);
	}
}
