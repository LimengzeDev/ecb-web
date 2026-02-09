using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004EA RID: 1258
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_SheetFormatPr
	{
		// Token: 0x06003179 RID: 12665 RVA: 0x0007CA98 File Offset: 0x0007AC98
		public CT_SheetFormatPr()
		{
			this.baseColWidth = 8U;
		}

		// Token: 0x1700120F RID: 4623
		// (get) Token: 0x0600317A RID: 12666 RVA: 0x0007CAA7 File Offset: 0x0007ACA7
		// (set) Token: 0x0600317B RID: 12667 RVA: 0x0007CAAF File Offset: 0x0007ACAF
		[XmlAttribute]
		[DefaultValue(typeof(uint), "8")]
		public uint baseColWidth
		{
			get
			{
				return this.baseColWidthField;
			}
			set
			{
				this.baseColWidthField = value;
			}
		}

		// Token: 0x17001210 RID: 4624
		// (get) Token: 0x0600317C RID: 12668 RVA: 0x0007CAB8 File Offset: 0x0007ACB8
		// (set) Token: 0x0600317D RID: 12669 RVA: 0x0007CAC0 File Offset: 0x0007ACC0
		[XmlAttribute]
		public double defaultColWidth
		{
			get
			{
				return this.defaultColWidthField;
			}
			set
			{
				this.defaultColWidthField = value;
			}
		}

		// Token: 0x17001211 RID: 4625
		// (get) Token: 0x0600317E RID: 12670 RVA: 0x0007CAC9 File Offset: 0x0007ACC9
		// (set) Token: 0x0600317F RID: 12671 RVA: 0x0007CAD1 File Offset: 0x0007ACD1
		[XmlAttribute]
		public double defaultRowHeight
		{
			get
			{
				return this.defaultRowHeightField;
			}
			set
			{
				this.defaultRowHeightField = value;
			}
		}

		// Token: 0x17001212 RID: 4626
		// (get) Token: 0x06003180 RID: 12672 RVA: 0x0007CADA File Offset: 0x0007ACDA
		// (set) Token: 0x06003181 RID: 12673 RVA: 0x0007CAE2 File Offset: 0x0007ACE2
		[XmlAttribute]
		[DefaultValue(false)]
		public bool customHeight
		{
			get
			{
				return this.customHeightField;
			}
			set
			{
				this.customHeightField = value;
			}
		}

		// Token: 0x17001213 RID: 4627
		// (get) Token: 0x06003182 RID: 12674 RVA: 0x0007CAEB File Offset: 0x0007ACEB
		// (set) Token: 0x06003183 RID: 12675 RVA: 0x0007CAF3 File Offset: 0x0007ACF3
		[DefaultValue(false)]
		[XmlAttribute]
		public bool zeroHeight
		{
			get
			{
				return this.zeroHeightField;
			}
			set
			{
				this.zeroHeightField = value;
			}
		}

		// Token: 0x17001214 RID: 4628
		// (get) Token: 0x06003184 RID: 12676 RVA: 0x0007CAFC File Offset: 0x0007ACFC
		// (set) Token: 0x06003185 RID: 12677 RVA: 0x0007CB04 File Offset: 0x0007AD04
		[XmlAttribute]
		[DefaultValue(false)]
		public bool thickTop
		{
			get
			{
				return this.thickTopField;
			}
			set
			{
				this.thickTopField = value;
			}
		}

		// Token: 0x17001215 RID: 4629
		// (get) Token: 0x06003186 RID: 12678 RVA: 0x0007CB0D File Offset: 0x0007AD0D
		// (set) Token: 0x06003187 RID: 12679 RVA: 0x0007CB15 File Offset: 0x0007AD15
		[XmlAttribute]
		[DefaultValue(false)]
		public bool thickBottom
		{
			get
			{
				return this.thickBottomField;
			}
			set
			{
				this.thickBottomField = value;
			}
		}

		// Token: 0x17001216 RID: 4630
		// (get) Token: 0x06003188 RID: 12680 RVA: 0x0007CB1E File Offset: 0x0007AD1E
		// (set) Token: 0x06003189 RID: 12681 RVA: 0x0007CB26 File Offset: 0x0007AD26
		[XmlAttribute]
		[DefaultValue(typeof(byte), "0")]
		public byte outlineLevelRow
		{
			get
			{
				return this.outlineLevelRowField;
			}
			set
			{
				this.outlineLevelRowField = value;
			}
		}

		// Token: 0x17001217 RID: 4631
		// (get) Token: 0x0600318A RID: 12682 RVA: 0x0007CB2F File Offset: 0x0007AD2F
		// (set) Token: 0x0600318B RID: 12683 RVA: 0x0007CB37 File Offset: 0x0007AD37
		[DefaultValue(typeof(byte), "0")]
		[XmlAttribute]
		public byte outlineLevelCol
		{
			get
			{
				return this.outlineLevelColField;
			}
			set
			{
				this.outlineLevelColField = value;
			}
		}

		// Token: 0x0600318C RID: 12684 RVA: 0x0007CB40 File Offset: 0x0007AD40
		public static CT_SheetFormatPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_SheetFormatPr
			{
				baseColWidth = XmlHelper.ReadUInt(node.Attributes["baseColWidth"]),
				defaultColWidth = XmlHelper.ReadDouble(node.Attributes["defaultColWidth"]),
				defaultRowHeight = XmlHelper.ReadDouble(node.Attributes["defaultRowHeight"]),
				customHeight = XmlHelper.ReadBool(node.Attributes["customHeight"]),
				zeroHeight = XmlHelper.ReadBool(node.Attributes["zeroHeight"]),
				thickTop = XmlHelper.ReadBool(node.Attributes["thickTop"]),
				outlineLevelRow = XmlHelper.ReadByte(node.Attributes["outlineLevelRow"]),
				outlineLevelCol = XmlHelper.ReadByte(node.Attributes["outlineLevelCol"]),
				thickBottom = XmlHelper.ReadBool(node.Attributes["thickBottom"])
			};
		}

		// Token: 0x0600318D RID: 12685 RVA: 0x0007CC4C File Offset: 0x0007AE4C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "baseColWidth", this.baseColWidth);
			XmlHelper.WriteAttribute(sw, "defaultColWidth", this.defaultColWidth);
			XmlHelper.WriteAttribute(sw, "defaultRowHeight", this.defaultRowHeight);
			XmlHelper.WriteAttribute(sw, "customHeight", this.customHeight, false);
			XmlHelper.WriteAttribute(sw, "zeroHeight", this.zeroHeight, false);
			XmlHelper.WriteAttribute(sw, "thickTop", this.thickTop, false);
			XmlHelper.WriteAttribute(sw, "thickBottom", this.thickBottom, false);
			XmlHelper.WriteAttribute(sw, "outlineLevelRow", (int)this.outlineLevelRow);
			XmlHelper.WriteAttribute(sw, "outlineLevelCol", (int)this.outlineLevelCol);
			sw.Write("/>");
		}

		// Token: 0x04001FB6 RID: 8118
		private uint baseColWidthField;

		// Token: 0x04001FB7 RID: 8119
		private double defaultColWidthField;

		// Token: 0x04001FB8 RID: 8120
		private double defaultRowHeightField;

		// Token: 0x04001FB9 RID: 8121
		private bool customHeightField;

		// Token: 0x04001FBA RID: 8122
		private bool zeroHeightField;

		// Token: 0x04001FBB RID: 8123
		private bool thickTopField;

		// Token: 0x04001FBC RID: 8124
		private bool thickBottomField;

		// Token: 0x04001FBD RID: 8125
		private byte outlineLevelRowField;

		// Token: 0x04001FBE RID: 8126
		private byte outlineLevelColField;
	}
}
