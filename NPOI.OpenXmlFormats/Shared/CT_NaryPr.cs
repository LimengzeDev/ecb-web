using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001D9 RID: 473
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_NaryPr
	{
		// Token: 0x0600116D RID: 4461 RVA: 0x00028564 File Offset: 0x00026764
		public static CT_NaryPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_NaryPr ct_NaryPr = new CT_NaryPr();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "chr")
				{
					ct_NaryPr.chr = CT_Char.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "limLoc")
				{
					ct_NaryPr.limLoc = CT_LimLoc.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "grow")
				{
					ct_NaryPr.grow = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "subHide")
				{
					ct_NaryPr.subHide = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "supHide")
				{
					ct_NaryPr.supHide = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ctrlPr")
				{
					ct_NaryPr.ctrlPr = CT_CtrlPr.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_NaryPr;
		}

		// Token: 0x0600116E RID: 4462 RVA: 0x00028694 File Offset: 0x00026894
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.chr != null)
			{
				this.chr.Write(sw, "chr");
			}
			if (this.limLoc != null)
			{
				this.limLoc.Write(sw, "limLoc");
			}
			if (this.grow != null)
			{
				this.grow.Write(sw, "grow");
			}
			if (this.subHide != null)
			{
				this.subHide.Write(sw, "subHide");
			}
			if (this.supHide != null)
			{
				this.supHide.Write(sw, "supHide");
			}
			if (this.ctrlPr != null)
			{
				this.ctrlPr.Write(sw, "ctrlPr");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x0600116F RID: 4463 RVA: 0x00028764 File Offset: 0x00026964
		// (set) Token: 0x06001170 RID: 4464 RVA: 0x0002876C File Offset: 0x0002696C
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

		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x06001171 RID: 4465 RVA: 0x00028775 File Offset: 0x00026975
		// (set) Token: 0x06001172 RID: 4466 RVA: 0x0002877D File Offset: 0x0002697D
		[XmlElement(Order = 1)]
		public CT_LimLoc limLoc
		{
			get
			{
				return this.limLocField;
			}
			set
			{
				this.limLocField = value;
			}
		}

		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x06001173 RID: 4467 RVA: 0x00028786 File Offset: 0x00026986
		// (set) Token: 0x06001174 RID: 4468 RVA: 0x0002878E File Offset: 0x0002698E
		[XmlElement(Order = 2)]
		public CT_OnOff grow
		{
			get
			{
				return this.growField;
			}
			set
			{
				this.growField = value;
			}
		}

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x06001175 RID: 4469 RVA: 0x00028797 File Offset: 0x00026997
		// (set) Token: 0x06001176 RID: 4470 RVA: 0x0002879F File Offset: 0x0002699F
		[XmlElement(Order = 3)]
		public CT_OnOff subHide
		{
			get
			{
				return this.subHideField;
			}
			set
			{
				this.subHideField = value;
			}
		}

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x06001177 RID: 4471 RVA: 0x000287A8 File Offset: 0x000269A8
		// (set) Token: 0x06001178 RID: 4472 RVA: 0x000287B0 File Offset: 0x000269B0
		[XmlElement(Order = 4)]
		public CT_OnOff supHide
		{
			get
			{
				return this.supHideField;
			}
			set
			{
				this.supHideField = value;
			}
		}

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x06001179 RID: 4473 RVA: 0x000287B9 File Offset: 0x000269B9
		// (set) Token: 0x0600117A RID: 4474 RVA: 0x000287C1 File Offset: 0x000269C1
		[XmlElement(Order = 5)]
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

		// Token: 0x040009C3 RID: 2499
		private CT_Char chrField;

		// Token: 0x040009C4 RID: 2500
		private CT_LimLoc limLocField;

		// Token: 0x040009C5 RID: 2501
		private CT_OnOff growField;

		// Token: 0x040009C6 RID: 2502
		private CT_OnOff subHideField;

		// Token: 0x040009C7 RID: 2503
		private CT_OnOff supHideField;

		// Token: 0x040009C8 RID: 2504
		private CT_CtrlPr ctrlPrField;
	}
}
