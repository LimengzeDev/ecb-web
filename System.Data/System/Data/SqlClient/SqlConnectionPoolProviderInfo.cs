using System;
using System.Data.ProviderBase;

namespace System.Data.SqlClient
{
	// Token: 0x020001BD RID: 445
	internal sealed class SqlConnectionPoolProviderInfo : DbConnectionPoolProviderInfo
	{
		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06001AF2 RID: 6898 RVA: 0x000BF41C File Offset: 0x000BE81C
		// (set) Token: 0x06001AF3 RID: 6899 RVA: 0x000BF430 File Offset: 0x000BE830
		internal string InstanceName
		{
			get
			{
				return this._instanceName;
			}
			set
			{
				this._instanceName = value;
			}
		}

		// Token: 0x04000F9A RID: 3994
		private string _instanceName;
	}
}
