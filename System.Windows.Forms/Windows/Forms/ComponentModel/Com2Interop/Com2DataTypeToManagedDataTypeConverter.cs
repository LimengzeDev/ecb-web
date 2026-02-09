using System;

namespace System.Windows.Forms.ComponentModel.Com2Interop
{
	// Token: 0x020004A3 RID: 1187
	internal abstract class Com2DataTypeToManagedDataTypeConverter
	{
		// Token: 0x170013D8 RID: 5080
		// (get) Token: 0x06005055 RID: 20565 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		public virtual bool AllowExpand
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170013D9 RID: 5081
		// (get) Token: 0x06005056 RID: 20566
		public abstract Type ManagedType { get; }

		// Token: 0x06005057 RID: 20567
		public abstract object ConvertNativeToManaged(object nativeValue, Com2PropertyDescriptor pd);

		// Token: 0x06005058 RID: 20568
		public abstract object ConvertManagedToNative(object managedValue, Com2PropertyDescriptor pd, ref bool cancelSet);
	}
}
