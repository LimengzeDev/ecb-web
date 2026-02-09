using System;
using NPOI.POIFS.Storage;

namespace NPOI.POIFS.Properties
{
	// Token: 0x02000320 RID: 800
	public class RootProperty : DirectoryProperty
	{
		// Token: 0x06001E4B RID: 7755 RVA: 0x00069452 File Offset: 0x00067652
		public RootProperty() : base("Root Entry")
		{
			base.NodeColor = 1;
			base.PropertyType = 5;
			base.StartBlock = -2;
		}

		// Token: 0x06001E4C RID: 7756 RVA: 0x00069475 File Offset: 0x00067675
		public RootProperty(int index, byte[] array, int offset) : base(index, array, offset)
		{
		}

		// Token: 0x170008E4 RID: 2276
		// (set) Token: 0x06001E4D RID: 7757 RVA: 0x00069480 File Offset: 0x00067680
		public override int Size
		{
			set
			{
				base.Size = SmallDocumentBlock.CalcSize(value);
			}
		}

		// Token: 0x040010FB RID: 4347
		private const string NAME = "Root Entry";
	}
}
