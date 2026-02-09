using System;

namespace System.Data.Common
{
	// Token: 0x020002E6 RID: 742
	internal class DbConnectionPoolKey : ICloneable
	{
		// Token: 0x06002EED RID: 12013 RVA: 0x0012AA68 File Offset: 0x00129E68
		internal DbConnectionPoolKey(string connectionString)
		{
			this._connectionString = connectionString;
		}

		// Token: 0x06002EEE RID: 12014 RVA: 0x0012AA84 File Offset: 0x00129E84
		protected DbConnectionPoolKey(DbConnectionPoolKey key)
		{
			this._connectionString = key.ConnectionString;
		}

		// Token: 0x06002EEF RID: 12015 RVA: 0x0012AAA4 File Offset: 0x00129EA4
		object ICloneable.Clone()
		{
			return new DbConnectionPoolKey(this);
		}

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x06002EF0 RID: 12016 RVA: 0x0012AAB8 File Offset: 0x00129EB8
		// (set) Token: 0x06002EF1 RID: 12017 RVA: 0x0012AACC File Offset: 0x00129ECC
		internal virtual string ConnectionString
		{
			get
			{
				return this._connectionString;
			}
			set
			{
				this._connectionString = value;
			}
		}

		// Token: 0x06002EF2 RID: 12018 RVA: 0x0012AAE0 File Offset: 0x00129EE0
		public override bool Equals(object obj)
		{
			if (obj == null || obj.GetType() != typeof(DbConnectionPoolKey))
			{
				return false;
			}
			DbConnectionPoolKey dbConnectionPoolKey = obj as DbConnectionPoolKey;
			return dbConnectionPoolKey != null && this._connectionString == dbConnectionPoolKey._connectionString;
		}

		// Token: 0x06002EF3 RID: 12019 RVA: 0x0012AB28 File Offset: 0x00129F28
		public override int GetHashCode()
		{
			if (this._connectionString != null)
			{
				return this._connectionString.GetHashCode();
			}
			return 0;
		}

		// Token: 0x04001CCF RID: 7375
		private string _connectionString;
	}
}
