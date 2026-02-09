using System;

namespace System.Data.ProviderBase
{
	// Token: 0x020002C9 RID: 713
	internal sealed class DbConnectionPoolGroupOptions
	{
		// Token: 0x06002B1C RID: 11036 RVA: 0x0011C344 File Offset: 0x0011B744
		public DbConnectionPoolGroupOptions(bool poolByIdentity, int minPoolSize, int maxPoolSize, int creationTimeout, int loadBalanceTimeout, bool hasTransactionAffinity)
		{
			this._poolByIdentity = poolByIdentity;
			this._minPoolSize = minPoolSize;
			this._maxPoolSize = maxPoolSize;
			this._creationTimeout = creationTimeout;
			if (loadBalanceTimeout != 0)
			{
				this._loadBalanceTimeout = new TimeSpan(0, 0, loadBalanceTimeout);
				this._useLoadBalancing = true;
			}
			this._hasTransactionAffinity = hasTransactionAffinity;
		}

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x06002B1D RID: 11037 RVA: 0x0011C398 File Offset: 0x0011B798
		public int CreationTimeout
		{
			get
			{
				return this._creationTimeout;
			}
		}

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x06002B1E RID: 11038 RVA: 0x0011C3AC File Offset: 0x0011B7AC
		public bool HasTransactionAffinity
		{
			get
			{
				return this._hasTransactionAffinity;
			}
		}

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x06002B1F RID: 11039 RVA: 0x0011C3C0 File Offset: 0x0011B7C0
		public TimeSpan LoadBalanceTimeout
		{
			get
			{
				return this._loadBalanceTimeout;
			}
		}

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x06002B20 RID: 11040 RVA: 0x0011C3D4 File Offset: 0x0011B7D4
		public int MaxPoolSize
		{
			get
			{
				return this._maxPoolSize;
			}
		}

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x06002B21 RID: 11041 RVA: 0x0011C3E8 File Offset: 0x0011B7E8
		public int MinPoolSize
		{
			get
			{
				return this._minPoolSize;
			}
		}

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x06002B22 RID: 11042 RVA: 0x0011C3FC File Offset: 0x0011B7FC
		public bool PoolByIdentity
		{
			get
			{
				return this._poolByIdentity;
			}
		}

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x06002B23 RID: 11043 RVA: 0x0011C410 File Offset: 0x0011B810
		public bool UseLoadBalancing
		{
			get
			{
				return this._useLoadBalancing;
			}
		}

		// Token: 0x04001B88 RID: 7048
		private readonly bool _poolByIdentity;

		// Token: 0x04001B89 RID: 7049
		private readonly int _minPoolSize;

		// Token: 0x04001B8A RID: 7050
		private readonly int _maxPoolSize;

		// Token: 0x04001B8B RID: 7051
		private readonly int _creationTimeout;

		// Token: 0x04001B8C RID: 7052
		private readonly TimeSpan _loadBalanceTimeout;

		// Token: 0x04001B8D RID: 7053
		private readonly bool _hasTransactionAffinity;

		// Token: 0x04001B8E RID: 7054
		private readonly bool _useLoadBalancing;
	}
}
