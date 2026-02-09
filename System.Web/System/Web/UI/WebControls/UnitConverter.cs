using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000506 RID: 1286
	public class UnitConverter : TypeConverter
	{
		// Token: 0x060040F2 RID: 16626 RVA: 0x0009FFAD File Offset: 0x0009E1AD
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x060040F3 RID: 16627 RVA: 0x000A0018 File Offset: 0x0009E218
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) || destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x060040F4 RID: 16628 RVA: 0x000D4608 File Offset: 0x000D2808
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				return null;
			}
			string text = value as string;
			if (text == null)
			{
				return base.ConvertFrom(context, culture, value);
			}
			string text2 = text.Trim();
			if (text2.Length == 0)
			{
				return Unit.Empty;
			}
			if (culture != null)
			{
				return Unit.Parse(text2, culture);
			}
			return Unit.Parse(text2, CultureInfo.CurrentCulture);
		}

		// Token: 0x060040F5 RID: 16629 RVA: 0x000D4668 File Offset: 0x000D2868
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(string))
			{
				if (value == null || ((Unit)value).IsEmpty)
				{
					return string.Empty;
				}
				return ((Unit)value).ToString(culture);
			}
			else
			{
				if (!(destinationType == typeof(InstanceDescriptor)) || value == null)
				{
					return base.ConvertTo(context, culture, value, destinationType);
				}
				Unit unit = (Unit)value;
				object[] arguments = null;
				MemberInfo memberInfo;
				if (unit.IsEmpty)
				{
					memberInfo = typeof(Unit).GetField("Empty");
				}
				else
				{
					memberInfo = typeof(Unit).GetConstructor(new Type[]
					{
						typeof(double),
						typeof(UnitType)
					});
					arguments = new object[]
					{
						unit.Value,
						unit.Type
					};
				}
				if (memberInfo != null)
				{
					return new InstanceDescriptor(memberInfo, arguments);
				}
				return null;
			}
		}
	}
}
