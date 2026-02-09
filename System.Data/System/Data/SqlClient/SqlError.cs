using System;
using System.Runtime.Serialization;

namespace System.Data.SqlClient
{
	// Token: 0x020001CD RID: 461
	[Serializable]
	public sealed class SqlError
	{
		// Token: 0x06001D1B RID: 7451 RVA: 0x000CFB70 File Offset: 0x000CEF70
		internal SqlError(int infoNumber, byte errorState, byte errorClass, string server, string errorMessage, string procedure, int lineNumber, uint win32ErrorCode) : this(infoNumber, errorState, errorClass, server, errorMessage, procedure, lineNumber)
		{
			this.win32ErrorCode = (int)win32ErrorCode;
		}

		// Token: 0x06001D1C RID: 7452 RVA: 0x000CFB98 File Offset: 0x000CEF98
		internal SqlError(int infoNumber, byte errorState, byte errorClass, string server, string errorMessage, string procedure, int lineNumber)
		{
			this.number = infoNumber;
			this.state = errorState;
			this.errorClass = errorClass;
			this.server = server;
			this.message = errorMessage;
			this.procedure = procedure;
			this.lineNumber = lineNumber;
			if (errorClass != 0)
			{
				Bid.Trace("<sc.SqlError.SqlError|ERR> infoNumber=%d, errorState=%d, errorClass=%d, errorMessage='%ls', procedure='%ls', lineNumber=%d\n", infoNumber, (int)errorState, (int)errorClass, errorMessage, (procedure == null) ? "None" : procedure, lineNumber);
			}
			this.win32ErrorCode = 0;
		}

		// Token: 0x06001D1D RID: 7453 RVA: 0x000CFC14 File Offset: 0x000CF014
		public override string ToString()
		{
			return typeof(SqlError).ToString() + ": " + this.message;
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x06001D1E RID: 7454 RVA: 0x000CFC40 File Offset: 0x000CF040
		public string Source
		{
			get
			{
				return this.source;
			}
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x06001D1F RID: 7455 RVA: 0x000CFC54 File Offset: 0x000CF054
		public int Number
		{
			get
			{
				return this.number;
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x06001D20 RID: 7456 RVA: 0x000CFC68 File Offset: 0x000CF068
		public byte State
		{
			get
			{
				return this.state;
			}
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06001D21 RID: 7457 RVA: 0x000CFC7C File Offset: 0x000CF07C
		public byte Class
		{
			get
			{
				return this.errorClass;
			}
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06001D22 RID: 7458 RVA: 0x000CFC90 File Offset: 0x000CF090
		public string Server
		{
			get
			{
				return this.server;
			}
		}

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06001D23 RID: 7459 RVA: 0x000CFCA4 File Offset: 0x000CF0A4
		public string Message
		{
			get
			{
				return this.message;
			}
		}

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06001D24 RID: 7460 RVA: 0x000CFCB8 File Offset: 0x000CF0B8
		public string Procedure
		{
			get
			{
				return this.procedure;
			}
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06001D25 RID: 7461 RVA: 0x000CFCCC File Offset: 0x000CF0CC
		public int LineNumber
		{
			get
			{
				return this.lineNumber;
			}
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06001D26 RID: 7462 RVA: 0x000CFCE0 File Offset: 0x000CF0E0
		internal int Win32ErrorCode
		{
			get
			{
				return this.win32ErrorCode;
			}
		}

		// Token: 0x040010AC RID: 4268
		private string source = ".Net SqlClient Data Provider";

		// Token: 0x040010AD RID: 4269
		private int number;

		// Token: 0x040010AE RID: 4270
		private byte state;

		// Token: 0x040010AF RID: 4271
		private byte errorClass;

		// Token: 0x040010B0 RID: 4272
		[OptionalField(VersionAdded = 2)]
		private string server;

		// Token: 0x040010B1 RID: 4273
		private string message;

		// Token: 0x040010B2 RID: 4274
		private string procedure;

		// Token: 0x040010B3 RID: 4275
		private int lineNumber;

		// Token: 0x040010B4 RID: 4276
		[OptionalField(VersionAdded = 4)]
		private int win32ErrorCode;
	}
}
