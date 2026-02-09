using System;

namespace System.Xml
{
	// Token: 0x02000116 RID: 278
	public class XmlNodeChangedEventArgs : EventArgs
	{
		// Token: 0x0600138E RID: 5006 RVA: 0x00051B9A File Offset: 0x0004FD9A
		public XmlNodeChangedEventArgs(XmlNode node, XmlNode oldParent, XmlNode newParent, string oldValue, string newValue, XmlNodeChangedAction action)
		{
			this.node = node;
			this.oldParent = oldParent;
			this.newParent = newParent;
			this.action = action;
			this.oldValue = oldValue;
			this.newValue = newValue;
		}

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x0600138F RID: 5007 RVA: 0x00051BCF File Offset: 0x0004FDCF
		public XmlNodeChangedAction Action
		{
			get
			{
				return this.action;
			}
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06001390 RID: 5008 RVA: 0x00051BD7 File Offset: 0x0004FDD7
		public XmlNode Node
		{
			get
			{
				return this.node;
			}
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06001391 RID: 5009 RVA: 0x00051BDF File Offset: 0x0004FDDF
		public XmlNode OldParent
		{
			get
			{
				return this.oldParent;
			}
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06001392 RID: 5010 RVA: 0x00051BE7 File Offset: 0x0004FDE7
		public XmlNode NewParent
		{
			get
			{
				return this.newParent;
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06001393 RID: 5011 RVA: 0x00051BEF File Offset: 0x0004FDEF
		public string OldValue
		{
			get
			{
				return this.oldValue;
			}
		}

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06001394 RID: 5012 RVA: 0x00051BF7 File Offset: 0x0004FDF7
		public string NewValue
		{
			get
			{
				return this.newValue;
			}
		}

		// Token: 0x0400055E RID: 1374
		private XmlNodeChangedAction action;

		// Token: 0x0400055F RID: 1375
		private XmlNode node;

		// Token: 0x04000560 RID: 1376
		private XmlNode oldParent;

		// Token: 0x04000561 RID: 1377
		private XmlNode newParent;

		// Token: 0x04000562 RID: 1378
		private string oldValue;

		// Token: 0x04000563 RID: 1379
		private string newValue;
	}
}
