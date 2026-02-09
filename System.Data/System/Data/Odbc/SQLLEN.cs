using System;

namespace System.Data.Odbc
{
	// Token: 0x020002AF RID: 687
	internal struct SQLLEN
	{
		// Token: 0x060029C0 RID: 10688 RVA: 0x00115EF0 File Offset: 0x001152F0
		internal SQLLEN(int value)
		{
			this._value = new IntPtr(value);
		}

		// Token: 0x060029C1 RID: 10689 RVA: 0x00115F0C File Offset: 0x0011530C
		internal SQLLEN(long value)
		{
			this._value = new IntPtr(value);
		}

		// Token: 0x060029C2 RID: 10690 RVA: 0x00115F28 File Offset: 0x00115328
		internal SQLLEN(IntPtr value)
		{
			this._value = value;
		}

		// Token: 0x060029C3 RID: 10691 RVA: 0x00115F3C File Offset: 0x0011533C
		public static implicit operator SQLLEN(int value)
		{
			return new SQLLEN(value);
		}

		// Token: 0x060029C4 RID: 10692 RVA: 0x00115F50 File Offset: 0x00115350
		public static explicit operator SQLLEN(long value)
		{
			return new SQLLEN(value);
		}

		// Token: 0x060029C5 RID: 10693 RVA: 0x00115F64 File Offset: 0x00115364
		public static implicit operator int(SQLLEN value)
		{
			long num = value._value.ToInt64();
			return checked((int)num);
		}

		// Token: 0x060029C6 RID: 10694 RVA: 0x00115F80 File Offset: 0x00115380
		public static explicit operator long(SQLLEN value)
		{
			return value._value.ToInt64();
		}

		// Token: 0x060029C7 RID: 10695 RVA: 0x00115F9C File Offset: 0x0011539C
		public long ToInt64()
		{
			return this._value.ToInt64();
		}

		// Token: 0x04001AE1 RID: 6881
		private IntPtr _value;
	}
}
