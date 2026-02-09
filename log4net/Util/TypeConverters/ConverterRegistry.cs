using System;
using System.Collections;
using System.Net;
using System.Text;
using log4net.Layout;

namespace log4net.Util.TypeConverters
{
	// Token: 0x02000115 RID: 277
	public sealed class ConverterRegistry
	{
		// Token: 0x0600083F RID: 2111 RVA: 0x00020520 File Offset: 0x0001F520
		private ConverterRegistry()
		{
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x0002052C File Offset: 0x0001F52C
		static ConverterRegistry()
		{
			ConverterRegistry.AddConverter(typeof(bool), typeof(BooleanConverter));
			ConverterRegistry.AddConverter(typeof(Encoding), typeof(EncodingConverter));
			ConverterRegistry.AddConverter(typeof(Type), typeof(TypeConverter));
			ConverterRegistry.AddConverter(typeof(PatternLayout), typeof(PatternLayoutConverter));
			ConverterRegistry.AddConverter(typeof(PatternString), typeof(PatternStringConverter));
			ConverterRegistry.AddConverter(typeof(IPAddress), typeof(IPAddressConverter));
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x000205F0 File Offset: 0x0001F5F0
		public static void AddConverter(Type destinationType, object converter)
		{
			if (destinationType != null && converter != null)
			{
				lock (ConverterRegistry.s_type2converter)
				{
					ConverterRegistry.s_type2converter[destinationType] = converter;
				}
			}
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x00020658 File Offset: 0x0001F658
		public static void AddConverter(Type destinationType, Type converterType)
		{
			ConverterRegistry.AddConverter(destinationType, ConverterRegistry.CreateConverterInstance(converterType));
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x00020668 File Offset: 0x0001F668
		public static IConvertTo GetConvertTo(Type sourceType, Type destinationType)
		{
			IConvertTo result;
			lock (ConverterRegistry.s_type2converter)
			{
				IConvertTo convertTo = ConverterRegistry.s_type2converter[sourceType] as IConvertTo;
				if (convertTo == null)
				{
					convertTo = (ConverterRegistry.GetConverterFromAttribute(sourceType) as IConvertTo);
					if (convertTo != null)
					{
						ConverterRegistry.s_type2converter[sourceType] = convertTo;
					}
				}
				result = convertTo;
			}
			return result;
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x000206F8 File Offset: 0x0001F6F8
		public static IConvertFrom GetConvertFrom(Type destinationType)
		{
			IConvertFrom result;
			lock (ConverterRegistry.s_type2converter)
			{
				IConvertFrom convertFrom = ConverterRegistry.s_type2converter[destinationType] as IConvertFrom;
				if (convertFrom == null)
				{
					convertFrom = (ConverterRegistry.GetConverterFromAttribute(destinationType) as IConvertFrom);
					if (convertFrom != null)
					{
						ConverterRegistry.s_type2converter[destinationType] = convertFrom;
					}
				}
				result = convertFrom;
			}
			return result;
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x00020788 File Offset: 0x0001F788
		private static object GetConverterFromAttribute(Type destinationType)
		{
			object[] customAttributes = destinationType.GetCustomAttributes(typeof(TypeConverterAttribute), true);
			if (customAttributes != null && customAttributes.Length > 0)
			{
				TypeConverterAttribute typeConverterAttribute = customAttributes[0] as TypeConverterAttribute;
				if (typeConverterAttribute != null)
				{
					Type typeFromString = SystemInfo.GetTypeFromString(destinationType, typeConverterAttribute.ConverterTypeName, false, true);
					return ConverterRegistry.CreateConverterInstance(typeFromString);
				}
			}
			return null;
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x000207F4 File Offset: 0x0001F7F4
		private static object CreateConverterInstance(Type converterType)
		{
			if (converterType == null)
			{
				throw new ArgumentNullException("converterType", "CreateConverterInstance cannot create instance, converterType is null");
			}
			if (typeof(IConvertFrom).IsAssignableFrom(converterType) || typeof(IConvertTo).IsAssignableFrom(converterType))
			{
				try
				{
					return Activator.CreateInstance(converterType);
				}
				catch (Exception exception)
				{
					LogLog.Error(ConverterRegistry.declaringType, "Cannot CreateConverterInstance of type [" + converterType.FullName + "], Exception in call to Activator.CreateInstance", exception);
				}
			}
			else
			{
				LogLog.Error(ConverterRegistry.declaringType, "Cannot CreateConverterInstance of type [" + converterType.FullName + "], type does not implement IConvertFrom or IConvertTo");
			}
			return null;
		}

		// Token: 0x040002FE RID: 766
		private static readonly Type declaringType = typeof(ConverterRegistry);

		// Token: 0x040002FF RID: 767
		private static Hashtable s_type2converter = new Hashtable();
	}
}
