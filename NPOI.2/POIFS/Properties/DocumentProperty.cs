using System;
using NPOI.POIFS.FileSystem;

namespace NPOI.POIFS.Properties
{
	// Token: 0x0200034E RID: 846
	public class DocumentProperty : Property
	{
		// Token: 0x06001FB8 RID: 8120 RVA: 0x0005BEFB File Offset: 0x0005A0FB
		public override void Dispose()
		{
			this._document = null;
		}

		// Token: 0x06001FB9 RID: 8121 RVA: 0x0005BF04 File Offset: 0x0005A104
		public DocumentProperty(string name, int size)
		{
			this._document = null;
			base.Name = name;
			this.Size = size;
			base.NodeColor = 1;
			base.PropertyType = 2;
		}

		// Token: 0x06001FBA RID: 8122 RVA: 0x0005BF2F File Offset: 0x0005A12F
		public DocumentProperty(int index, byte[] array, int offset) : base(index, array, offset)
		{
			this._document = null;
		}

		// Token: 0x1700091A RID: 2330
		// (get) Token: 0x06001FBC RID: 8124 RVA: 0x0005BF4A File Offset: 0x0005A14A
		// (set) Token: 0x06001FBB RID: 8123 RVA: 0x0005BF41 File Offset: 0x0005A141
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

		// Token: 0x1700091B RID: 2331
		// (get) Token: 0x06001FBD RID: 8125 RVA: 0x0005BF52 File Offset: 0x0005A152
		public override bool IsDirectory
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001FBE RID: 8126 RVA: 0x0005BF55 File Offset: 0x0005A155
		public override void PreWrite()
		{
		}

		// Token: 0x04000F5C RID: 3932
		private POIFSDocument _document;
	}
}
