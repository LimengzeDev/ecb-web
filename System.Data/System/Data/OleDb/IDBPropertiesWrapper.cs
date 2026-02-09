using System;
using System.Data.Common;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x02000279 RID: 633
	internal struct IDBPropertiesWrapper : IDisposable
	{
		// Token: 0x0600269D RID: 9885 RVA: 0x00106858 File Offset: 0x00105C58
		internal IDBPropertiesWrapper(object unknown)
		{
			this._unknown = unknown;
			this._value = (unknown as UnsafeNativeMethods.IDBProperties);
		}

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x0600269E RID: 9886 RVA: 0x00106878 File Offset: 0x00105C78
		internal UnsafeNativeMethods.IDBProperties Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x0600269F RID: 9887 RVA: 0x0010688C File Offset: 0x00105C8C
		public void Dispose()
		{
			object unknown = this._unknown;
			this._unknown = null;
			this._value = null;
			if (unknown != null)
			{
				Marshal.ReleaseComObject(unknown);
			}
		}

		// Token: 0x04001833 RID: 6195
		private object _unknown;

		// Token: 0x04001834 RID: 6196
		private UnsafeNativeMethods.IDBProperties _value;
	}
}
