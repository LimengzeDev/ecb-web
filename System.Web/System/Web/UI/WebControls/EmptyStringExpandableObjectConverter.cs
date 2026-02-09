using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003F1 RID: 1009
	internal sealed class EmptyStringExpandableObjectConverter : ExpandableObjectConverter
	{
		// Token: 0x060030B8 RID: 12472 RVA: 0x0009EB13 File Offset: 0x0009CD13
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(string))
			{
				return string.Empty;
			}
			throw base.GetConvertToException(value, destinationType);
		}
	}
}
