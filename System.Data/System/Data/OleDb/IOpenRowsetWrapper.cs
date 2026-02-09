using System;
using System.Data.Common;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x0200027B RID: 635
	internal struct IOpenRowsetWrapper : IDisposable
	{
		// Token: 0x060026A3 RID: 9891 RVA: 0x00106918 File Offset: 0x00105D18
		internal IOpenRowsetWrapper(object unknown)
		{
			this._unknown = unknown;
			this._value = (unknown as UnsafeNativeMethods.IOpenRowset);
		}

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x060026A4 RID: 9892 RVA: 0x00106938 File Offset: 0x00105D38
		internal UnsafeNativeMethods.IOpenRowset Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x060026A5 RID: 9893 RVA: 0x0010694C File Offset: 0x00105D4C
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

		// Token: 0x04001837 RID: 6199
		private object _unknown;

		// Token: 0x04001838 RID: 6200
		private UnsafeNativeMethods.IOpenRowset _value;
	}
}
