using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000140 RID: 320
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_TextField
	{
		// Token: 0x06000CA3 RID: 3235 RVA: 0x0001BC10 File Offset: 0x00019E10
		public static CT_TextField Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TextField ct_TextField = new CT_TextField();
			ct_TextField.t = XmlHelper.ReadString(node.Attributes["t"]);
			ct_TextField.id = XmlHelper.ReadString(node.Attributes["id"]);
			ct_TextField.type = XmlHelper.ReadString(node.Attributes["type"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "rPr")
				{
					ct_TextField.rPr = CT_TextCharacterProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pPr")
				{
					ct_TextField.pPr = CT_TextParagraphProperties.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_TextField;
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x0001BD00 File Offset: 0x00019F00
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "t", this.t);
			XmlHelper.WriteAttribute(sw, "id", this.id);
			XmlHelper.WriteAttribute(sw, "type", this.type);
			sw.Write(">");
			if (this.rPr != null)
			{
				this.rPr.Write(sw, "rPr");
			}
			if (this.pPr != null)
			{
				this.pPr.Write(sw, "pPr");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06000CA6 RID: 3238 RVA: 0x0001BDA7 File Offset: 0x00019FA7
		// (set) Token: 0x06000CA7 RID: 3239 RVA: 0x0001BDAF File Offset: 0x00019FAF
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

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06000CA8 RID: 3240 RVA: 0x0001BDB8 File Offset: 0x00019FB8
		// (set) Token: 0x06000CA9 RID: 3241 RVA: 0x0001BDC0 File Offset: 0x00019FC0
		[XmlElement(Order = 1)]
		public CT_TextParagraphProperties pPr
		{
			get
			{
				return this.pPrField;
			}
			set
			{
				this.pPrField = value;
			}
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06000CAA RID: 3242 RVA: 0x0001BDC9 File Offset: 0x00019FC9
		// (set) Token: 0x06000CAB RID: 3243 RVA: 0x0001BDD1 File Offset: 0x00019FD1
		[XmlElement(Order = 2)]
		public string t
		{
			get
			{
				return this.tField;
			}
			set
			{
				this.tField = value;
			}
		}

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06000CAC RID: 3244 RVA: 0x0001BDDA File Offset: 0x00019FDA
		// (set) Token: 0x06000CAD RID: 3245 RVA: 0x0001BDE2 File Offset: 0x00019FE2
		[XmlAttribute(DataType = "token")]
		public string id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06000CAE RID: 3246 RVA: 0x0001BDEB File Offset: 0x00019FEB
		// (set) Token: 0x06000CAF RID: 3247 RVA: 0x0001BDF3 File Offset: 0x00019FF3
		[XmlAttribute]
		public string type
		{
			get
			{
				return this.typeField;
			}
			set
			{
				this.typeField = value;
			}
		}

		// Token: 0x0400065D RID: 1629
		private CT_TextCharacterProperties rPrField;

		// Token: 0x0400065E RID: 1630
		private CT_TextParagraphProperties pPrField;

		// Token: 0x0400065F RID: 1631
		private string tField;

		// Token: 0x04000660 RID: 1632
		private string idField;

		// Token: 0x04000661 RID: 1633
		private string typeField;
	}
}
