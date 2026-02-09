using System;
using NPOI.POIFS.FileSystem;

namespace NPOI.POIFS.Properties
{
	// Token: 0x0200031C RID: 796
	public class DocumentProperty : Property
	{
		// Token: 0x06001E3B RID: 7739 RVA: 0x000691EF File Offset: 0x000673EF
		public DocumentProperty(string name, int size)
		{
			this._document = null;
			base.Name = name;
			this.Size = size;
			base.NodeColor = 1;
			base.PropertyType = 2;
		}

		// Token: 0x06001E3C RID: 7740 RVA: 0x0006921A File Offset: 0x0006741A
		public DocumentProperty(int index, byte[] array, int offset) : base(index, array, offset)
		{
			this._document = null;
		}

		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x06001E3E RID: 7742 RVA: 0x00069235 File Offset: 0x00067435
		// (set) Token: 0x06001E3D RID: 7741 RVA: 0x0006922C File Offset: 0x0006742C
		public POIFSDocument Document
		{
			get
			{
				return this._document;
			}
			set
			{
				this._document = value;
			}
		}

		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x06001E3F RID: 7743 RVA: 0x0006923D File Offset: 0x0006743D
		public override bool IsDirectory
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001E40 RID: 7744 RVA: 0x00069240 File Offset: 0x00067440
		public override void PreWrite()
		{
		}

		// Token: 0x06001E41 RID: 7745 RVA: 0x00069242 File Offset: 0x00067442
		public void UpdateSize(int size)
		{
			this.Size = size;
		}

		// Token: 0x040010F1 RID: 4337
		private POIFSDocument _document;
	}
}
