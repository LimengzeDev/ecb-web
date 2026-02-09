using System;

namespace VRK.Controls
{
	// Token: 0x02000005 RID: 5
	public class CloudItemClickEventArgs : EventArgs
	{
		// Token: 0x06000038 RID: 56 RVA: 0x00002EEE File Offset: 0x000010EE
		internal CloudItemClickEventArgs(CloudItem item)
		{
			this._item = item;
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000039 RID: 57 RVA: 0x00002F00 File Offset: 0x00001100
		public CloudItem Item
		{
			get
			{
				return this._item;
			}
		}

		// Token: 0x04000008 RID: 8
		private CloudItem _item;
	}
}
