using System;
using System.Collections;

namespace System.Xml
{
	// Token: 0x020000FF RID: 255
	internal class XmlChildNodes : XmlNodeList
	{
		// Token: 0x06001194 RID: 4500 RVA: 0x0004A243 File Offset: 0x00048443
		public XmlChildNodes(XmlNode container)
		{
			this.container = container;
		}

		// Token: 0x06001195 RID: 4501 RVA: 0x0004A254 File Offset: 0x00048454
		public override XmlNode Item(int i)
		{
			if (i < 0)
			{
				return null;
			}
			XmlNode xmlNode = this.container.FirstChild;
			while (xmlNode != null)
			{
				if (i == 0)
				{
					return xmlNode;
				}
				xmlNode = xmlNode.NextSibling;
				i--;
			}
			return null;
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06001196 RID: 4502 RVA: 0x0004A28C File Offset: 0x0004848C
		public override int Count
		{
			get
			{
				int num = 0;
				for (XmlNode xmlNode = this.container.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
				{
					num++;
				}
				return num;
			}
		}

		// Token: 0x06001197 RID: 4503 RVA: 0x0004A2B8 File Offset: 0x000484B8
		public override IEnumerator GetEnumerator()
		{
			if (this.container.FirstChild == null)
			{
				return XmlDocument.EmptyEnumerator;
			}
			return new XmlChildEnumerator(this.container);
		}

		// Token: 0x040004D5 RID: 1237
		private XmlNode container;
	}
}
