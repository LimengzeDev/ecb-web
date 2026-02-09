using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Data
{
	// Token: 0x02000117 RID: 279
	internal sealed class PrimaryKeyTypeConverter : ReferenceConverter
	{
		// Token: 0x060010F1 RID: 4337 RVA: 0x000846B0 File Offset: 0x00083AB0
		public PrimaryKeyTypeConverter() : base(typeof(DataColumn[]))
		{
		}

		// Token: 0x060010F2 RID: 4338 RVA: 0x000846D0 File Offset: 0x00083AD0
		public override bool GetPropertiesSupported(ITypeDescriptorContext context)
		{
			return false;
		}

		// Token: 0x060010F3 RID: 4339 RVA: 0x000846E0 File Offset: 0x00083AE0
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x060010F4 RID: 4340 RVA: 0x0008470C File Offset: 0x00083B0C
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (destinationType == typeof(string))
			{
				return new DataColumn[0].GetType().Name;
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
