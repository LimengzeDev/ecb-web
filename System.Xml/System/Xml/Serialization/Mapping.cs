using System;

namespace System.Xml.Serialization
{
	// Token: 0x0200014C RID: 332
	internal abstract class Mapping
	{
		// Token: 0x06001752 RID: 5970 RVA: 0x00067921 File Offset: 0x00065B21
		internal Mapping()
		{
		}

		// Token: 0x06001753 RID: 5971 RVA: 0x00067929 File Offset: 0x00065B29
		protected Mapping(Mapping mapping)
		{
			this.isSoap = mapping.isSoap;
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06001754 RID: 5972 RVA: 0x0006793D File Offset: 0x00065B3D
		// (set) Token: 0x06001755 RID: 5973 RVA: 0x00067945 File Offset: 0x00065B45
		internal bool IsSoap
		{
			get
			{
				return this.isSoap;
			}
			set
			{
				this.isSoap = value;
			}
		}

		// Token: 0x04000AD4 RID: 2772
		private bool isSoap;
	}
}
