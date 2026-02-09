using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001C1 RID: 449
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_BoxPr
	{
		// Token: 0x06001095 RID: 4245 RVA: 0x0002607C File Offset: 0x0002427C
		public static CT_BoxPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_BoxPr ct_BoxPr = new CT_BoxPr();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "opEmu")
				{
					ct_BoxPr.opEmu = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "noBreak")
				{
					ct_BoxPr.noBreak = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "diff")
				{
					ct_BoxPr.diff = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "brk")
				{
					ct_BoxPr.brk = CT_ManualBreak.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "aln")
				{
					ct_BoxPr.aln = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ctrlPr")
				{
					ct_BoxPr.ctrlPr = CT_CtrlPr.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_BoxPr;
		}

		// Token: 0x06001096 RID: 4246 RVA: 0x000261AC File Offset: 0x000243AC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.opEmu != null)
			{
				this.opEmu.Write(sw, "opEmu");
			}
			if (this.noBreak != null)
			{
				this.noBreak.Write(sw, "noBreak");
			}
			if (this.diff != null)
			{
				this.diff.Write(sw, "diff");
			}
			if (this.brk != null)
			{
				this.brk.Write(sw, "brk");
			}
			if (this.aln != null)
			{
				this.aln.Write(sw, "aln");
			}
			if (this.ctrlPr != null)
			{
				this.ctrlPr.Write(sw, "ctrlPr");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x06001097 RID: 4247 RVA: 0x0002627C File Offset: 0x0002447C
		// (set) Token: 0x06001098 RID: 4248 RVA: 0x00026284 File Offset: 0x00024484
		[XmlElement(Order = 0)]
		public CT_OnOff opEmu
		{
			get
			{
				return this.opEmuField;
			}
			set
			{
				this.opEmuField = value;
			}
		}

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x06001099 RID: 4249 RVA: 0x0002628D File Offset: 0x0002448D
		// (set) Token: 0x0600109A RID: 4250 RVA: 0x00026295 File Offset: 0x00024495
		[XmlElement(Order = 1)]
		public CT_OnOff noBreak
		{
			get
			{
				return this.noBreakField;
			}
			set
			{
				this.noBreakField = value;
			}
		}

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x0600109B RID: 4251 RVA: 0x0002629E File Offset: 0x0002449E
		// (set) Token: 0x0600109C RID: 4252 RVA: 0x000262A6 File Offset: 0x000244A6
		[XmlElement(Order = 2)]
		public CT_OnOff diff
		{
			get
			{
				return this.diffField;
			}
			set
			{
				this.diffField = value;
			}
		}

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x0600109D RID: 4253 RVA: 0x000262AF File Offset: 0x000244AF
		// (set) Token: 0x0600109E RID: 4254 RVA: 0x000262B7 File Offset: 0x000244B7
		[XmlElement(Order = 3)]
		public CT_ManualBreak brk
		{
			get
			{
				return this.brkField;
			}
			set
			{
				this.brkField = value;
			}
		}

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x0600109F RID: 4255 RVA: 0x000262C0 File Offset: 0x000244C0
		// (set) Token: 0x060010A0 RID: 4256 RVA: 0x000262C8 File Offset: 0x000244C8
		[XmlElement(Order = 4)]
		public CT_OnOff aln
		{
			get
			{
				return this.alnField;
			}
			set
			{
				this.alnField = value;
			}
		}

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x060010A1 RID: 4257 RVA: 0x000262D1 File Offset: 0x000244D1
		// (set) Token: 0x060010A2 RID: 4258 RVA: 0x000262D9 File Offset: 0x000244D9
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

		// Token: 0x04000979 RID: 2425
		private CT_OnOff opEmuField;

		// Token: 0x0400097A RID: 2426
		private CT_OnOff noBreakField;

		// Token: 0x0400097B RID: 2427
		private CT_OnOff diffField;

		// Token: 0x0400097C RID: 2428
		private CT_ManualBreak brkField;

		// Token: 0x0400097D RID: 2429
		private CT_OnOff alnField;

		// Token: 0x0400097E RID: 2430
		private CT_CtrlPr ctrlPrField;
	}
}
