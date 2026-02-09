using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200013A RID: 314
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_TextLineBreak
	{
		// Token: 0x06000C00 RID: 3072 RVA: 0x0001A9C4 File Offset: 0x00018BC4
		public static CT_TextLineBreak Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TextLineBreak ct_TextLineBreak = new CT_TextLineBreak();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "rPr")
				{
					ct_TextLineBreak.rPr = CT_TextCharacterProperties.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_TextLineBreak;
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x0001AA44 File Offset: 0x00018C44
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}>", nodeName));
			if (this.rPr != null)
			{
				this.rPr.Write(sw, "rPr");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x06000C02 RID: 3074 RVA: 0x0001AA81 File Offset: 0x00018C81
		// (set) Token: 0x06000C03 RID: 3075 RVA: 0x0001AA89 File Offset: 0x00018C89
		[XmlElement(Order = 0)]
		public CT_TextCharacterProperties rPr
		{
			get
			{
				return this.rPrField;
			}
			set
			{
				this.rPrField = value;
			}
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x0001AA92 File Offset: 0x00018C92
		public CT_TextCharacterProperties AddNewRPr()
		{
			this.rPr = new CT_TextCharacterProperties();
			return this.rPr;
		}

		// Token: 0x0400061F RID: 1567
		private CT_TextCharacterProperties rPrField;
	}
}
