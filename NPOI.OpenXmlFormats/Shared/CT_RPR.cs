using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001B5 RID: 437
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_RPR
	{
		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x0600103F RID: 4159 RVA: 0x0002388D File Offset: 0x00021A8D
		// (set) Token: 0x06001040 RID: 4160 RVA: 0x00023895 File Offset: 0x00021A95
		[XmlElement(Order = 0)]
		public CT_OnOff lit
		{
			get
			{
				return this.litField;
			}
			set
			{
				this.litField = value;
			}
		}

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x06001041 RID: 4161 RVA: 0x0002389E File Offset: 0x00021A9E
		// (set) Token: 0x06001042 RID: 4162 RVA: 0x000238A6 File Offset: 0x00021AA6
		public CT_OnOff nor
		{
			get
			{
				return this.norField;
			}
			set
			{
				this.norField = value;
			}
		}

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x06001043 RID: 4163 RVA: 0x000238AF File Offset: 0x00021AAF
		// (set) Token: 0x06001044 RID: 4164 RVA: 0x000238B7 File Offset: 0x00021AB7
		public CT_Script scr
		{
			get
			{
				return this.scrField;
			}
			set
			{
				this.scrField = value;
			}
		}

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x06001045 RID: 4165 RVA: 0x000238C0 File Offset: 0x00021AC0
		// (set) Token: 0x06001046 RID: 4166 RVA: 0x000238C8 File Offset: 0x00021AC8
		public CT_Style sty
		{
			get
			{
				return this.styField;
			}
			set
			{
				this.styField = value;
			}
		}

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x06001047 RID: 4167 RVA: 0x000238D1 File Offset: 0x00021AD1
		// (set) Token: 0x06001048 RID: 4168 RVA: 0x000238D9 File Offset: 0x00021AD9
		[XmlElement(Order = 2)]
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

		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x06001049 RID: 4169 RVA: 0x000238E2 File Offset: 0x00021AE2
		// (set) Token: 0x0600104A RID: 4170 RVA: 0x000238EA File Offset: 0x00021AEA
		[XmlElement(Order = 3)]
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

		// Token: 0x0600104B RID: 4171 RVA: 0x000238F4 File Offset: 0x00021AF4
		internal static CT_RPR Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_RPR ct_RPR = new CT_RPR();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "lit")
				{
					ct_RPR.litField = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "nor")
				{
					ct_RPR.norField = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "aln")
				{
					ct_RPR.alnField = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "brk")
				{
					ct_RPR.brkField = CT_ManualBreak.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "scr")
				{
					ct_RPR.scrField = CT_Script.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sty")
				{
					ct_RPR.styField = CT_Style.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_RPR;
		}

		// Token: 0x0600104C RID: 4172 RVA: 0x00023A24 File Offset: 0x00021C24
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}>", nodeName));
			if (this.litField != null)
			{
				this.litField.Write(sw, "lit");
			}
			if (this.norField != null)
			{
				this.norField.Write(sw, "nor");
			}
			if (this.scrField != null)
			{
				this.scrField.Write(sw, "scr");
			}
			if (this.styField != null)
			{
				this.styField.Write(sw, "sty");
			}
			if (this.brkField != null)
			{
				this.brkField.Write(sw, "brk");
			}
			if (this.alnField != null)
			{
				this.alnField.Write(sw, "aln");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x0400090C RID: 2316
		private CT_OnOff litField;

		// Token: 0x0400090D RID: 2317
		private CT_OnOff norField;

		// Token: 0x0400090E RID: 2318
		private CT_Script scrField;

		// Token: 0x0400090F RID: 2319
		private CT_Style styField;

		// Token: 0x04000910 RID: 2320
		private CT_ManualBreak brkField;

		// Token: 0x04000911 RID: 2321
		private CT_OnOff alnField;
	}
}
