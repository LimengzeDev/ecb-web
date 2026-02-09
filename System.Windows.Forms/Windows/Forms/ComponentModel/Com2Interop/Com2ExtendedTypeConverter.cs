using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Forms.ComponentModel.Com2Interop
{
	// Token: 0x020004A7 RID: 1191
	internal class Com2ExtendedTypeConverter : TypeConverter
	{
		// Token: 0x0600506F RID: 20591 RVA: 0x0014D20F File Offset: 0x0014B40F
		public Com2ExtendedTypeConverter(TypeConverter innerConverter)
		{
			this.innerConverter = innerConverter;
		}

		// Token: 0x06005070 RID: 20592 RVA: 0x0014D21E File Offset: 0x0014B41E
		public Com2ExtendedTypeConverter(Type baseType)
		{
			this.innerConverter = TypeDescriptor.GetConverter(baseType);
		}

		// Token: 0x170013DE RID: 5086
		// (get) Token: 0x06005071 RID: 20593 RVA: 0x0014D232 File Offset: 0x0014B432
		public TypeConverter InnerConverter
		{
			get
			{
				return this.innerConverter;
			}
		}

		// Token: 0x06005072 RID: 20594 RVA: 0x0014D23C File Offset: 0x0014B43C
		public TypeConverter GetWrappedConverter(Type t)
		{
			for (TypeConverter typeConverter = this.innerConverter; typeConverter != null; typeConverter = ((Com2ExtendedTypeConverter)typeConverter).InnerConverter)
			{
				if (t.IsInstanceOfType(typeConverter))
				{
					return typeConverter;
				}
				if (!(typeConverter is Com2ExtendedTypeConverter))
				{
					break;
				}
			}
			return null;
		}

		// Token: 0x06005073 RID: 20595 RVA: 0x0014D275 File Offset: 0x0014B475
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			if (this.innerConverter != null)
			{
				return this.innerConverter.CanConvertFrom(context, sourceType);
			}
			return base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06005074 RID: 20596 RVA: 0x0014D295 File Offset: 0x0014B495
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			if (this.innerConverter != null)
			{
				return this.innerConverter.CanConvertTo(context, destinationType);
			}
			return base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06005075 RID: 20597 RVA: 0x0014D2B5 File Offset: 0x0014B4B5
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (this.innerConverter != null)
			{
				return this.innerConverter.ConvertFrom(context, culture, value);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06005076 RID: 20598 RVA: 0x0014D2D7 File Offset: 0x0014B4D7
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (this.innerConverter != null)
			{
				return this.innerConverter.ConvertTo(context, culture, value, destinationType);
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x06005077 RID: 20599 RVA: 0x0014D2FD File Offset: 0x0014B4FD
		public override object CreateInstance(ITypeDescriptorContext context, IDictionary propertyValues)
		{
			if (this.innerConverter != null)
			{
				return this.innerConverter.CreateInstance(context, propertyValues);
			}
			return base.CreateInstance(context, propertyValues);
		}

		// Token: 0x06005078 RID: 20600 RVA: 0x0014D31D File Offset: 0x0014B51D
		public override bool GetCreateInstanceSupported(ITypeDescriptorContext context)
		{
			if (this.innerConverter != null)
			{
				return this.innerConverter.GetCreateInstanceSupported(context);
			}
			return base.GetCreateInstanceSupported(context);
		}

		// Token: 0x06005079 RID: 20601 RVA: 0x0014D33B File Offset: 0x0014B53B
		public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
		{
			if (this.innerConverter != null)
			{
				return this.innerConverter.GetProperties(context, value, attributes);
			}
			return base.GetProperties(context, value, attributes);
		}

		// Token: 0x0600507A RID: 20602 RVA: 0x0014D35D File Offset: 0x0014B55D
		public override bool GetPropertiesSupported(ITypeDescriptorContext context)
		{
			if (this.innerConverter != null)
			{
				return this.innerConverter.GetPropertiesSupported(context);
			}
			return base.GetPropertiesSupported(context);
		}

		// Token: 0x0600507B RID: 20603 RVA: 0x0014D37B File Offset: 0x0014B57B
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			if (this.innerConverter != null)
			{
				return this.innerConverter.GetStandardValues(context);
			}
			return base.GetStandardValues(context);
		}

		// Token: 0x0600507C RID: 20604 RVA: 0x0014D399 File Offset: 0x0014B599
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			if (this.innerConverter != null)
			{
				return this.innerConverter.GetStandardValuesExclusive(context);
			}
			return base.GetStandardValuesExclusive(context);
		}

		// Token: 0x0600507D RID: 20605 RVA: 0x0014D3B7 File Offset: 0x0014B5B7
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			if (this.innerConverter != null)
			{
				return this.innerConverter.GetStandardValuesSupported(context);
			}
			return base.GetStandardValuesSupported(context);
		}

		// Token: 0x0600507E RID: 20606 RVA: 0x0014D3D5 File Offset: 0x0014B5D5
		public override bool IsValid(ITypeDescriptorContext context, object value)
		{
			if (this.innerConverter != null)
			{
				return this.innerConverter.IsValid(context, value);
			}
			return base.IsValid(context, value);
		}

		// Token: 0x04003416 RID: 13334
		private TypeConverter innerConverter;
	}
}
