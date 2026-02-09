using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001C7 RID: 455
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[Serializable]
	public class CT_EqArrPr
	{
		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x060010DD RID: 4317 RVA: 0x00026CC6 File Offset: 0x00024EC6
		// (set) Token: 0x060010DE RID: 4318 RVA: 0x00026CCE File Offset: 0x00024ECE
		[XmlElement(Order = 0)]
		public CT_YAlign baseJc
		{
			get
			{
				return this.baseJcField;
			}
			set
			{
				this.baseJcField = value;
			}
		}

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x060010DF RID: 4319 RVA: 0x00026CD7 File Offset: 0x00024ED7
		// (set) Token: 0x060010E0 RID: 4320 RVA: 0x00026CDF File Offset: 0x00024EDF
		[XmlElement(Order = 1)]
		public CT_OnOff maxDist
		{
			get
			{
				return this.maxDistField;
			}
			set
			{
				this.maxDistField = value;
			}
		}

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x060010E1 RID: 4321 RVA: 0x00026CE8 File Offset: 0x00024EE8
		// (set) Token: 0x060010E2 RID: 4322 RVA: 0x00026CF0 File Offset: 0x00024EF0
		[XmlElement(Order = 2)]
		public CT_OnOff objDist
		{
			get
			{
				return this.objDistField;
			}
			set
			{
				this.objDistField = value;
			}
		}

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x060010E3 RID: 4323 RVA: 0x00026CF9 File Offset: 0x00024EF9
		// (set) Token: 0x060010E4 RID: 4324 RVA: 0x00026D01 File Offset: 0x00024F01
		[XmlElement(Order = 3)]
		public CT_SpacingRule rSpRule
		{
			get
			{
				return this.rSpRuleField;
			}
			set
			{
				this.rSpRuleField = value;
			}
		}

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x060010E5 RID: 4325 RVA: 0x00026D0A File Offset: 0x00024F0A
		// (set) Token: 0x060010E6 RID: 4326 RVA: 0x00026D12 File Offset: 0x00024F12
		[XmlElement(Order = 4)]
		public CT_UnSignedInteger rSp
		{
			get
			{
				return this.rSpField;
			}
			set
			{
				this.rSpField = value;
			}
		}

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x060010E7 RID: 4327 RVA: 0x00026D1B File Offset: 0x00024F1B
		// (set) Token: 0x060010E8 RID: 4328 RVA: 0x00026D23 File Offset: 0x00024F23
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

		// Token: 0x060010E9 RID: 4329 RVA: 0x00026D2C File Offset: 0x00024F2C
		public static CT_EqArrPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_EqArrPr ct_EqArrPr = new CT_EqArrPr();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "baseJc")
				{
					ct_EqArrPr.baseJc = CT_YAlign.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "maxDist")
				{
					ct_EqArrPr.maxDist = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "objDist")
				{
					ct_EqArrPr.objDist = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "rSpRule")
				{
					ct_EqArrPr.rSpRule = CT_SpacingRule.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "rSp")
				{
					ct_EqArrPr.rSp = CT_UnSignedInteger.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ctrlPr")
				{
					ct_EqArrPr.ctrlPr = CT_CtrlPr.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_EqArrPr;
		}

		// Token: 0x060010EA RID: 4330 RVA: 0x00026E5C File Offset: 0x0002505C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.baseJc != null)
			{
				this.baseJc.Write(sw, "baseJc");
			}
			if (this.maxDist != null)
			{
				this.maxDist.Write(sw, "maxDist");
			}
			if (this.objDist != null)
			{
				this.objDist.Write(sw, "objDist");
			}
			if (this.rSpRule != null)
			{
				this.rSpRule.Write(sw, "rSpRule");
			}
			if (this.rSp != null)
			{
				this.rSp.Write(sw, "rSp");
			}
			if (this.ctrlPr != null)
			{
				this.ctrlPr.Write(sw, "ctrlPr");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x04000994 RID: 2452
		private CT_YAlign baseJcField;

		// Token: 0x04000995 RID: 2453
		private CT_OnOff maxDistField;

		// Token: 0x04000996 RID: 2454
		private CT_OnOff objDistField;

		// Token: 0x04000997 RID: 2455
		private CT_SpacingRule rSpRuleField;

		// Token: 0x04000998 RID: 2456
		private CT_UnSignedInteger rSpField;

		// Token: 0x04000999 RID: 2457
		private CT_CtrlPr ctrlPrField;
	}
}
