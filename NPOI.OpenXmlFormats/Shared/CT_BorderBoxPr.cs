using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001C3 RID: 451
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_BorderBoxPr
	{
		// Token: 0x060010AB RID: 4267 RVA: 0x00026438 File Offset: 0x00024638
		public static CT_BorderBoxPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_BorderBoxPr ct_BorderBoxPr = new CT_BorderBoxPr();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "hideTop")
				{
					ct_BorderBoxPr.hideTop = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "hideBot")
				{
					ct_BorderBoxPr.hideBot = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "hideLeft")
				{
					ct_BorderBoxPr.hideLeft = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "hideRight")
				{
					ct_BorderBoxPr.hideRight = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "strikeH")
				{
					ct_BorderBoxPr.strikeH = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "strikeV")
				{
					ct_BorderBoxPr.strikeV = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "strikeBLTR")
				{
					ct_BorderBoxPr.strikeBLTR = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "strikeTLBR")
				{
					ct_BorderBoxPr.strikeTLBR = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ctrlPr")
				{
					ct_BorderBoxPr.ctrlPr = CT_CtrlPr.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_BorderBoxPr;
		}

		// Token: 0x060010AC RID: 4268 RVA: 0x000265E0 File Offset: 0x000247E0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.hideTop != null)
			{
				this.hideTop.Write(sw, "hideTop");
			}
			if (this.hideBot != null)
			{
				this.hideBot.Write(sw, "hideBot");
			}
			if (this.hideLeft != null)
			{
				this.hideLeft.Write(sw, "hideLeft");
			}
			if (this.hideRight != null)
			{
				this.hideRight.Write(sw, "hideRight");
			}
			if (this.strikeH != null)
			{
				this.strikeH.Write(sw, "strikeH");
			}
			if (this.strikeV != null)
			{
				this.strikeV.Write(sw, "strikeV");
			}
			if (this.strikeBLTR != null)
			{
				this.strikeBLTR.Write(sw, "strikeBLTR");
			}
			if (this.strikeTLBR != null)
			{
				this.strikeTLBR.Write(sw, "strikeTLBR");
			}
			if (this.ctrlPr != null)
			{
				this.ctrlPr.Write(sw, "ctrlPr");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x060010AD RID: 4269 RVA: 0x000266FB File Offset: 0x000248FB
		// (set) Token: 0x060010AE RID: 4270 RVA: 0x00026703 File Offset: 0x00024903
		[XmlElement(Order = 0)]
		public CT_OnOff hideTop
		{
			get
			{
				return this.hideTopField;
			}
			set
			{
				this.hideTopField = value;
			}
		}

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x060010AF RID: 4271 RVA: 0x0002670C File Offset: 0x0002490C
		// (set) Token: 0x060010B0 RID: 4272 RVA: 0x00026714 File Offset: 0x00024914
		[XmlElement(Order = 1)]
		public CT_OnOff hideBot
		{
			get
			{
				return this.hideBotField;
			}
			set
			{
				this.hideBotField = value;
			}
		}

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x060010B1 RID: 4273 RVA: 0x0002671D File Offset: 0x0002491D
		// (set) Token: 0x060010B2 RID: 4274 RVA: 0x00026725 File Offset: 0x00024925
		[XmlElement(Order = 2)]
		public CT_OnOff hideLeft
		{
			get
			{
				return this.hideLeftField;
			}
			set
			{
				this.hideLeftField = value;
			}
		}

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x060010B3 RID: 4275 RVA: 0x0002672E File Offset: 0x0002492E
		// (set) Token: 0x060010B4 RID: 4276 RVA: 0x00026736 File Offset: 0x00024936
		[XmlElement(Order = 3)]
		public CT_OnOff hideRight
		{
			get
			{
				return this.hideRightField;
			}
			set
			{
				this.hideRightField = value;
			}
		}

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x060010B5 RID: 4277 RVA: 0x0002673F File Offset: 0x0002493F
		// (set) Token: 0x060010B6 RID: 4278 RVA: 0x00026747 File Offset: 0x00024947
		[XmlElement(Order = 4)]
		public CT_OnOff strikeH
		{
			get
			{
				return this.strikeHField;
			}
			set
			{
				this.strikeHField = value;
			}
		}

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x060010B7 RID: 4279 RVA: 0x00026750 File Offset: 0x00024950
		// (set) Token: 0x060010B8 RID: 4280 RVA: 0x00026758 File Offset: 0x00024958
		[XmlElement(Order = 5)]
		public CT_OnOff strikeV
		{
			get
			{
				return this.strikeVField;
			}
			set
			{
				this.strikeVField = value;
			}
		}

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x060010B9 RID: 4281 RVA: 0x00026761 File Offset: 0x00024961
		// (set) Token: 0x060010BA RID: 4282 RVA: 0x00026769 File Offset: 0x00024969
		[XmlElement(Order = 6)]
		public CT_OnOff strikeBLTR
		{
			get
			{
				return this.strikeBLTRField;
			}
			set
			{
				this.strikeBLTRField = value;
			}
		}

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x060010BB RID: 4283 RVA: 0x00026772 File Offset: 0x00024972
		// (set) Token: 0x060010BC RID: 4284 RVA: 0x0002677A File Offset: 0x0002497A
		[XmlElement(Order = 7)]
		public CT_OnOff strikeTLBR
		{
			get
			{
				return this.strikeTLBRField;
			}
			set
			{
				this.strikeTLBRField = value;
			}
		}

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x060010BD RID: 4285 RVA: 0x00026783 File Offset: 0x00024983
		// (set) Token: 0x060010BE RID: 4286 RVA: 0x0002678B File Offset: 0x0002498B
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

		// Token: 0x04000981 RID: 2433
		private CT_OnOff hideTopField;

		// Token: 0x04000982 RID: 2434
		private CT_OnOff hideBotField;

		// Token: 0x04000983 RID: 2435
		private CT_OnOff hideLeftField;

		// Token: 0x04000984 RID: 2436
		private CT_OnOff hideRightField;

		// Token: 0x04000985 RID: 2437
		private CT_OnOff strikeHField;

		// Token: 0x04000986 RID: 2438
		private CT_OnOff strikeVField;

		// Token: 0x04000987 RID: 2439
		private CT_OnOff strikeBLTRField;

		// Token: 0x04000988 RID: 2440
		private CT_OnOff strikeTLBRField;

		// Token: 0x04000989 RID: 2441
		private CT_CtrlPr ctrlPrField;
	}
}
