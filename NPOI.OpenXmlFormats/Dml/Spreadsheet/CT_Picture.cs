using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Spreadsheet
{
	// Token: 0x020003F1 RID: 1009
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing")]
	[Serializable]
	public class CT_Picture
	{
		// Token: 0x06002735 RID: 10037 RVA: 0x0006A624 File Offset: 0x00068824
		public static CT_Picture Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Picture ct_Picture = new CT_Picture();
			ct_Picture.macro = XmlHelper.ReadString(node.Attributes["macro"]);
			ct_Picture.fPublished = XmlHelper.ReadBool(node.Attributes["fPublished"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "nvPicPr")
				{
					ct_Picture.nvPicPr = CT_PictureNonVisual.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "blipFill")
				{
					ct_Picture.blipFill = CT_BlipFillProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spPr")
				{
					ct_Picture.spPr = CT_ShapeProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "style")
				{
					ct_Picture.style = CT_ShapeStyle.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Picture;
		}

		// Token: 0x06002736 RID: 10038 RVA: 0x0006A740 File Offset: 0x00068940
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<xdr:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "macro", this.macro);
			if (this.fPublished)
			{
				XmlHelper.WriteAttribute(sw, "fPublished", this.fPublished);
			}
			sw.Write(">");
			if (this.nvPicPr != null)
			{
				this.nvPicPr.Write(sw, "nvPicPr");
			}
			if (this.blipFill != null)
			{
				this.blipFill.Write(sw, "blipFill");
			}
			if (this.spPr != null)
			{
				this.spPr.Write(sw, "spPr");
			}
			if (this.style != null)
			{
				this.style.Write(sw, "style");
			}
			sw.Write(string.Format("</xdr:{0}>", nodeName));
		}

		// Token: 0x17000E16 RID: 3606
		// (get) Token: 0x06002737 RID: 10039 RVA: 0x0006A808 File Offset: 0x00068A08
		// (set) Token: 0x06002738 RID: 10040 RVA: 0x0006A810 File Offset: 0x00068A10
		[XmlElement]
		public CT_PictureNonVisual nvPicPr
		{
			get
			{
				return this.nvPicPrField;
			}
			set
			{
				this.nvPicPrField = value;
			}
		}

		// Token: 0x17000E17 RID: 3607
		// (get) Token: 0x06002739 RID: 10041 RVA: 0x0006A819 File Offset: 0x00068A19
		// (set) Token: 0x0600273A RID: 10042 RVA: 0x0006A821 File Offset: 0x00068A21
		[XmlElement]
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

		// Token: 0x17000E18 RID: 3608
		// (get) Token: 0x0600273B RID: 10043 RVA: 0x0006A82A File Offset: 0x00068A2A
		// (set) Token: 0x0600273C RID: 10044 RVA: 0x0006A832 File Offset: 0x00068A32
		[XmlElement]
		public CT_ShapeProperties spPr
		{
			get
			{
				return this.spPrField;
			}
			set
			{
				this.spPrField = value;
			}
		}

		// Token: 0x17000E19 RID: 3609
		// (get) Token: 0x0600273D RID: 10045 RVA: 0x0006A83B File Offset: 0x00068A3B
		// (set) Token: 0x0600273E RID: 10046 RVA: 0x0006A843 File Offset: 0x00068A43
		[XmlElement]
		public CT_ShapeStyle style
		{
			get
			{
				return this.styleField;
			}
			set
			{
				this.styleField = value;
			}
		}

		// Token: 0x17000E1A RID: 3610
		// (get) Token: 0x0600273F RID: 10047 RVA: 0x0006A84C File Offset: 0x00068A4C
		// (set) Token: 0x06002740 RID: 10048 RVA: 0x0006A854 File Offset: 0x00068A54
		[XmlIgnore]
		public bool styleSpecified
		{
			get
			{
				return this.styleSpecifiedField;
			}
			set
			{
				this.styleSpecifiedField = value;
			}
		}

		// Token: 0x17000E1B RID: 3611
		// (get) Token: 0x06002741 RID: 10049 RVA: 0x0006A85D File Offset: 0x00068A5D
		// (set) Token: 0x06002742 RID: 10050 RVA: 0x0006A865 File Offset: 0x00068A65
		[XmlAttribute]
		public string macro
		{
			get
			{
				return this.macroField;
			}
			set
			{
				this.macroField = value;
			}
		}

		// Token: 0x17000E1C RID: 3612
		// (get) Token: 0x06002743 RID: 10051 RVA: 0x0006A86E File Offset: 0x00068A6E
		// (set) Token: 0x06002744 RID: 10052 RVA: 0x0006A876 File Offset: 0x00068A76
		[XmlIgnore]
		public bool macroSpecified
		{
			get
			{
				return this.macroSpecifiedField;
			}
			set
			{
				this.macroSpecifiedField = value;
			}
		}

		// Token: 0x17000E1D RID: 3613
		// (get) Token: 0x06002745 RID: 10053 RVA: 0x0006A87F File Offset: 0x00068A7F
		// (set) Token: 0x06002746 RID: 10054 RVA: 0x0006A887 File Offset: 0x00068A87
		[XmlAttribute]
		public bool fPublished
		{
			get
			{
				return this.fPublishedField;
			}
			set
			{
				this.fPublishedField = value;
			}
		}

		// Token: 0x17000E1E RID: 3614
		// (get) Token: 0x06002747 RID: 10055 RVA: 0x0006A890 File Offset: 0x00068A90
		// (set) Token: 0x06002748 RID: 10056 RVA: 0x0006A898 File Offset: 0x00068A98
		[XmlIgnore]
		public bool fPublishedSpecified
		{
			get
			{
				return this.fPublishedSpecifiedField;
			}
			set
			{
				this.fPublishedSpecifiedField = value;
			}
		}

		// Token: 0x06002749 RID: 10057 RVA: 0x0006A8A1 File Offset: 0x00068AA1
		public CT_PictureNonVisual AddNewNvPicPr()
		{
			this.nvPicPrField = new CT_PictureNonVisual();
			return this.nvPicPrField;
		}

		// Token: 0x0600274A RID: 10058 RVA: 0x0006A8B4 File Offset: 0x00068AB4
		public CT_BlipFillProperties AddNewBlipFill()
		{
			this.blipFillField = new CT_BlipFillProperties();
			return this.blipFillField;
		}

		// Token: 0x0600274B RID: 10059 RVA: 0x0006A8C7 File Offset: 0x00068AC7
		public CT_ShapeProperties AddNewSpPr()
		{
			this.spPrField = new CT_ShapeProperties();
			return this.spPrField;
		}

		// Token: 0x0600274C RID: 10060 RVA: 0x0006A8DC File Offset: 0x00068ADC
		public void Set(CT_Picture pict)
		{
			this.nvPicPr = pict.nvPicPr;
			this.spPr = pict.spPr;
			this.macro = pict.macro;
			this.macroSpecified = this.macroSpecified;
			this.style = pict.style;
			this.styleSpecified = pict.styleSpecified;
			this.fPublished = pict.fPublished;
			this.fPublishedSpecified = pict.fPublishedSpecified;
			this.blipFill = pict.blipFill;
		}

		// Token: 0x0400191E RID: 6430
		private CT_PictureNonVisual nvPicPrField = new CT_PictureNonVisual();

		// Token: 0x0400191F RID: 6431
		private CT_BlipFillProperties blipFillField = new CT_BlipFillProperties();

		// Token: 0x04001920 RID: 6432
		private CT_ShapeProperties spPrField = new CT_ShapeProperties();

		// Token: 0x04001921 RID: 6433
		private CT_ShapeStyle styleField;

		// Token: 0x04001922 RID: 6434
		private string macroField;

		// Token: 0x04001923 RID: 6435
		private bool fPublishedField;

		// Token: 0x04001924 RID: 6436
		private bool styleSpecifiedField;

		// Token: 0x04001925 RID: 6437
		private bool macroSpecifiedField;

		// Token: 0x04001926 RID: 6438
		private bool fPublishedSpecifiedField;
	}
}
