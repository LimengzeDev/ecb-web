using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Forms.ComponentModel.Com2Interop
{
	// Token: 0x020004AA RID: 1194
	internal class Com2IDispatchConverter : Com2ExtendedTypeConverter
	{
		// Token: 0x06005089 RID: 20617 RVA: 0x0014D6F4 File Offset: 0x0014B8F4
		public Com2IDispatchConverter(Com2PropertyDescriptor propDesc, bool allowExpand, TypeConverter baseConverter) : base(baseConverter)
		{
			this.propDesc = propDesc;
			this.allowExpand = allowExpand;
		}

		// Token: 0x0600508A RID: 20618 RVA: 0x0014D70B File Offset: 0x0014B90B
		public Com2IDispatchConverter(Com2PropertyDescriptor propDesc, bool allowExpand) : base(propDesc.PropertyType)
		{
			this.propDesc = propDesc;
			this.allowExpand = allowExpand;
		}

		// Token: 0x0600508B RID: 20619 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return false;
		}

		// Token: 0x0600508C RID: 20620 RVA: 0x0014D727 File Offset: 0x0014B927
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string);
		}

		// Token: 0x0600508D RID: 20621 RVA: 0x0014D73C File Offset: 0x0014B93C
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (!(destinationType == typeof(string)))
			{
				return base.ConvertTo(context, culture, value, destinationType);
			}
			if (value == null)
			{
				return Com2IDispatchConverter.none;
			}
			string text = ComNativeDescriptor.Instance.GetName(value);
			if (text == null || text.Length == 0)
			{
				text = ComNativeDescriptor.Instance.GetClassName(value);
			}
			if (text == null)
			{
				return "(Object)";
			}
			return text;
		}

		// Token: 0x0600508E RID: 20622 RVA: 0x0014D79E File Offset: 0x0014B99E
		public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
		{
			return TypeDescriptor.GetProperties(value, attributes);
		}

		// Token: 0x0600508F RID: 20623 RVA: 0x0014D7A7 File Offset: 0x0014B9A7
		public override bool GetPropertiesSupported(ITypeDescriptorContext context)
		{
			return this.allowExpand;
		}

		// Token: 0x06005090 RID: 20624 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return false;
		}

		// Token: 0x04003419 RID: 13337
		private Com2PropertyDescriptor propDesc;

		// Token: 0x0400341A RID: 13338
		protected static readonly string none = SR.GetString("toStringNone");

		// Token: 0x0400341B RID: 13339
		private bool allowExpand;
	}
}
