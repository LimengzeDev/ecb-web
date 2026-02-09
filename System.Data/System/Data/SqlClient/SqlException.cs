using System;
using System.Collections;
using System.ComponentModel;
using System.Data.Common;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;

namespace System.Data.SqlClient
{
	// Token: 0x020001CF RID: 463
	[Serializable]
	public sealed class SqlException : DbException
	{
		// Token: 0x06001D30 RID: 7472 RVA: 0x000CFDD8 File Offset: 0x000CF1D8
		private SqlException(string message, SqlErrorCollection errorCollection, Exception innerException, Guid conId) : base(message, innerException)
		{
			base.HResult = -2146232060;
			this._errors = errorCollection;
			this._clientConnectionId = conId;
		}

		// Token: 0x06001D31 RID: 7473 RVA: 0x000CFE14 File Offset: 0x000CF214
		private SqlException(SerializationInfo si, StreamingContext sc) : base(si, sc)
		{
			this._errors = (SqlErrorCollection)si.GetValue("Errors", typeof(SqlErrorCollection));
			base.HResult = -2146232060;
			foreach (SerializationEntry serializationEntry in si)
			{
				if ("ClientConnectionId" == serializationEntry.Name)
				{
					this._clientConnectionId = (Guid)serializationEntry.Value;
					return;
				}
			}
		}

		// Token: 0x06001D32 RID: 7474 RVA: 0x000CFEA0 File Offset: 0x000CF2A0
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		public override void GetObjectData(SerializationInfo si, StreamingContext context)
		{
			if (si == null)
			{
				throw new ArgumentNullException("si");
			}
			si.AddValue("Errors", this._errors, typeof(SqlErrorCollection));
			si.AddValue("ClientConnectionId", this._clientConnectionId, typeof(Guid));
			base.GetObjectData(si, context);
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06001D33 RID: 7475 RVA: 0x000CFF00 File Offset: 0x000CF300
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public SqlErrorCollection Errors
		{
			get
			{
				if (this._errors == null)
				{
					this._errors = new SqlErrorCollection();
				}
				return this._errors;
			}
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06001D34 RID: 7476 RVA: 0x000CFF28 File Offset: 0x000CF328
		public Guid ClientConnectionId
		{
			get
			{
				return this._clientConnectionId;
			}
		}

		// Token: 0x06001D35 RID: 7477 RVA: 0x000CFF3C File Offset: 0x000CF33C
		private bool ShouldSerializeErrors()
		{
			return this._errors != null && 0 < this._errors.Count;
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x06001D36 RID: 7478 RVA: 0x000CFF64 File Offset: 0x000CF364
		public byte Class
		{
			get
			{
				return this.Errors[0].Class;
			}
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06001D37 RID: 7479 RVA: 0x000CFF84 File Offset: 0x000CF384
		public int LineNumber
		{
			get
			{
				return this.Errors[0].LineNumber;
			}
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06001D38 RID: 7480 RVA: 0x000CFFA4 File Offset: 0x000CF3A4
		public int Number
		{
			get
			{
				return this.Errors[0].Number;
			}
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06001D39 RID: 7481 RVA: 0x000CFFC4 File Offset: 0x000CF3C4
		public string Procedure
		{
			get
			{
				return this.Errors[0].Procedure;
			}
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06001D3A RID: 7482 RVA: 0x000CFFE4 File Offset: 0x000CF3E4
		public string Server
		{
			get
			{
				return this.Errors[0].Server;
			}
		}

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06001D3B RID: 7483 RVA: 0x000D0004 File Offset: 0x000CF404
		public byte State
		{
			get
			{
				return this.Errors[0].State;
			}
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06001D3C RID: 7484 RVA: 0x000D0024 File Offset: 0x000CF424
		public override string Source
		{
			get
			{
				return this.Errors[0].Source;
			}
		}

		// Token: 0x06001D3D RID: 7485 RVA: 0x000D0044 File Offset: 0x000CF444
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(base.ToString());
			stringBuilder.AppendLine();
			stringBuilder.AppendFormat(SQLMessage.ExClientConnectionId(), this._clientConnectionId);
			if (this.Number != 0)
			{
				stringBuilder.AppendLine();
				stringBuilder.AppendFormat(SQLMessage.ExErrorNumberStateClass(), this.Number, this.State, this.Class);
			}
			if (this.Data.Contains("OriginalClientConnectionId"))
			{
				stringBuilder.AppendLine();
				stringBuilder.AppendFormat(SQLMessage.ExOriginalClientConnectionId(), this.Data["OriginalClientConnectionId"]);
			}
			if (this.Data.Contains("RoutingDestination"))
			{
				stringBuilder.AppendLine();
				stringBuilder.AppendFormat(SQLMessage.ExRoutingDestination(), this.Data["RoutingDestination"]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06001D3E RID: 7486 RVA: 0x000D0128 File Offset: 0x000CF528
		internal static SqlException CreateException(SqlErrorCollection errorCollection, string serverVersion)
		{
			return SqlException.CreateException(errorCollection, serverVersion, Guid.Empty, null);
		}

		// Token: 0x06001D3F RID: 7487 RVA: 0x000D0144 File Offset: 0x000CF544
		internal static SqlException CreateException(SqlErrorCollection errorCollection, string serverVersion, SqlInternalConnectionTds internalConnection, Exception innerException = null)
		{
			Guid conId = (internalConnection == null) ? Guid.Empty : internalConnection._clientConnectionId;
			SqlException ex = SqlException.CreateException(errorCollection, serverVersion, conId, innerException);
			if (internalConnection != null)
			{
				if (internalConnection.OriginalClientConnectionId != Guid.Empty && internalConnection.OriginalClientConnectionId != internalConnection.ClientConnectionId)
				{
					ex.Data.Add("OriginalClientConnectionId", internalConnection.OriginalClientConnectionId);
				}
				if (!string.IsNullOrEmpty(internalConnection.RoutingDestination))
				{
					ex.Data.Add("RoutingDestination", internalConnection.RoutingDestination);
				}
			}
			return ex;
		}

		// Token: 0x06001D40 RID: 7488 RVA: 0x000D01D4 File Offset: 0x000CF5D4
		internal static SqlException CreateException(SqlErrorCollection errorCollection, string serverVersion, Guid conId, Exception innerException = null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < errorCollection.Count; i++)
			{
				if (i > 0)
				{
					stringBuilder.Append(Environment.NewLine);
				}
				stringBuilder.Append(errorCollection[i].Message);
			}
			if (innerException == null && errorCollection[0].Win32ErrorCode != 0 && errorCollection[0].Win32ErrorCode != -1)
			{
				innerException = new Win32Exception(errorCollection[0].Win32ErrorCode);
			}
			SqlException ex = new SqlException(stringBuilder.ToString(), errorCollection, innerException, conId);
			ex.Data.Add("HelpLink.ProdName", "Microsoft SQL Server");
			if (!ADP.IsEmpty(serverVersion))
			{
				ex.Data.Add("HelpLink.ProdVer", serverVersion);
			}
			ex.Data.Add("HelpLink.EvtSrc", "MSSQLServer");
			ex.Data.Add("HelpLink.EvtID", errorCollection[0].Number.ToString(CultureInfo.InvariantCulture));
			ex.Data.Add("HelpLink.BaseHelpUrl", "http://go.microsoft.com/fwlink");
			ex.Data.Add("HelpLink.LinkId", "20476");
			return ex;
		}

		// Token: 0x06001D41 RID: 7489 RVA: 0x000D02F4 File Offset: 0x000CF6F4
		internal SqlException InternalClone()
		{
			SqlException ex = new SqlException(this.Message, this._errors, base.InnerException, this._clientConnectionId);
			if (this.Data != null)
			{
				foreach (object obj in this.Data)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					ex.Data.Add(dictionaryEntry.Key, dictionaryEntry.Value);
				}
			}
			ex._doNotReconnect = this._doNotReconnect;
			return ex;
		}

		// Token: 0x040010B6 RID: 4278
		private const string OriginalClientConnectionIdKey = "OriginalClientConnectionId";

		// Token: 0x040010B7 RID: 4279
		private const string RoutingDestinationKey = "RoutingDestination";

		// Token: 0x040010B8 RID: 4280
		private SqlErrorCollection _errors;

		// Token: 0x040010B9 RID: 4281
		[OptionalField(VersionAdded = 4)]
		private Guid _clientConnectionId = Guid.Empty;

		// Token: 0x040010BA RID: 4282
		internal bool _doNotReconnect;
	}
}
