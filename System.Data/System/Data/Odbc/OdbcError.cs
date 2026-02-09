using System;

namespace System.Data.Odbc
{
	// Token: 0x0200029B RID: 667
	[Serializable]
	public sealed class OdbcError
	{
		// Token: 0x060028D6 RID: 10454 RVA: 0x00111CC0 File Offset: 0x001110C0
		internal OdbcError(string source, string message, string state, int nativeerror)
		{
			this._source = source;
			this._message = message;
			this._state = state;
			this._nativeerror = nativeerror;
		}

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x060028D7 RID: 10455 RVA: 0x00111CF0 File Offset: 0x001110F0
		public string Message
		{
			get
			{
				if (this._message == null)
				{
					return string.Empty;
				}
				return this._message;
			}
		}

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x060028D8 RID: 10456 RVA: 0x00111D14 File Offset: 0x00111114
		public string SQLState
		{
			get
			{
				return this._state;
			}
		}

		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x060028D9 RID: 10457 RVA: 0x00111D28 File Offset: 0x00111128
		public int NativeError
		{
			get
			{
				return this._nativeerror;
			}
		}

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x060028DA RID: 10458 RVA: 0x00111D3C File Offset: 0x0011113C
		public string Source
		{
			get
			{
				if (this._source == null)
				{
					return string.Empty;
				}
				return this._source;
			}
		}

		// Token: 0x060028DB RID: 10459 RVA: 0x00111D60 File Offset: 0x00111160
		internal void SetSource(string Source)
		{
			this._source = Source;
		}

		// Token: 0x060028DC RID: 10460 RVA: 0x00111D74 File Offset: 0x00111174
		public override string ToString()
		{
			return this.Message;
		}

		// Token: 0x04001A9A RID: 6810
		internal string _message;

		// Token: 0x04001A9B RID: 6811
		internal string _state;

		// Token: 0x04001A9C RID: 6812
		internal int _nativeerror;

		// Token: 0x04001A9D RID: 6813
		internal string _source;
	}
}
