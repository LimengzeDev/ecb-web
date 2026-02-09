using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001CD RID: 461
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[Serializable]
	public class CT_GroupChrPr
	{
		// Token: 0x06001111 RID: 4369 RVA: 0x000275DC File Offset: 0x000257DC
		public static CT_GroupChrPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_GroupChrPr ct_GroupChrPr = new CT_GroupChrPr();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "chr")
				{
					ct_GroupChrPr.chr = CT_Char.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pos")
				{
					ct_GroupChrPr.pos = CT_TopBot.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "vertJc")
				{
					ct_GroupChrPr.vertJc = CT_TopBot.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ctrlPr")
				{
					ct_GroupChrPr.ctrlPr = CT_CtrlPr.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_GroupChrPr;
		}

		// Token: 0x06001112 RID: 4370 RVA: 0x000276C4 File Offset: 0x000258C4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.chr != null)
			{
				this.chr.Write(sw, "chr");
			}
			if (this.pos != null)
			{
				this.pos.Write(sw, "pos");
			}
			if (this.vertJc != null)
			{
				this.vertJc.Write(sw, "vertJc");
			}
			if (this.ctrlPr != null)
			{
				this.ctrlPr.Write(sw, "ctrlPr");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x06001113 RID: 4371 RVA: 0x00027762 File Offset: 0x00025962
		// (set) Token: 0x06001114 RID: 4372 RVA: 0x0002776A File Offset: 0x0002596A
		[XmlElement(Order = 0)]
		public CT_Char chr
		{
			get
			{
				return this.chrField;
			}
			set
			{
				this.chrField = value;
			}
		}

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x06001115 RID: 4373 RVA: 0x00027773 File Offset: 0x00025973
		// (set) Token: 0x06001116 RID: 4374 RVA: 0x0002777B File Offset: 0x0002597B
		[XmlElement(Order = 1)]
		public CT_TopBot pos
		{
			get
			{
				return this.posField;
			}
			set
			{
				this.posField = value;
			}
		}

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x06001117 RID: 4375 RVA: 0x00027784 File Offset: 0x00025984
		// (set) Token: 0x06001118 RID: 4376 RVA: 0x0002778C File Offset: 0x0002598C
		[XmlElement(Order = 2)]
		public CT_TopBot vertJc
		{
			get
			{
				return this.vertJcField;
			}
			set
			{
				this.vertJcField = value;
			}
		}

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x06001119 RID: 4377 RVA: 0x00027795 File Offset: 0x00025995
		// (set) Token: 0x0600111A RID: 4378 RVA: 0x0002779D File Offset: 0x0002599D
		[XmlElement(Order = 3)]
		public CT_CtrlPr ctrlPr
		{
			get
			{
				return this.ctrlPrField;
			}
			set
			{
				this.ctrlPrField = value;
			}
		}

		// Token: 0x040009A5 RID: 2469
		private CT_Char chrField;

		// Token: 0x040009A6 RID: 2470
		private CT_TopBot posField;

		// Token: 0x040009A7 RID: 2471
		private CT_TopBot vertJcField;

		// Token: 0x040009A8 RID: 2472
		private CT_CtrlPr ctrlPrField;
	}
}
