using System;
using System.Text;

namespace System.Data.Odbc
{
	// Token: 0x020002A2 RID: 674
	public sealed class OdbcInfoMessageEventArgs : EventArgs
	{
		// Token: 0x06002905 RID: 10501 RVA: 0x001124E8 File Offset: 0x001118E8
		internal OdbcInfoMessageEventArgs(OdbcErrorCollection errors)
		{
			this._errors = errors;
		}

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x06002906 RID: 10502 RVA: 0x00112504 File Offset: 0x00111904
		public OdbcErrorCollection Errors
		{
			get
			{
				return this._errors;
			}
		}

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x06002907 RID: 10503 RVA: 0x00112518 File Offset: 0x00111918
		public string Message
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (object obj in this.Errors)
				{
					OdbcError odbcError = (OdbcError)obj;
					if (0 < stringBuilder.Length)
					{
						stringBuilder.Append(Environment.NewLine);
					}
					stringBuilder.Append(odbcError.Message);
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x06002908 RID: 10504 RVA: 0x001125A4 File Offset: 0x001119A4
		public override string ToString()
		{
			return this.Message;
		}

		// Token: 0x04001AA4 RID: 6820
		private OdbcErrorCollection _errors;
	}
}
