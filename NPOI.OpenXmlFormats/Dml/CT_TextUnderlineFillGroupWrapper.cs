using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200014F RID: 335
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_TextUnderlineFillGroupWrapper
	{
		// Token: 0x06000CEE RID: 3310 RVA: 0x0001C51C File Offset: 0x0001A71C
		public static CT_TextUnderlineFillGroupWrapper Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TextUnderlineFillGroupWrapper ct_TextUnderlineFillGroupWrapper = new CT_TextUnderlineFillGroupWrapper();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "noFill")
				{
					ct_TextUnderlineFillGroupWrapper.noFill = new CT_NoFillProperties();
				}
				else if (xmlNode.LocalName == "solidFill")
				{
					ct_TextUnderlineFillGroupWrapper.solidFill = CT_SolidColorFillProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "gradFill")
				{
					ct_TextUnderlineFillGroupWrapper.gradFill = CT_GradientFillProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "blipFill")
				{
					ct_TextUnderlineFillGroupWrapper.blipFill = CT_BlipFillProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pattFill")
				{
					ct_TextUnderlineFillGroupWrapper.pattFill = CT_PatternFillProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "grpFill")
				{
					ct_TextUnderlineFillGroupWrapper.grpFill = new CT_GroupFillProperties();
				}
			}
			return ct_TextUnderlineFillGroupWrapper;
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x0001C648 File Offset: 0x0001A848
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			sw.Write(">");
			if (this.noFill != null)
			{
				sw.Write("<a:noFill/>");
			}
			if (this.solidFill != null)
			{
				this.solidFill.Write(sw, "solidFill");
			}
			if (this.gradFill != null)
			{
				this.gradFill.Write(sw, "gradFill");
			}
			if (this.blipFill != null)
			{
				this.blipFill.Write(sw, "a:blipFill");
			}
			if (this.pattFill != null)
			{
				this.pattFill.Write(sw, "pattFill");
			}
			if (this.grpFill != null)
			{
				sw.Write("<a:grpFill/>");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06000CF0 RID: 3312 RVA: 0x0001C70C File Offset: 0x0001A90C
		// (set) Token: 0x06000CF1 RID: 3313 RVA: 0x0001C714 File Offset: 0x0001A914
		[XmlElement(Order = 1)]
		public CT_NoFillProperties noFill
		{
			get
			{
				return this.noFillField;
			}
			set
			{
				this.noFillField = value;
			}
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06000CF2 RID: 3314 RVA: 0x0001C71D File Offset: 0x0001A91D
		// (set) Token: 0x06000CF3 RID: 3315 RVA: 0x0001C725 File Offset: 0x0001A925
		[XmlElement(Order = 2)]
		public CT_SolidColorFillProperties solidFill
		{
			get
			{
				return this.solidFillField;
			}
			set
			{
				this.solidFillField = value;
			}
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06000CF4 RID: 3316 RVA: 0x0001C72E File Offset: 0x0001A92E
		// (set) Token: 0x06000CF5 RID: 3317 RVA: 0x0001C736 File Offset: 0x0001A936
		[XmlElement(Order = 3)]
		public CT_GradientFillProperties gradFill
		{
			get
			{
				return this.gradFillField;
			}
			set
			{
				this.gradFillField = value;
			}
		}

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06000CF6 RID: 3318 RVA: 0x0001C73F File Offset: 0x0001A93F
		// (set) Token: 0x06000CF7 RID: 3319 RVA: 0x0001C747 File Offset: 0x0001A947
		[XmlElement(Order = 4)]
		public CT_BlipFillProperties blipFill
		{
			get
			{
				return this.blipFillField;
			}
			set
			{
				this.blipFillField = value;
			}
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06000CF8 RID: 3320 RVA: 0x0001C750 File Offset: 0x0001A950
		// (set) Token: 0x06000CF9 RID: 3321 RVA: 0x0001C758 File Offset: 0x0001A958
		[XmlElement(Order = 5)]
		public CT_PatternFillProperties pattFill
		{
			get
			{
				return this.pattFillField;
			}
			set
			{
				this.pattFillField = value;
			}
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06000CFA RID: 3322 RVA: 0x0001C761 File Offset: 0x0001A961
		// (set) Token: 0x06000CFB RID: 3323 RVA: 0x0001C769 File Offset: 0x0001A969
		[XmlElement(Order = 6)]
		public CT_GroupFillProperties grpFill
		{
			get
			{
				return this.grpFillField;
			}
			set
			{
				this.grpFillField = value;
			}
		}

		// Token: 0x0400069C RID: 1692
		private CT_BlipFillProperties blipFillField;

		// Token: 0x0400069D RID: 1693
		private CT_GroupFillProperties grpFillField;

		// Token: 0x0400069E RID: 1694
		private CT_NoFillProperties noFillField;

		// Token: 0x0400069F RID: 1695
		private CT_SolidColorFillProperties solidFillField;

		// Token: 0x040006A0 RID: 1696
		private CT_GradientFillProperties gradFillField;

		// Token: 0x040006A1 RID: 1697
		private CT_PatternFillProperties pattFillField;
	}
}
