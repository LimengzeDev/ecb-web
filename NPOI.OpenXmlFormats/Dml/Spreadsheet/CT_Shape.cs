using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Spreadsheet
{
	// Token: 0x0200011B RID: 283
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing")]
	[Serializable]
	public class CT_Shape
	{
		// Token: 0x06000A81 RID: 2689 RVA: 0x00018964 File Offset: 0x00016B64
		public void Set(CT_Shape obj)
		{
			this.macroField = obj.macro;
			this.textlinkField = obj.textlink;
			this.fLocksTextField = obj.fLocksText;
			this.fPublishedField = obj.fPublished;
			this.nvSpPrField = obj.nvSpPr;
			this.spPrField = obj.spPr;
			this.styleField = obj.style;
			this.txBodyField = obj.txBody;
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x000189D4 File Offset: 0x00016BD4
		public static CT_Shape Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Shape ct_Shape = new CT_Shape();
			ct_Shape.macro = XmlHelper.ReadString(node.Attributes["macro"]);
			ct_Shape.textlink = XmlHelper.ReadString(node.Attributes["textlink"]);
			ct_Shape.fLocksText = XmlHelper.ReadBool(node.Attributes["fLocksText"]);
			ct_Shape.fPublished = XmlHelper.ReadBool(node.Attributes["fPublished"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "nvSpPr")
				{
					ct_Shape.nvSpPr = CT_ShapeNonVisual.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spPr")
				{
					ct_Shape.spPr = CT_ShapeProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "txBody")
				{
					ct_Shape.txBody = CT_TextBody.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "style")
				{
					ct_Shape.style = CT_ShapeStyle.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Shape;
		}

		// Token: 0x06000A83 RID: 2691 RVA: 0x00018B28 File Offset: 0x00016D28
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<xdr:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "macro", this.macro, true);
			XmlHelper.WriteAttribute(sw, "textlink", this.textlink, true);
			XmlHelper.WriteAttribute(sw, "fLocksText", this.fLocksText, false);
			XmlHelper.WriteAttribute(sw, "fPublished", this.fPublished, false);
			sw.Write(">");
			if (this.nvSpPr != null)
			{
				this.nvSpPr.Write(sw, "nvSpPr");
			}
			if (this.spPr != null)
			{
				this.spPr.Write(sw, "spPr");
			}
			if (this.style != null)
			{
				this.style.Write(sw, "style");
			}
			if (this.txBody != null)
			{
				this.txBody.Write(sw, "txBody");
			}
			sw.Write(string.Format("</xdr:{0}>", nodeName));
		}

		// Token: 0x06000A84 RID: 2692 RVA: 0x00018C0E File Offset: 0x00016E0E
		public CT_ShapeNonVisual AddNewNvSpPr()
		{
			this.nvSpPrField = new CT_ShapeNonVisual();
			return this.nvSpPrField;
		}

		// Token: 0x06000A85 RID: 2693 RVA: 0x00018C21 File Offset: 0x00016E21
		public CT_ShapeProperties AddNewSpPr()
		{
			this.spPrField = new CT_ShapeProperties();
			return this.spPrField;
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x00018C34 File Offset: 0x00016E34
		public CT_ShapeStyle AddNewStyle()
		{
			this.styleField = new CT_ShapeStyle();
			return this.styleField;
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x00018C47 File Offset: 0x00016E47
		public CT_TextBody AddNewTxBody()
		{
			this.txBodyField = new CT_TextBody();
			return this.txBodyField;
		}

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06000A88 RID: 2696 RVA: 0x00018C5A File Offset: 0x00016E5A
		// (set) Token: 0x06000A89 RID: 2697 RVA: 0x00018C62 File Offset: 0x00016E62
		public CT_ShapeNonVisual nvSpPr
		{
			get
			{
				return this.nvSpPrField;
			}
			set
			{
				this.nvSpPrField = value;
			}
		}

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06000A8A RID: 2698 RVA: 0x00018C6B File Offset: 0x00016E6B
		// (set) Token: 0x06000A8B RID: 2699 RVA: 0x00018C73 File Offset: 0x00016E73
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

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x06000A8C RID: 2700 RVA: 0x00018C7C File Offset: 0x00016E7C
		// (set) Token: 0x06000A8D RID: 2701 RVA: 0x00018C84 File Offset: 0x00016E84
		public CT_TextBody txBody
		{
			get
			{
				return this.txBodyField;
			}
			set
			{
				this.txBodyField = value;
			}
		}

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06000A8E RID: 2702 RVA: 0x00018C8D File Offset: 0x00016E8D
		// (set) Token: 0x06000A8F RID: 2703 RVA: 0x00018C95 File Offset: 0x00016E95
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

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x06000A90 RID: 2704 RVA: 0x00018C9E File Offset: 0x00016E9E
		// (set) Token: 0x06000A91 RID: 2705 RVA: 0x00018CA6 File Offset: 0x00016EA6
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

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x06000A92 RID: 2706 RVA: 0x00018CAF File Offset: 0x00016EAF
		// (set) Token: 0x06000A93 RID: 2707 RVA: 0x00018CB7 File Offset: 0x00016EB7
		[XmlAttribute]
		public string textlink
		{
			get
			{
				return this.textlinkField;
			}
			set
			{
				this.textlinkField = value;
			}
		}

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x06000A94 RID: 2708 RVA: 0x00018CC0 File Offset: 0x00016EC0
		// (set) Token: 0x06000A95 RID: 2709 RVA: 0x00018CC8 File Offset: 0x00016EC8
		[XmlAttribute]
		public bool fLocksText
		{
			get
			{
				return this.fLocksTextField;
			}
			set
			{
				this.fLocksTextField = value;
			}
		}

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x06000A96 RID: 2710 RVA: 0x00018CD1 File Offset: 0x00016ED1
		// (set) Token: 0x06000A97 RID: 2711 RVA: 0x00018CD9 File Offset: 0x00016ED9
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

		// Token: 0x0400057E RID: 1406
		private CT_ShapeNonVisual nvSpPrField;

		// Token: 0x0400057F RID: 1407
		private CT_ShapeProperties spPrField;

		// Token: 0x04000580 RID: 1408
		private CT_ShapeStyle styleField;

		// Token: 0x04000581 RID: 1409
		private CT_TextBody txBodyField;

		// Token: 0x04000582 RID: 1410
		private string macroField;

		// Token: 0x04000583 RID: 1411
		private string textlinkField;

		// Token: 0x04000584 RID: 1412
		private bool fLocksTextField;

		// Token: 0x04000585 RID: 1413
		private bool fPublishedField;
	}
}
