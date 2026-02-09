using System;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x02000324 RID: 804
	[ComVisible(true)]
	public class PropertyValueChangedEventArgs : EventArgs
	{
		// Token: 0x06003204 RID: 12804 RVA: 0x000EA199 File Offset: 0x000E8399
		public PropertyValueChangedEventArgs(GridItem changedItem, object oldValue)
		{
			this.changedItem = changedItem;
			this.oldValue = oldValue;
		}

		// Token: 0x17000C68 RID: 3176
		// (get) Token: 0x06003205 RID: 12805 RVA: 0x000EA1AF File Offset: 0x000E83AF
		public GridItem ChangedItem
		{
			get
			{
				return this.changedItem;
			}
		}

		// Token: 0x17000C69 RID: 3177
		// (get) Token: 0x06003206 RID: 12806 RVA: 0x000EA1B7 File Offset: 0x000E83B7
		public object OldValue
		{
			get
			{
				return this.oldValue;
			}
		}

		// Token: 0x04001E31 RID: 7729
		private readonly GridItem changedItem;

		// Token: 0x04001E32 RID: 7730
		private object oldValue;
	}
}
