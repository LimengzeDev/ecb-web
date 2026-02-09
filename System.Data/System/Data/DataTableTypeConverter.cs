using System;
using System.ComponentModel;

namespace System.Data
{
	// Token: 0x020000D7 RID: 215
	internal sealed class DataTableTypeConverter : ReferenceConverter
	{
		// Token: 0x06000E18 RID: 3608 RVA: 0x00076C38 File Offset: 0x00076038
		public DataTableTypeConverter() : base(typeof(DataTable))
		{
		}

		// Token: 0x06000E19 RID: 3609 RVA: 0x00076C58 File Offset: 0x00076058
		public override bool GetPropertiesSupported(ITypeDescriptorContext context)
		{
			return false;
		}
	}
}
