using System;

namespace System.ComponentModel.Design.Data
{
	// Token: 0x02000203 RID: 515
	public abstract class DesignerDataView : DesignerDataTableBase
	{
		// Token: 0x06001355 RID: 4949 RVA: 0x0006F3A4 File Offset: 0x0006D5A4
		protected DesignerDataView(string name) : base(name)
		{
		}

		// Token: 0x06001356 RID: 4950 RVA: 0x0006F3AD File Offset: 0x0006D5AD
		protected DesignerDataView(string name, string owner) : base(name, owner)
		{
		}
	}
}
