using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI
{
	// Token: 0x02000276 RID: 630
	public class DataSourceCacheDurationConverter : Int32Converter
	{
		// Token: 0x06001DF4 RID: 7668 RVA: 0x00060E41 File Offset: 0x0005F041
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06001DF5 RID: 7669 RVA: 0x00060E60 File Offset: 0x0005F060
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				return null;
			}
			string text = value as string;
			if (text != null)
			{
				string text2 = text.Trim();
				if (text2.Length == 0)
				{
					return 0;
				}
				if (string.Equals(text2, "infinite", StringComparison.OrdinalIgnoreCase))
				{
					return 0;
				}
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06001DF6 RID: 7670 RVA: 0x00060EB0 File Offset: 0x0005F0B0
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06001DF7 RID: 7671 RVA: 0x00060ECE File Offset: 0x0005F0CE
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value != null && destinationType == typeof(string) && (int)value == 0)
			{
				return "Infinite";
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x06001DF8 RID: 7672 RVA: 0x00060F00 File Offset: 0x0005F100
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			if (this._values == null)
			{
				object[] values = new object[]
				{
					0
				};
				this._values = new TypeConverter.StandardValuesCollection(values);
			}
			return this._values;
		}

		// Token: 0x06001DF9 RID: 7673 RVA: 0x0000782E File Offset: 0x00005A2E
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return false;
		}

		// Token: 0x06001DFA RID: 7674 RVA: 0x000098C3 File Offset: 0x00007AC3
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x0400196F RID: 6511
		private TypeConverter.StandardValuesCollection _values;
	}
}
