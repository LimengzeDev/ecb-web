using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Forms.ComponentModel.Com2Interop
{
	// Token: 0x020004A5 RID: 1189
	internal class Com2EnumConverter : TypeConverter
	{
		// Token: 0x06005061 RID: 20577 RVA: 0x0014D0D0 File Offset: 0x0014B2D0
		public Com2EnumConverter(Com2Enum enumObj)
		{
			this.com2Enum = enumObj;
		}

		// Token: 0x06005062 RID: 20578 RVA: 0x000BA1C8 File Offset: 0x000B83C8
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06005063 RID: 20579 RVA: 0x0014D0DF File Offset: 0x0014B2DF
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destType)
		{
			return base.CanConvertTo(context, destType) || destType.IsEnum;
		}

		// Token: 0x06005064 RID: 20580 RVA: 0x0014D0F3 File Offset: 0x0014B2F3
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value is string)
			{
				return this.com2Enum.FromString((string)value);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06005065 RID: 20581 RVA: 0x0014D118 File Offset: 0x0014B318
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (destinationType == typeof(string) && value != null)
			{
				string text = this.com2Enum.ToString(value);
				if (text != null)
				{
					return text;
				}
				return "";
			}
			else
			{
				if (destinationType.IsEnum)
				{
					return Enum.ToObject(destinationType, value);
				}
				return base.ConvertTo(context, culture, value, destinationType);
			}
		}

		// Token: 0x06005066 RID: 20582 RVA: 0x0014D188 File Offset: 0x0014B388
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			if (this.values == null)
			{
				object[] array = this.com2Enum.Values;
				if (array != null)
				{
					this.values = new TypeConverter.StandardValuesCollection(array);
				}
			}
			return this.values;
		}

		// Token: 0x06005067 RID: 20583 RVA: 0x0014D1BE File Offset: 0x0014B3BE
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return this.com2Enum.IsStrictEnum;
		}

		// Token: 0x06005068 RID: 20584 RVA: 0x0000E244 File Offset: 0x0000C444
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x06005069 RID: 20585 RVA: 0x0014D1CC File Offset: 0x0014B3CC
		public override bool IsValid(ITypeDescriptorContext context, object value)
		{
			string text = this.com2Enum.ToString(value);
			return text != null && text.Length > 0;
		}

		// Token: 0x0600506A RID: 20586 RVA: 0x0014D1F4 File Offset: 0x0014B3F4
		public void RefreshValues()
		{
			this.values = null;
		}

		// Token: 0x04003414 RID: 13332
		internal readonly Com2Enum com2Enum;

		// Token: 0x04003415 RID: 13333
		private TypeConverter.StandardValuesCollection values;
	}
}
