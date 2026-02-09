using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000269 RID: 617
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_CellAlignment
	{
		// Token: 0x06001A59 RID: 6745 RVA: 0x0003EFDC File Offset: 0x0003D1DC
		public static CT_CellAlignment Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CellAlignment ct_CellAlignment = new CT_CellAlignment();
			if (node.Attributes["horizontal"] != null)
			{
				ct_CellAlignment.horizontal = (ST_HorizontalAlignment)Enum.Parse(typeof(ST_HorizontalAlignment), node.Attributes["horizontal"].Value);
			}
			if (node.Attributes["vertical"] != null)
			{
				ct_CellAlignment.vertical = (ST_VerticalAlignment)Enum.Parse(typeof(ST_VerticalAlignment), node.Attributes["vertical"].Value);
			}
			ct_CellAlignment.textRotation = XmlHelper.ReadLong(node.Attributes["textRotation"]);
			ct_CellAlignment.wrapText = XmlHelper.ReadBool(node.Attributes["wrapText"]);
			ct_CellAlignment.indent = XmlHelper.ReadLong(node.Attributes["indent"]);
			ct_CellAlignment.relativeIndent = XmlHelper.ReadInt(node.Attributes["relativeIndent"]);
			ct_CellAlignment.justifyLastLine = XmlHelper.ReadBool(node.Attributes["justifyLastLine"]);
			ct_CellAlignment.shrinkToFit = XmlHelper.ReadBool(node.Attributes["shrinkToFit"]);
			ct_CellAlignment.readingOrder = XmlHelper.ReadLong(node.Attributes["readingOrder"]);
			return ct_CellAlignment;
		}

		// Token: 0x06001A5A RID: 6746 RVA: 0x0003F134 File Offset: 0x0003D334
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			if (this.horizontal != ST_HorizontalAlignment.general)
			{
				XmlHelper.WriteAttribute(sw, "horizontal", this.horizontal.ToString());
			}
			if (this.vertical != ST_VerticalAlignment.bottom)
			{
				XmlHelper.WriteAttribute(sw, "vertical", this.vertical.ToString());
			}
			XmlHelper.WriteAttribute(sw, "textRotation", (double)this.textRotation);
			if (this.wrapText)
			{
				XmlHelper.WriteAttribute(sw, "wrapText", this.wrapText);
			}
			XmlHelper.WriteAttribute(sw, "indent", (double)this.indent);
			XmlHelper.WriteAttribute(sw, "relativeIndent", this.relativeIndent);
			if (this.justifyLastLine)
			{
				XmlHelper.WriteAttribute(sw, "justifyLastLine", this.justifyLastLine);
			}
			if (this.shrinkToFit)
			{
				XmlHelper.WriteAttribute(sw, "shrinkToFit", this.shrinkToFit);
			}
			XmlHelper.WriteAttribute(sw, "readingOrder", (double)this.readingOrder);
			sw.Write("/>");
		}

		// Token: 0x06001A5B RID: 6747 RVA: 0x0003F236 File Offset: 0x0003D436
		public bool IsSetHorizontal()
		{
			return this.horizontalFieldSpecified;
		}

		// Token: 0x06001A5C RID: 6748 RVA: 0x0003F23E File Offset: 0x0003D43E
		public bool IsSetVertical()
		{
			return this.verticalFieldSpecified;
		}

		// Token: 0x170009FE RID: 2558
		// (get) Token: 0x06001A5D RID: 6749 RVA: 0x0003F246 File Offset: 0x0003D446
		// (set) Token: 0x06001A5E RID: 6750 RVA: 0x0003F24E File Offset: 0x0003D44E
		[DefaultValue(ST_HorizontalAlignment.general)]
		[XmlAttribute]
		public ST_HorizontalAlignment horizontal
		{
			get
			{
				return this.horizontalField;
			}
			set
			{
				this.horizontalField = value;
				this.horizontalFieldSpecified = true;
			}
		}

		// Token: 0x170009FF RID: 2559
		// (get) Token: 0x06001A5F RID: 6751 RVA: 0x0003F25E File Offset: 0x0003D45E
		// (set) Token: 0x06001A60 RID: 6752 RVA: 0x0003F266 File Offset: 0x0003D466
		[XmlIgnore]
		public bool horizontalSpecified
		{
			get
			{
				return this.horizontalFieldSpecified;
			}
			set
			{
				this.horizontalFieldSpecified = value;
			}
		}

		// Token: 0x17000A00 RID: 2560
		// (get) Token: 0x06001A61 RID: 6753 RVA: 0x0003F26F File Offset: 0x0003D46F
		// (set) Token: 0x06001A62 RID: 6754 RVA: 0x0003F277 File Offset: 0x0003D477
		[DefaultValue(ST_VerticalAlignment.bottom)]
		[XmlAttribute]
		public ST_VerticalAlignment vertical
		{
			get
			{
				return this.verticalField;
			}
			set
			{
				this.verticalField = value;
				this.verticalFieldSpecified = true;
			}
		}

		// Token: 0x17000A01 RID: 2561
		// (get) Token: 0x06001A63 RID: 6755 RVA: 0x0003F287 File Offset: 0x0003D487
		// (set) Token: 0x06001A64 RID: 6756 RVA: 0x0003F28F File Offset: 0x0003D48F
		[XmlIgnore]
		public bool verticalSpecified
		{
			get
			{
				return this.verticalFieldSpecified;
			}
			set
			{
				this.verticalFieldSpecified = value;
			}
		}

		// Token: 0x17000A02 RID: 2562
		// (get) Token: 0x06001A65 RID: 6757 RVA: 0x0003F298 File Offset: 0x0003D498
		// (set) Token: 0x06001A66 RID: 6758 RVA: 0x0003F2A0 File Offset: 0x0003D4A0
		[XmlAttribute]
		public long textRotation
		{
			get
			{
				return this.textRotationField;
			}
			set
			{
				this.textRotationField = value;
				this.textRotationFieldSpecified = true;
			}
		}

		// Token: 0x17000A03 RID: 2563
		// (get) Token: 0x06001A67 RID: 6759 RVA: 0x0003F2B0 File Offset: 0x0003D4B0
		// (set) Token: 0x06001A68 RID: 6760 RVA: 0x0003F2B8 File Offset: 0x0003D4B8
		[XmlIgnore]
		public bool textRotationSpecified
		{
			get
			{
				return this.textRotationFieldSpecified;
			}
			set
			{
				this.textRotationFieldSpecified = value;
			}
		}

		// Token: 0x17000A04 RID: 2564
		// (get) Token: 0x06001A69 RID: 6761 RVA: 0x0003F2C1 File Offset: 0x0003D4C1
		// (set) Token: 0x06001A6A RID: 6762 RVA: 0x0003F2C9 File Offset: 0x0003D4C9
		[XmlAttribute]
		public bool wrapText
		{
			get
			{
				return this.wrapTextField;
			}
			set
			{
				this.wrapTextField = value;
				this.wrapTextSpecified = true;
			}
		}

		// Token: 0x17000A05 RID: 2565
		// (get) Token: 0x06001A6B RID: 6763 RVA: 0x0003F2D9 File Offset: 0x0003D4D9
		// (set) Token: 0x06001A6C RID: 6764 RVA: 0x0003F2E1 File Offset: 0x0003D4E1
		[XmlIgnore]
		public bool wrapTextSpecified
		{
			get
			{
				return this.wrapTextFieldSpecified;
			}
			set
			{
				this.wrapTextFieldSpecified = value;
			}
		}

		// Token: 0x17000A06 RID: 2566
		// (get) Token: 0x06001A6D RID: 6765 RVA: 0x0003F2EA File Offset: 0x0003D4EA
		// (set) Token: 0x06001A6E RID: 6766 RVA: 0x0003F2F2 File Offset: 0x0003D4F2
		[XmlAttribute]
		public long indent
		{
			get
			{
				return this.indentField;
			}
			set
			{
				this.indentField = value;
				this.indentSpecified = true;
			}
		}

		// Token: 0x17000A07 RID: 2567
		// (get) Token: 0x06001A6F RID: 6767 RVA: 0x0003F302 File Offset: 0x0003D502
		// (set) Token: 0x06001A70 RID: 6768 RVA: 0x0003F30A File Offset: 0x0003D50A
		[XmlIgnore]
		public bool indentSpecified
		{
			get
			{
				return this.indentFieldSpecified;
			}
			set
			{
				this.indentFieldSpecified = value;
			}
		}

		// Token: 0x17000A08 RID: 2568
		// (get) Token: 0x06001A71 RID: 6769 RVA: 0x0003F313 File Offset: 0x0003D513
		// (set) Token: 0x06001A72 RID: 6770 RVA: 0x0003F31B File Offset: 0x0003D51B
		[XmlAttribute]
		public int relativeIndent
		{
			get
			{
				return this.relativeIndentField;
			}
			set
			{
				this.relativeIndentField = value;
				this.relativeIndentSpecified = true;
			}
		}

		// Token: 0x17000A09 RID: 2569
		// (get) Token: 0x06001A73 RID: 6771 RVA: 0x0003F32B File Offset: 0x0003D52B
		// (set) Token: 0x06001A74 RID: 6772 RVA: 0x0003F333 File Offset: 0x0003D533
		[XmlIgnore]
		public bool relativeIndentSpecified
		{
			get
			{
				return this.relativeIndentFieldSpecified;
			}
			set
			{
				this.relativeIndentFieldSpecified = value;
			}
		}

		// Token: 0x17000A0A RID: 2570
		// (get) Token: 0x06001A75 RID: 6773 RVA: 0x0003F33C File Offset: 0x0003D53C
		// (set) Token: 0x06001A76 RID: 6774 RVA: 0x0003F344 File Offset: 0x0003D544
		[XmlAttribute]
		public bool justifyLastLine
		{
			get
			{
				return this.justifyLastLineField;
			}
			set
			{
				this.justifyLastLineField = value;
				this.justifyLastLineSpecified = true;
			}
		}

		// Token: 0x17000A0B RID: 2571
		// (get) Token: 0x06001A77 RID: 6775 RVA: 0x0003F354 File Offset: 0x0003D554
		// (set) Token: 0x06001A78 RID: 6776 RVA: 0x0003F35C File Offset: 0x0003D55C
		[XmlIgnore]
		public bool justifyLastLineSpecified
		{
			get
			{
				return this.justifyLastLineFieldSpecified;
			}
			set
			{
				this.justifyLastLineFieldSpecified = value;
			}
		}

		// Token: 0x17000A0C RID: 2572
		// (get) Token: 0x06001A79 RID: 6777 RVA: 0x0003F365 File Offset: 0x0003D565
		// (set) Token: 0x06001A7A RID: 6778 RVA: 0x0003F36D File Offset: 0x0003D56D
		[XmlAttribute]
		public bool shrinkToFit
		{
			get
			{
				return this.shrinkToFitField;
			}
			set
			{
				this.shrinkToFitField = value;
				this.shrinkToFitSpecified = true;
			}
		}

		// Token: 0x17000A0D RID: 2573
		// (get) Token: 0x06001A7B RID: 6779 RVA: 0x0003F37D File Offset: 0x0003D57D
		// (set) Token: 0x06001A7C RID: 6780 RVA: 0x0003F385 File Offset: 0x0003D585
		[XmlIgnore]
		public bool shrinkToFitSpecified
		{
			get
			{
				return this.shrinkToFitFieldSpecified;
			}
			set
			{
				this.shrinkToFitFieldSpecified = value;
			}
		}

		// Token: 0x17000A0E RID: 2574
		// (get) Token: 0x06001A7D RID: 6781 RVA: 0x0003F38E File Offset: 0x0003D58E
		// (set) Token: 0x06001A7E RID: 6782 RVA: 0x0003F396 File Offset: 0x0003D596
		[XmlAttribute]
		public long readingOrder
		{
			get
			{
				return this.readingOrderField;
			}
			set
			{
				this.readingOrderField = value;
				this.readingOrderSpecified = true;
			}
		}

		// Token: 0x17000A0F RID: 2575
		// (get) Token: 0x06001A7F RID: 6783 RVA: 0x0003F3A6 File Offset: 0x0003D5A6
		// (set) Token: 0x06001A80 RID: 6784 RVA: 0x0003F3AE File Offset: 0x0003D5AE
		[XmlIgnore]
		public bool readingOrderSpecified
		{
			get
			{
				return this.readingOrderFieldSpecified;
			}
			set
			{
				this.readingOrderFieldSpecified = value;
			}
		}

		// Token: 0x06001A81 RID: 6785 RVA: 0x0003F3B8 File Offset: 0x0003D5B8
		internal CT_CellAlignment Copy()
		{
			return new CT_CellAlignment
			{
				horizontal = this.horizontal,
				vertical = this.vertical,
				wrapText = this.wrapText,
				shrinkToFit = this.shrinkToFit,
				textRotation = this.textRotation,
				justifyLastLine = this.justifyLastLine,
				readingOrder = this.readingOrder,
				relativeIndent = this.relativeIndent,
				indent = this.indent
			};
		}

		// Token: 0x04000E1D RID: 3613
		private ST_HorizontalAlignment horizontalField;

		// Token: 0x04000E1E RID: 3614
		private bool horizontalFieldSpecified;

		// Token: 0x04000E1F RID: 3615
		private ST_VerticalAlignment verticalField = ST_VerticalAlignment.bottom;

		// Token: 0x04000E20 RID: 3616
		private bool verticalFieldSpecified;

		// Token: 0x04000E21 RID: 3617
		private long textRotationField;

		// Token: 0x04000E22 RID: 3618
		private bool textRotationFieldSpecified;

		// Token: 0x04000E23 RID: 3619
		private bool wrapTextField;

		// Token: 0x04000E24 RID: 3620
		private bool wrapTextFieldSpecified;

		// Token: 0x04000E25 RID: 3621
		private long indentField;

		// Token: 0x04000E26 RID: 3622
		private bool indentFieldSpecified;

		// Token: 0x04000E27 RID: 3623
		private int relativeIndentField;

		// Token: 0x04000E28 RID: 3624
		private bool relativeIndentFieldSpecified;

		// Token: 0x04000E29 RID: 3625
		private bool justifyLastLineField;

		// Token: 0x04000E2A RID: 3626
		private bool justifyLastLineFieldSpecified;

		// Token: 0x04000E2B RID: 3627
		private bool shrinkToFitField;

		// Token: 0x04000E2C RID: 3628
		private bool shrinkToFitFieldSpecified;

		// Token: 0x04000E2D RID: 3629
		private long readingOrderField;

		// Token: 0x04000E2E RID: 3630
		private bool readingOrderFieldSpecified;
	}
}
