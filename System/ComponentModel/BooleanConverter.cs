using System;
using System.Globalization;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x0200051C RID: 1308
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class BooleanConverter : TypeConverter
	{
		// Token: 0x060031B2 RID: 12722 RVA: 0x000DF764 File Offset: 0x000DD964
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x060031B3 RID: 12723 RVA: 0x000DF784 File Offset: 0x000DD984
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value is string)
			{
				string value2 = ((string)value).Trim();
				try
				{
					return bool.Parse(value2);
				}
				catch (FormatException innerException)
				{
					throw new FormatException(SR.GetString("ConvertInvalidPrimitive", new object[]
					{
						(string)value,
						"Boolean"
					}), innerException);
				}
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x060031B4 RID: 12724 RVA: 0x000DF7F8 File Offset: 0x000DD9F8
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			if (BooleanConverter.values == null)
			{
				BooleanConverter.values = new TypeConverter.StandardValuesCollection(new object[]
				{
					true,
					false
				});
			}
			return BooleanConverter.values;
		}

		// Token: 0x060031B5 RID: 12725 RVA: 0x000DF82E File Offset: 0x000DDA2E
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x060031B6 RID: 12726 RVA: 0x000DF831 File Offset: 0x000DDA31
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x0400291C RID: 10524
		private static volatile TypeConverter.StandardValuesCollection values;
	}
}
