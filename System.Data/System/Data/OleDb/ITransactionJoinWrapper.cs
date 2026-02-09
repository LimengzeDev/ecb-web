using System;
using System.Data.Common;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x0200027C RID: 636
	internal struct ITransactionJoinWrapper : IDisposable
	{
		// Token: 0x060026A6 RID: 9894 RVA: 0x00106978 File Offset: 0x00105D78
		internal ITransactionJoinWrapper(object unknown)
		{
			this._unknown = unknown;
			this._value = (unknown as NativeMethods.ITransactionJoin);
		}

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x060026A7 RID: 9895 RVA: 0x00106998 File Offset: 0x00105D98
		internal NativeMethods.ITransactionJoin Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x060026A8 RID: 9896 RVA: 0x001069AC File Offset: 0x00105DAC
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

		// Token: 0x04001839 RID: 6201
		private object _unknown;

		// Token: 0x0400183A RID: 6202
		private NativeMethods.ITransactionJoin _value;
	}
}
