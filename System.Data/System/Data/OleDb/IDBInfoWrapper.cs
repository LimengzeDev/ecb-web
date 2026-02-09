using System;
using System.Data.Common;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x02000278 RID: 632
	internal struct IDBInfoWrapper : IDisposable
	{
		// Token: 0x0600269A RID: 9882 RVA: 0x001067F8 File Offset: 0x00105BF8
		internal IDBInfoWrapper(object unknown)
		{
			this._unknown = unknown;
			this._value = (unknown as UnsafeNativeMethods.IDBInfo);
		}

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x0600269B RID: 9883 RVA: 0x00106818 File Offset: 0x00105C18
		internal UnsafeNativeMethods.IDBInfo Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x0600269C RID: 9884 RVA: 0x0010682C File Offset: 0x00105C2C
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

		// Token: 0x04001831 RID: 6193
		private object _unknown;

		// Token: 0x04001832 RID: 6194
		private UnsafeNativeMethods.IDBInfo _value;
	}
}
