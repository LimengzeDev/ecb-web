using System;
using NPOI.POIFS.Storage;

namespace NPOI.POIFS.Properties
{
	// Token: 0x0200034D RID: 845
	public class RootProperty : DirectoryProperty
	{
		// Token: 0x06001FB5 RID: 8117 RVA: 0x0005BEBF File Offset: 0x0005A0BF
		public RootProperty() : base("Root Entry")
		{
			base.NodeColor = 1;
			base.PropertyType = 5;
			base.StartBlock = -2;
		}

		// Token: 0x06001FB6 RID: 8118 RVA: 0x0005BEE2 File Offset: 0x0005A0E2
		public RootProperty(int index, byte[] array, int offset) : base(index, array, offset)
		{
		}

		// Token: 0x17000919 RID: 2329
		// (set) Token: 0x06001FB7 RID: 8119 RVA: 0x0005BEED File Offset: 0x0005A0ED
		public override int Size
		{
			set
			{
				base.Size = SmallDocumentBlock.CalcSize(value);
			}
		}
	}
}
