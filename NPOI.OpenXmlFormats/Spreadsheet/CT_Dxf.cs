using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000252 RID: 594
	public class CT_Dxf
	{
		// Token: 0x06001895 RID: 6293 RVA: 0x0003B34C File Offset: 0x0003954C
		public static CT_Dxf Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Dxf ct_Dxf = new CT_Dxf();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "font")
				{
					ct_Dxf.font = CT_Font.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "numFmt")
				{
					ct_Dxf.numFmt = CT_NumFmt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "fill")
				{
					ct_Dxf.fill = CT_Fill.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "alignment")
				{
					ct_Dxf.alignment = CT_CellAlignment.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "border")
				{
					ct_Dxf.border = CT_Border.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "protection")
				{
					ct_Dxf.protection = CT_CellProtection.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_Dxf.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Dxf;
		}

		// Token: 0x06001896 RID: 6294 RVA: 0x0003B4AC File Offset: 0x000396AC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			sw.Write(">");
			if (this.font != null)
			{
				this.font.Write(sw, "font");
			}
			if (this.numFmt != null)
			{
				this.numFmt.Write(sw, "numFmt");
			}
			if (this.fill != null)
			{
				this.fill.Write(sw, "fill");
			}
			if (this.alignment != null)
			{
				this.alignment.Write(sw, "alignment");
			}
			if (this.border != null)
			{
				this.border.Write(sw, "border");
			}
			if (this.protection != null)
			{
				this.protection.Write(sw, "protection");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001898 RID: 6296 RVA: 0x0003B59D File Offset: 0x0003979D
		public bool IsSetBorder()
		{
			return this.borderField != null;
		}

		// Token: 0x06001899 RID: 6297 RVA: 0x0003B5AC File Offset: 0x000397AC
		public CT_Font AddNewFont()
		{
			CT_Font result = new CT_Font();
			this.fontField = result;
			return result;
		}

		// Token: 0x0600189A RID: 6298 RVA: 0x0003B5C8 File Offset: 0x000397C8
		public CT_Fill AddNewFill()
		{
			CT_Fill result = new CT_Fill();
			this.fillField = result;
			return result;
		}

		// Token: 0x0600189B RID: 6299 RVA: 0x0003B5E4 File Offset: 0x000397E4
		public CT_Border AddNewBorder()
		{
			CT_Border result = new CT_Border();
			this.borderField = result;
			return result;
		}

		// Token: 0x0600189C RID: 6300 RVA: 0x0003B5FF File Offset: 0x000397FF
		public bool IsSetFont()
		{
			return this.fontField != null;
		}

		// Token: 0x0600189D RID: 6301 RVA: 0x0003B60D File Offset: 0x0003980D
		public bool IsSetFill()
		{
			return this.fillField != null;
		}

		// Token: 0x17000961 RID: 2401
		// (get) Token: 0x0600189E RID: 6302 RVA: 0x0003B61B File Offset: 0x0003981B
		// (set) Token: 0x0600189F RID: 6303 RVA: 0x0003B623 File Offset: 0x00039823
		[XmlElement]
		public CT_Font font
		{
			get
			{
				return this.fontField;
			}
			set
			{
				this.fontField = value;
			}
		}

		// Token: 0x17000962 RID: 2402
		// (get) Token: 0x060018A0 RID: 6304 RVA: 0x0003B62C File Offset: 0x0003982C
		// (set) Token: 0x060018A1 RID: 6305 RVA: 0x0003B634 File Offset: 0x00039834
		[XmlElement]
		public CT_NumFmt numFmt
		{
			get
			{
				return this.numFmtField;
			}
			set
			{
				this.numFmtField = value;
			}
		}

		// Token: 0x17000963 RID: 2403
		// (get) Token: 0x060018A2 RID: 6306 RVA: 0x0003B63D File Offset: 0x0003983D
		// (set) Token: 0x060018A3 RID: 6307 RVA: 0x0003B645 File Offset: 0x00039845
		[XmlElement]
		public CT_Fill fill
		{
			get
			{
				return this.fillField;
			}
			set
			{
				this.fillField = value;
			}
		}

		// Token: 0x17000964 RID: 2404
		// (get) Token: 0x060018A4 RID: 6308 RVA: 0x0003B64E File Offset: 0x0003984E
		// (set) Token: 0x060018A5 RID: 6309 RVA: 0x0003B656 File Offset: 0x00039856
		[XmlElement]
		public CT_CellAlignment alignment
		{
			get
			{
				return this.alignmentField;
			}
			set
			{
				this.alignmentField = value;
			}
		}

		// Token: 0x17000965 RID: 2405
		// (get) Token: 0x060018A6 RID: 6310 RVA: 0x0003B65F File Offset: 0x0003985F
		// (set) Token: 0x060018A7 RID: 6311 RVA: 0x0003B667 File Offset: 0x00039867
		[XmlElement]
		public CT_Border border
		{
			get
			{
				return this.borderField;
			}
			set
			{
				this.borderField = value;
			}
		}

		// Token: 0x17000966 RID: 2406
		// (get) Token: 0x060018A8 RID: 6312 RVA: 0x0003B670 File Offset: 0x00039870
		// (set) Token: 0x060018A9 RID: 6313 RVA: 0x0003B678 File Offset: 0x00039878
		[XmlElement]
		public CT_CellProtection protection
		{
			get
			{
				return this.protectionField;
			}
			set
			{
				this.protectionField = value;
			}
		}

		// Token: 0x17000967 RID: 2407
		// (get) Token: 0x060018AA RID: 6314 RVA: 0x0003B681 File Offset: 0x00039881
		// (set) Token: 0x060018AB RID: 6315 RVA: 0x0003B689 File Offset: 0x00039889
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

		// Token: 0x04000D55 RID: 3413
		private CT_Font fontField;

		// Token: 0x04000D56 RID: 3414
		private CT_NumFmt numFmtField;

		// Token: 0x04000D57 RID: 3415
		private CT_Fill fillField;

		// Token: 0x04000D58 RID: 3416
		private CT_CellAlignment alignmentField;

		// Token: 0x04000D59 RID: 3417
		private CT_Border borderField;

		// Token: 0x04000D5A RID: 3418
		private CT_CellProtection protectionField;

		// Token: 0x04000D5B RID: 3419
		private CT_ExtensionList extLstField;
	}
}
