using System;
using System.Data.Common;
using System.Runtime.Serialization;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000044 RID: 68
	[Serializable]
	public sealed class MySqlException : DbException
	{
		// Token: 0x060003B5 RID: 949 RVA: 0x000188DE File Offset: 0x000178DE
		internal MySqlException()
		{
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x000188E6 File Offset: 0x000178E6
		internal MySqlException(string msg) : base(msg)
		{
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x000188EF File Offset: 0x000178EF
		internal MySqlException(string msg, Exception ex) : base(msg, ex)
		{
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x000188F9 File Offset: 0x000178F9
		internal MySqlException(string msg, bool isFatal, Exception inner) : base(msg, inner)
		{
			this.isFatal = isFatal;
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x0001890A File Offset: 0x0001790A
		internal MySqlException(string msg, int errno, Exception inner) : this(msg, inner)
		{
			this.errorCode = errno;
			this.Data.Add("Server Error Code", errno);
		}

		// Token: 0x060003BA RID: 954 RVA: 0x00018931 File Offset: 0x00017931
		internal MySqlException(string msg, int errno) : this(msg, errno, null)
		{
		}

		// Token: 0x060003BB RID: 955 RVA: 0x0001893C File Offset: 0x0001793C
		private MySqlException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060003BC RID: 956 RVA: 0x00018946 File Offset: 0x00017946
		public int Number
		{
			get
			{
				return this.errorCode;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060003BD RID: 957 RVA: 0x0001894E File Offset: 0x0001794E
		internal bool IsFatal
		{
			get
			{
				return this.isFatal;
			}
		}

		// Token: 0x040002DC RID: 732
		private int errorCode;

		// Token: 0x040002DD RID: 733
		private bool isFatal;
	}
}
