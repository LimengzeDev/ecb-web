using System;

namespace System.Xml.Serialization
{
	// Token: 0x020001B8 RID: 440
	public struct XmlDeserializationEvents
	{
		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x06001E78 RID: 7800 RVA: 0x000A7D31 File Offset: 0x000A5F31
		// (set) Token: 0x06001E79 RID: 7801 RVA: 0x000A7D39 File Offset: 0x000A5F39
		public XmlNodeEventHandler OnUnknownNode
		{
			get
			{
				return this.onUnknownNode;
			}
			set
			{
				this.onUnknownNode = value;
			}
		}

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x06001E7A RID: 7802 RVA: 0x000A7D42 File Offset: 0x000A5F42
		// (set) Token: 0x06001E7B RID: 7803 RVA: 0x000A7D4A File Offset: 0x000A5F4A
		public XmlAttributeEventHandler OnUnknownAttribute
		{
			get
			{
				return this.onUnknownAttribute;
			}
			set
			{
				this.onUnknownAttribute = value;
			}
		}

		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x06001E7C RID: 7804 RVA: 0x000A7D53 File Offset: 0x000A5F53
		// (set) Token: 0x06001E7D RID: 7805 RVA: 0x000A7D5B File Offset: 0x000A5F5B
		public XmlElementEventHandler OnUnknownElement
		{
			get
			{
				return this.onUnknownElement;
			}
			set
			{
				this.onUnknownElement = value;
			}
		}

		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x06001E7E RID: 7806 RVA: 0x000A7D64 File Offset: 0x000A5F64
		// (set) Token: 0x06001E7F RID: 7807 RVA: 0x000A7D6C File Offset: 0x000A5F6C
		public UnreferencedObjectEventHandler OnUnreferencedObject
		{
			get
			{
				return this.onUnreferencedObject;
			}
			set
			{
				this.onUnreferencedObject = value;
			}
		}

		// Token: 0x04000CDB RID: 3291
		private XmlNodeEventHandler onUnknownNode;

		// Token: 0x04000CDC RID: 3292
		private XmlAttributeEventHandler onUnknownAttribute;

		// Token: 0x04000CDD RID: 3293
		private XmlElementEventHandler onUnknownElement;

		// Token: 0x04000CDE RID: 3294
		private UnreferencedObjectEventHandler onUnreferencedObject;

		// Token: 0x04000CDF RID: 3295
		internal object sender;
	}
}
