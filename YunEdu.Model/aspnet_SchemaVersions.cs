using System;

namespace YunEdu.Model
{
	// Token: 0x0200007D RID: 125
	[Serializable]
	public class aspnet_SchemaVersions
	{
		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x06000DD6 RID: 3542 RVA: 0x00009601 File Offset: 0x00008601
		// (set) Token: 0x06000DD5 RID: 3541 RVA: 0x000095F8 File Offset: 0x000085F8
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

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x06000DD8 RID: 3544 RVA: 0x00009612 File Offset: 0x00008612
		// (set) Token: 0x06000DD7 RID: 3543 RVA: 0x00009609 File Offset: 0x00008609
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

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x06000DDA RID: 3546 RVA: 0x00009623 File Offset: 0x00008623
		// (set) Token: 0x06000DD9 RID: 3545 RVA: 0x0000961A File Offset: 0x0000861A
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

		// Token: 0x040006C1 RID: 1729
		private string _feature;

		// Token: 0x040006C2 RID: 1730
		private string _compatibleschemaversion;

		// Token: 0x040006C3 RID: 1731
		private bool _iscurrentversion;
	}
}
