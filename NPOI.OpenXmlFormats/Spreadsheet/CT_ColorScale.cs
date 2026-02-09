using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000504 RID: 1284
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_ColorScale
	{
		// Token: 0x0600332B RID: 13099 RVA: 0x00080903 File Offset: 0x0007EB03
		public CT_ColorScale()
		{
			this.colorField = new List<CT_Color>();
			this.cfvoField = new List<CT_Cfvo>();
		}

		// Token: 0x170012C3 RID: 4803
		// (get) Token: 0x0600332C RID: 13100 RVA: 0x00080921 File Offset: 0x0007EB21
		// (set) Token: 0x0600332D RID: 13101 RVA: 0x00080929 File Offset: 0x0007EB29
		public List<CT_Cfvo> cfvo
		{
			get
			{
				return this.cfvoField;
			}
			set
			{
				this.cfvoField = value;
			}
		}

		// Token: 0x170012C4 RID: 4804
		// (get) Token: 0x0600332E RID: 13102 RVA: 0x00080932 File Offset: 0x0007EB32
		// (set) Token: 0x0600332F RID: 13103 RVA: 0x0008093A File Offset: 0x0007EB3A
		public List<CT_Color> color
		{
			get
			{
				return this.colorField;
			}
			set
			{
				this.colorField = value;
			}
		}

		// Token: 0x06003330 RID: 13104 RVA: 0x00080944 File Offset: 0x0007EB44
		public static CT_ColorScale Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ColorScale ct_ColorScale = new CT_ColorScale();
			ct_ColorScale.cfvo = new List<CT_Cfvo>();
			ct_ColorScale.color = new List<CT_Color>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "cfvo")
				{
					ct_ColorScale.cfvo.Add(CT_Cfvo.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "color")
				{
					ct_ColorScale.color.Add(CT_Color.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_ColorScale;
		}

		// Token: 0x06003331 RID: 13105 RVA: 0x00080A04 File Offset: 0x0007EC04
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			sw.Write(">");
			if (this.cfvo != null)
			{
				foreach (CT_Cfvo ct_Cfvo in this.cfvo)
				{
					ct_Cfvo.Write(sw, "cfvo");
				}
			}
			if (this.color != null)
			{
				foreach (CT_Color ct_Color in this.color)
				{
					ct_Color.Write(sw, "color");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04002087 RID: 8327
		private List<CT_Cfvo> cfvoField;

		// Token: 0x04002088 RID: 8328
		private List<CT_Color> colorField;
	}
}
