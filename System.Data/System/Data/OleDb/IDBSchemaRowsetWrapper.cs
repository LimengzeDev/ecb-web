using System;
using System.Data.Common;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x0200027A RID: 634
	internal struct IDBSchemaRowsetWrapper : IDisposable
	{
		// Token: 0x060026A0 RID: 9888 RVA: 0x001068B8 File Offset: 0x00105CB8
		internal IDBSchemaRowsetWrapper(object unknown)
		{
			this._unknown = unknown;
			this._value = (unknown as UnsafeNativeMethods.IDBSchemaRowset);
		}

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x060026A1 RID: 9889 RVA: 0x001068D8 File Offset: 0x00105CD8
		internal UnsafeNativeMethods.IDBSchemaRowset Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x060026A2 RID: 9890 RVA: 0x001068EC File Offset: 0x00105CEC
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

		// Token: 0x04001835 RID: 6197
		private object _unknown;

		// Token: 0x04001836 RID: 6198
		private UnsafeNativeMethods.IDBSchemaRowset _value;
	}
}
