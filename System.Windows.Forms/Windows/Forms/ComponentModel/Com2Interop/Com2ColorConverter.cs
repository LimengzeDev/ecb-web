using System;
using System.Drawing;

namespace System.Windows.Forms.ComponentModel.Com2Interop
{
	// Token: 0x020004A1 RID: 1185
	internal class Com2ColorConverter : Com2DataTypeToManagedDataTypeConverter
	{
		// Token: 0x170013D7 RID: 5079
		// (get) Token: 0x0600504E RID: 20558 RVA: 0x0014CBBF File Offset: 0x0014ADBF
		public override Type ManagedType
		{
			get
			{
				return typeof(Color);
			}
		}

		// Token: 0x0600504F RID: 20559 RVA: 0x0014CBCC File Offset: 0x0014ADCC
		public override object ConvertNativeToManaged(object nativeValue, Com2PropertyDescriptor pd)
		{
			int oleColor = 0;
			if (nativeValue is uint)
			{
				oleColor = (int)((uint)nativeValue);
			}
			else if (nativeValue is int)
			{
				oleColor = (int)nativeValue;
			}
			return ColorTranslator.FromOle(oleColor);
		}

		// Token: 0x06005050 RID: 20560 RVA: 0x0014CC08 File Offset: 0x0014AE08
		public override object ConvertManagedToNative(object managedValue, Com2PropertyDescriptor pd, ref bool cancelSet)
		{
			cancelSet = false;
			if (managedValue == null)
			{
				managedValue = Color.Black;
			}
			if (managedValue is Color)
			{
				return ColorTranslator.ToOle((Color)managedValue);
			}
			return 0;
		}
	}
}
