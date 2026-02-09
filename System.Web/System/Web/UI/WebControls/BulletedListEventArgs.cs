using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000382 RID: 898
	public class BulletedListEventArgs : EventArgs
	{
		// Token: 0x060029EC RID: 10732 RVA: 0x00087B09 File Offset: 0x00085D09
		public BulletedListEventArgs(int index)
		{
			this._index = index;
		}

		// Token: 0x17000BA7 RID: 2983
		// (get) Token: 0x060029ED RID: 10733 RVA: 0x00087B18 File Offset: 0x00085D18
		public int Index
		{
			get
			{
				return this._index;
			}
		}

		// Token: 0x04001E80 RID: 7808
		private int _index;
	}
}
