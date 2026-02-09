using System;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x0200018F RID: 399
	public class DataGridViewBindingCompleteEventArgs : EventArgs
	{
		// Token: 0x060019AE RID: 6574 RVA: 0x0007FC53 File Offset: 0x0007DE53
		public DataGridViewBindingCompleteEventArgs(ListChangedType listChangedType)
		{
			this.listChangedType = listChangedType;
		}

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x060019AF RID: 6575 RVA: 0x0007FC62 File Offset: 0x0007DE62
		public ListChangedType ListChangedType
		{
			get
			{
				return this.listChangedType;
			}
		}

		// Token: 0x04000BC9 RID: 3017
		private ListChangedType listChangedType;
	}
}
