using System;

namespace OA.Model
{
	// Token: 0x0200000B RID: 11
	[Serializable]
	public class aspnet_SchemaVersions
	{
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x000025F2 File Offset: 0x000007F2
		// (set) Token: 0x060000A5 RID: 165 RVA: 0x000025E9 File Offset: 0x000007E9
		public string Feature
		{
			get
			{
				return this._feature;
			}
			set
			{
				this._feature = value;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x00002603 File Offset: 0x00000803
		// (set) Token: 0x060000A7 RID: 167 RVA: 0x000025FA File Offset: 0x000007FA
		public string CompatibleSchemaVersion
		{
			get
			{
				return this._compatibleschemaversion;
			}
			set
			{
				this._compatibleschemaversion = value;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000AA RID: 170 RVA: 0x00002614 File Offset: 0x00000814
		// (set) Token: 0x060000A9 RID: 169 RVA: 0x0000260B File Offset: 0x0000080B
		public bool IsCurrentVersion
		{
			get
			{
				return this._iscurrentversion;
			}
			set
			{
				this._iscurrentversion = value;
			}
		}

		// Token: 0x0400004E RID: 78
		private string _feature;

		// Token: 0x0400004F RID: 79
		private string _compatibleschemaversion;

		// Token: 0x04000050 RID: 80
		private bool _iscurrentversion;
	}
}
