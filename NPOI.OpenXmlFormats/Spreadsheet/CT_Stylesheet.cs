using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200058A RID: 1418
	[DesignerCategory("code")]
	[XmlRoot(ElementName = "styleSheet", Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = false)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_Stylesheet
	{
		// Token: 0x06003820 RID: 14368 RVA: 0x00088148 File Offset: 0x00086348
		public static CT_Stylesheet Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Stylesheet ct_Stylesheet = new CT_Stylesheet();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "numFmts")
				{
					ct_Stylesheet.numFmts = CT_NumFmts.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "fonts")
				{
					ct_Stylesheet.fonts = CT_Fonts.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "fills")
				{
					ct_Stylesheet.fills = CT_Fills.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "borders")
				{
					ct_Stylesheet.borders = CT_Borders.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cellStyleXfs")
				{
					ct_Stylesheet.cellStyleXfs = CT_CellStyleXfs.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cellXfs")
				{
					ct_Stylesheet.cellXfs = CT_CellXfs.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cellStyles")
				{
					ct_Stylesheet.cellStyles = CT_CellStyles.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dxfs")
				{
					ct_Stylesheet.dxfs = CT_Dxfs.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tableStyles")
				{
					ct_Stylesheet.tableStyles = CT_TableStyles.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "colors")
				{
					ct_Stylesheet.colors = CT_Colors.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_Stylesheet.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Stylesheet;
		}

		// Token: 0x06003821 RID: 14369 RVA: 0x00088338 File Offset: 0x00086538
		internal void Write(StreamWriter sw)
		{
			sw.Write("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
			sw.Write("<styleSheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">");
			if (this.numFmts != null)
			{
				this.numFmts.Write(sw, "numFmts");
			}
			if (this.fonts != null)
			{
				this.fonts.Write(sw, "fonts");
			}
			if (this.fills != null)
			{
				this.fills.Write(sw, "fills");
			}
			if (this.borders != null)
			{
				this.borders.Write(sw, "borders");
			}
			if (this.cellStyleXfs != null)
			{
				this.cellStyleXfs.Write(sw, "cellStyleXfs");
			}
			if (this.cellXfs != null)
			{
				this.cellXfs.Write(sw, "cellXfs");
			}
			if (this.cellStyles != null)
			{
				this.cellStyles.Write(sw, "cellStyles");
			}
			if (this.dxfs != null)
			{
				this.dxfs.Write(sw, "dxfs");
			}
			if (this.tableStyles != null)
			{
				this.tableStyles.Write(sw, "tableStyles");
			}
			if (this.colors != null)
			{
				this.colors.Write(sw, "colors");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write("</styleSheet>");
		}

		// Token: 0x06003822 RID: 14370 RVA: 0x00088479 File Offset: 0x00086679
		public CT_Borders AddNewBorders()
		{
			this.bordersField = new CT_Borders();
			return this.bordersField;
		}

		// Token: 0x06003823 RID: 14371 RVA: 0x0008848C File Offset: 0x0008668C
		public CT_CellStyleXfs AddNewCellStyleXfs()
		{
			this.cellStyleXfsField = new CT_CellStyleXfs();
			return this.cellStyleXfsField;
		}

		// Token: 0x06003824 RID: 14372 RVA: 0x0008849F File Offset: 0x0008669F
		public CT_CellXfs AddNewCellXfs()
		{
			this.cellXfsField = new CT_CellXfs();
			return this.cellXfsField;
		}

		// Token: 0x170014CD RID: 5325
		// (get) Token: 0x06003825 RID: 14373 RVA: 0x000884B2 File Offset: 0x000866B2
		// (set) Token: 0x06003826 RID: 14374 RVA: 0x000884BA File Offset: 0x000866BA
		[XmlElement]
		public CT_NumFmts numFmts
		{
			get
			{
				return this.numFmtsField;
			}
			set
			{
				this.numFmtsField = value;
			}
		}

		// Token: 0x170014CE RID: 5326
		// (get) Token: 0x06003827 RID: 14375 RVA: 0x000884C3 File Offset: 0x000866C3
		// (set) Token: 0x06003828 RID: 14376 RVA: 0x000884CB File Offset: 0x000866CB
		[XmlElement]
		public CT_Fonts fonts
		{
			get
			{
				return this.fontsField;
			}
			set
			{
				this.fontsField = value;
			}
		}

		// Token: 0x170014CF RID: 5327
		// (get) Token: 0x06003829 RID: 14377 RVA: 0x000884D4 File Offset: 0x000866D4
		// (set) Token: 0x0600382A RID: 14378 RVA: 0x000884DC File Offset: 0x000866DC
		[XmlElement]
		public CT_Fills fills
		{
			get
			{
				return this.fillsField;
			}
			set
			{
				this.fillsField = value;
			}
		}

		// Token: 0x170014D0 RID: 5328
		// (get) Token: 0x0600382B RID: 14379 RVA: 0x000884E5 File Offset: 0x000866E5
		// (set) Token: 0x0600382C RID: 14380 RVA: 0x000884ED File Offset: 0x000866ED
		[XmlElement]
		public CT_Borders borders
		{
			get
			{
				return this.bordersField;
			}
			set
			{
				this.bordersField = value;
			}
		}

		// Token: 0x170014D1 RID: 5329
		// (get) Token: 0x0600382D RID: 14381 RVA: 0x000884F6 File Offset: 0x000866F6
		// (set) Token: 0x0600382E RID: 14382 RVA: 0x000884FE File Offset: 0x000866FE
		[XmlElement]
		public CT_CellStyleXfs cellStyleXfs
		{
			get
			{
				return this.cellStyleXfsField;
			}
			set
			{
				this.cellStyleXfsField = value;
			}
		}

		// Token: 0x170014D2 RID: 5330
		// (get) Token: 0x0600382F RID: 14383 RVA: 0x00088507 File Offset: 0x00086707
		// (set) Token: 0x06003830 RID: 14384 RVA: 0x0008850F File Offset: 0x0008670F
		[XmlElement]
		public CT_CellXfs cellXfs
		{
			get
			{
				return this.cellXfsField;
			}
			set
			{
				this.cellXfsField = value;
			}
		}

		// Token: 0x170014D3 RID: 5331
		// (get) Token: 0x06003831 RID: 14385 RVA: 0x00088518 File Offset: 0x00086718
		// (set) Token: 0x06003832 RID: 14386 RVA: 0x00088520 File Offset: 0x00086720
		[XmlElement]
		public CT_CellStyles cellStyles
		{
			get
			{
				return this.cellStylesField;
			}
			set
			{
				this.cellStylesField = value;
			}
		}

		// Token: 0x170014D4 RID: 5332
		// (get) Token: 0x06003833 RID: 14387 RVA: 0x00088529 File Offset: 0x00086729
		// (set) Token: 0x06003834 RID: 14388 RVA: 0x00088531 File Offset: 0x00086731
		[XmlElement]
		public CT_Dxfs dxfs
		{
			get
			{
				return this.dxfsField;
			}
			set
			{
				this.dxfsField = value;
			}
		}

		// Token: 0x170014D5 RID: 5333
		// (get) Token: 0x06003835 RID: 14389 RVA: 0x0008853A File Offset: 0x0008673A
		// (set) Token: 0x06003836 RID: 14390 RVA: 0x00088542 File Offset: 0x00086742
		[XmlElement]
		public CT_TableStyles tableStyles
		{
			get
			{
				return this.tableStylesField;
			}
			set
			{
				this.tableStylesField = value;
			}
		}

		// Token: 0x170014D6 RID: 5334
		// (get) Token: 0x06003837 RID: 14391 RVA: 0x0008854B File Offset: 0x0008674B
		// (set) Token: 0x06003838 RID: 14392 RVA: 0x00088553 File Offset: 0x00086753
		[XmlElement]
		public CT_Colors colors
		{
			get
			{
				return this.colorsField;
			}
			set
			{
				this.colorsField = value;
			}
		}

		// Token: 0x170014D7 RID: 5335
		// (get) Token: 0x06003839 RID: 14393 RVA: 0x0008855C File Offset: 0x0008675C
		// (set) Token: 0x0600383A RID: 14394 RVA: 0x00088564 File Offset: 0x00086764
		[XmlElement]
		public CT_ExtensionList extLst
		{
			get
			{
				return this.extLstField;
			}
			set
			{
				this.extLstField = value;
			}
		}

		// Token: 0x04002376 RID: 9078
		private CT_NumFmts numFmtsField;

		// Token: 0x04002377 RID: 9079
		private CT_Fonts fontsField;

		// Token: 0x04002378 RID: 9080
		private CT_Fills fillsField;

		// Token: 0x04002379 RID: 9081
		private CT_Borders bordersField;

		// Token: 0x0400237A RID: 9082
		private CT_CellStyleXfs cellStyleXfsField;

		// Token: 0x0400237B RID: 9083
		private CT_CellXfs cellXfsField;

		// Token: 0x0400237C RID: 9084
		private CT_CellStyles cellStylesField;

		// Token: 0x0400237D RID: 9085
		private CT_Dxfs dxfsField;

		// Token: 0x0400237E RID: 9086
		private CT_TableStyles tableStylesField;

		// Token: 0x0400237F RID: 9087
		private CT_Colors colorsField;

		// Token: 0x04002380 RID: 9088
		private CT_ExtensionList extLstField;
	}
}
