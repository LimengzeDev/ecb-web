using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001D6 RID: 470
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_MPr
	{
		// Token: 0x0600114E RID: 4430 RVA: 0x00028008 File Offset: 0x00026208
		public static CT_MPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_MPr ct_MPr = new CT_MPr();
			ct_MPr.mcs = new List<CT_MC>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "baseJc")
				{
					ct_MPr.baseJc = CT_YAlign.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "plcHide")
				{
					ct_MPr.plcHide = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "rSpRule")
				{
					ct_MPr.rSpRule = CT_SpacingRule.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cGpRule")
				{
					ct_MPr.cGpRule = CT_SpacingRule.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "rSp")
				{
					ct_MPr.rSp = CT_UnSignedInteger.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cSp")
				{
					ct_MPr.cSp = CT_UnSignedInteger.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cGp")
				{
					ct_MPr.cGp = CT_UnSignedInteger.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ctrlPr")
				{
					ct_MPr.ctrlPr = CT_CtrlPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "mcs")
				{
					ct_MPr.mcs.Add(CT_MC.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_MPr;
		}

		// Token: 0x0600114F RID: 4431 RVA: 0x000281C0 File Offset: 0x000263C0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.baseJc != null)
			{
				this.baseJc.Write(sw, "baseJc");
			}
			if (this.plcHide != null)
			{
				this.plcHide.Write(sw, "plcHide");
			}
			if (this.rSpRule != null)
			{
				this.rSpRule.Write(sw, "rSpRule");
			}
			if (this.cGpRule != null)
			{
				this.cGpRule.Write(sw, "cGpRule");
			}
			if (this.rSp != null)
			{
				this.rSp.Write(sw, "rSp");
			}
			if (this.cSp != null)
			{
				this.cSp.Write(sw, "cSp");
			}
			if (this.cGp != null)
			{
				this.cGp.Write(sw, "cGp");
			}
			if (this.ctrlPr != null)
			{
				this.ctrlPr.Write(sw, "ctrlPr");
			}
			if (this.mcs != null)
			{
				foreach (CT_MC ct_MC in this.mcs)
				{
					ct_MC.Write(sw, "mcs");
				}
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x06001150 RID: 4432 RVA: 0x00028318 File Offset: 0x00026518
		// (set) Token: 0x06001151 RID: 4433 RVA: 0x00028320 File Offset: 0x00026520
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

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x06001152 RID: 4434 RVA: 0x00028329 File Offset: 0x00026529
		// (set) Token: 0x06001153 RID: 4435 RVA: 0x00028331 File Offset: 0x00026531
		[XmlElement(Order = 1)]
		public CT_OnOff plcHide
		{
			get
			{
				return this.plcHideField;
			}
			set
			{
				this.plcHideField = value;
			}
		}

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x06001154 RID: 4436 RVA: 0x0002833A File Offset: 0x0002653A
		// (set) Token: 0x06001155 RID: 4437 RVA: 0x00028342 File Offset: 0x00026542
		[XmlElement(Order = 2)]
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

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x06001156 RID: 4438 RVA: 0x0002834B File Offset: 0x0002654B
		// (set) Token: 0x06001157 RID: 4439 RVA: 0x00028353 File Offset: 0x00026553
		[XmlElement(Order = 3)]
		public CT_SpacingRule cGpRule
		{
			get
			{
				return this.cGpRuleField;
			}
			set
			{
				this.cGpRuleField = value;
			}
		}

		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x06001158 RID: 4440 RVA: 0x0002835C File Offset: 0x0002655C
		// (set) Token: 0x06001159 RID: 4441 RVA: 0x00028364 File Offset: 0x00026564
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

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x0600115A RID: 4442 RVA: 0x0002836D File Offset: 0x0002656D
		// (set) Token: 0x0600115B RID: 4443 RVA: 0x00028375 File Offset: 0x00026575
		[XmlElement(Order = 5)]
		public CT_UnSignedInteger cSp
		{
			get
			{
				return this.cSpField;
			}
			set
			{
				this.cSpField = value;
			}
		}

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x0600115C RID: 4444 RVA: 0x0002837E File Offset: 0x0002657E
		// (set) Token: 0x0600115D RID: 4445 RVA: 0x00028386 File Offset: 0x00026586
		[XmlElement(Order = 6)]
		public CT_UnSignedInteger cGp
		{
			get
			{
				return this.cGpField;
			}
			set
			{
				this.cGpField = value;
			}
		}

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x0600115E RID: 4446 RVA: 0x0002838F File Offset: 0x0002658F
		// (set) Token: 0x0600115F RID: 4447 RVA: 0x00028397 File Offset: 0x00026597
		[XmlArray(Order = 7)]
		[XmlArrayItem("mc", IsNullable = false)]
		public List<CT_MC> mcs
		{
			get
			{
				return this.mcsField;
			}
			set
			{
				this.mcsField = value;
			}
		}

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x06001160 RID: 4448 RVA: 0x000283A0 File Offset: 0x000265A0
		// (set) Token: 0x06001161 RID: 4449 RVA: 0x000283A8 File Offset: 0x000265A8
		[XmlElement(Order = 8)]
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

		// Token: 0x040009B7 RID: 2487
		private CT_YAlign baseJcField;

		// Token: 0x040009B8 RID: 2488
		private CT_OnOff plcHideField;

		// Token: 0x040009B9 RID: 2489
		private CT_SpacingRule rSpRuleField;

		// Token: 0x040009BA RID: 2490
		private CT_SpacingRule cGpRuleField;

		// Token: 0x040009BB RID: 2491
		private CT_UnSignedInteger rSpField;

		// Token: 0x040009BC RID: 2492
		private CT_UnSignedInteger cSpField;

		// Token: 0x040009BD RID: 2493
		private CT_UnSignedInteger cGpField;

		// Token: 0x040009BE RID: 2494
		private List<CT_MC> mcsField;

		// Token: 0x040009BF RID: 2495
		private CT_CtrlPr ctrlPrField;
	}
}
