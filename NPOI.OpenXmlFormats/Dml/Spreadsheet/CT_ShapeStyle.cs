using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Spreadsheet
{
	// Token: 0x0200011D RID: 285
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_ShapeStyle
	{
		// Token: 0x06000AA9 RID: 2729 RVA: 0x0001900C File Offset: 0x0001720C
		public static CT_ShapeStyle Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ShapeStyle ct_ShapeStyle = new CT_ShapeStyle();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "lnRef")
				{
					ct_ShapeStyle.lnRef = CT_StyleMatrixReference.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "fillRef")
				{
					ct_ShapeStyle.fillRef = CT_StyleMatrixReference.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "effectRef")
				{
					ct_ShapeStyle.effectRef = CT_StyleMatrixReference.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "fontRef")
				{
					ct_ShapeStyle.fontRef = CT_FontReference.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_ShapeStyle;
		}

		// Token: 0x06000AAA RID: 2730 RVA: 0x000190F4 File Offset: 0x000172F4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<xdr:{0}", nodeName));
			sw.Write(">");
			if (this.lnRef != null)
			{
				this.lnRef.Write(sw, "lnRef");
			}
			if (this.fillRef != null)
			{
				this.fillRef.Write(sw, "fillRef");
			}
			if (this.effectRef != null)
			{
				this.effectRef.Write(sw, "effectRef");
			}
			if (this.fontRef != null)
			{
				this.fontRef.Write(sw, "fontRef");
			}
			sw.Write(string.Format("</xdr:{0}>", nodeName));
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x00019192 File Offset: 0x00017392
		public CT_StyleMatrixReference AddNewFillRef()
		{
			this.fillRefField = new CT_StyleMatrixReference();
			return this.fillRefField;
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x000191A5 File Offset: 0x000173A5
		public CT_StyleMatrixReference AddNewLnRef()
		{
			this.lnRefField = new CT_StyleMatrixReference();
			return this.lnRefField;
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x000191B8 File Offset: 0x000173B8
		public CT_FontReference AddNewFontRef()
		{
			this.fontRefField = new CT_FontReference();
			return this.fontRefField;
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x000191CB File Offset: 0x000173CB
		public CT_StyleMatrixReference AddNewEffectRef()
		{
			this.effectRefField = new CT_StyleMatrixReference();
			return this.effectRefField;
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06000AAF RID: 2735 RVA: 0x000191DE File Offset: 0x000173DE
		// (set) Token: 0x06000AB0 RID: 2736 RVA: 0x000191E6 File Offset: 0x000173E6
		[XmlElement(Order = 0)]
		public CT_StyleMatrixReference lnRef
		{
			get
			{
				return this.lnRefField;
			}
			set
			{
				this.lnRefField = value;
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06000AB1 RID: 2737 RVA: 0x000191EF File Offset: 0x000173EF
		// (set) Token: 0x06000AB2 RID: 2738 RVA: 0x000191F7 File Offset: 0x000173F7
		[XmlElement(Order = 1)]
		public CT_StyleMatrixReference fillRef
		{
			get
			{
				return this.fillRefField;
			}
			set
			{
				this.fillRefField = value;
			}
		}

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06000AB3 RID: 2739 RVA: 0x00019200 File Offset: 0x00017400
		// (set) Token: 0x06000AB4 RID: 2740 RVA: 0x00019208 File Offset: 0x00017408
		[XmlElement(Order = 2)]
		public CT_StyleMatrixReference effectRef
		{
			get
			{
				return this.effectRefField;
			}
			set
			{
				this.effectRefField = value;
			}
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06000AB5 RID: 2741 RVA: 0x00019211 File Offset: 0x00017411
		// (set) Token: 0x06000AB6 RID: 2742 RVA: 0x00019219 File Offset: 0x00017419
		[XmlElement(Order = 3)]
		public CT_FontReference fontRef
		{
			get
			{
				return this.fontRefField;
			}
			set
			{
				this.fontRefField = value;
			}
		}

		// Token: 0x04000589 RID: 1417
		private CT_StyleMatrixReference lnRefField;

		// Token: 0x0400058A RID: 1418
		private CT_StyleMatrixReference fillRefField;

		// Token: 0x0400058B RID: 1419
		private CT_StyleMatrixReference effectRefField;

		// Token: 0x0400058C RID: 1420
		private CT_FontReference fontRefField;
	}
}
