using System;

namespace System.Windows.Forms
{
	// Token: 0x020002BE RID: 702
	public class ListControlConvertEventArgs : ConvertEventArgs
	{
		// Token: 0x0600295D RID: 10589 RVA: 0x000C0697 File Offset: 0x000BE897
		public ListControlConvertEventArgs(object value, Type desiredType, object listItem) : base(value, desiredType)
		{
			this.listItem = listItem;
		}

		// Token: 0x17000A02 RID: 2562
		// (get) Token: 0x0600295E RID: 10590 RVA: 0x000C06A8 File Offset: 0x000BE8A8
		public object ListItem
		{
			get
			{
				return this.listItem;
			}
		}

		// Token: 0x040011DF RID: 4575
		private object listItem;
	}
}
