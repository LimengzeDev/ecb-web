using System;
using System.Collections;

namespace System.Windows.Forms.ComponentModel.Com2Interop
{
	// Token: 0x020004B3 RID: 1203
	internal class GetAttributesEvent : EventArgs
	{
		// Token: 0x06005117 RID: 20759 RVA: 0x00150251 File Offset: 0x0014E451
		public GetAttributesEvent(ArrayList attrList)
		{
			this.attrList = attrList;
		}

		// Token: 0x06005118 RID: 20760 RVA: 0x00150260 File Offset: 0x0014E460
		public void Add(Attribute attribute)
		{
			this.attrList.Add(attribute);
		}

		// Token: 0x04003450 RID: 13392
		private ArrayList attrList;
	}
}
