using System;
using System.Data.Common;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;

namespace System.Data.Odbc
{
	// Token: 0x0200029D RID: 669
	[Serializable]
	public sealed class OdbcException : DbException
	{
		// Token: 0x060028E7 RID: 10471 RVA: 0x00111ED4 File Offset: 0x001112D4
		internal static OdbcException CreateException(OdbcErrorCollection errors, ODBC32.RetCode retcode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in errors)
			{
				OdbcError odbcError = (OdbcError)obj;
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(Environment.NewLine);
				}
				stringBuilder.Append(Res.GetString("Odbc_ExceptionMessage", new object[]
				{
					ODBC32.RetcodeToString(retcode),
					odbcError.SQLState,
					odbcError.Message
				}));
			}
			return new OdbcException(stringBuilder.ToString(), errors);
		}

		// Token: 0x060028E8 RID: 10472 RVA: 0x00111F8C File Offset: 0x0011138C
		internal OdbcException(string message, OdbcErrorCollection errors) : base(message)
		{
			this.odbcErrors = errors;
			base.HResult = -2146232009;
		}

		// Token: 0x060028E9 RID: 10473 RVA: 0x00111FC0 File Offset: 0x001113C0
		private OdbcException(SerializationInfo si, StreamingContext sc) : base(si, sc)
		{
			this._retcode = (ODBC32.RETCODE)si.GetValue("odbcRetcode", typeof(ODBC32.RETCODE));
			this.odbcErrors = (OdbcErrorCollection)si.GetValue("odbcErrors", typeof(OdbcErrorCollection));
			base.HResult = -2146232009;
		}

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x060028EA RID: 10474 RVA: 0x0011202C File Offset: 0x0011142C
		public OdbcErrorCollection Errors
		{
			get
			{
				return this.odbcErrors;
			}
		}

		// Token: 0x060028EB RID: 10475 RVA: 0x00112040 File Offset: 0x00111440
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		public override void GetObjectData(SerializationInfo si, StreamingContext context)
		{
			if (si == null)
			{
				throw new ArgumentNullException("si");
			}
			si.AddValue("odbcRetcode", this._retcode, typeof(ODBC32.RETCODE));
			si.AddValue("odbcErrors", this.odbcErrors, typeof(OdbcErrorCollection));
			base.GetObjectData(si, context);
		}

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x060028EC RID: 10476 RVA: 0x001120A0 File Offset: 0x001114A0
		public override string Source
		{
			get
			{
				if (0 >= this.Errors.Count)
				{
					return "";
				}
				string source = this.Errors[0].Source;
				if (!ADP.IsEmpty(source))
				{
					return source;
				}
				return "";
			}
		}

		// Token: 0x04001A9F RID: 6815
		private OdbcErrorCollection odbcErrors = new OdbcErrorCollection();

		// Token: 0x04001AA0 RID: 6816
		private ODBC32.RETCODE _retcode;
	}
}
