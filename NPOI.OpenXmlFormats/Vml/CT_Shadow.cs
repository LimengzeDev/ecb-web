using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;
using NPOI.OpenXmlFormats.Util;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005B0 RID: 1456
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:vml", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml")]
	[Serializable]
	public class CT_Shadow
	{
		// Token: 0x06003A09 RID: 14857 RVA: 0x0008BE48 File Offset: 0x0008A048
		public static CT_Shadow Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Shadow ct_Shadow = new CT_Shadow();
			ct_Shadow.id = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["id"]);
			if (node.Attributes["on"] != null)
			{
				ct_Shadow.on = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse2(node.Attributes["on"]);
			}
			if (node.Attributes["type"] != null)
			{
				ct_Shadow.type = (ST_ShadowType)Enum.Parse(typeof(ST_ShadowType), node.Attributes["type"].Value);
			}
			if (node.Attributes["obscured"] != null)
			{
				ct_Shadow.obscured = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse2(node.Attributes["obscured"]);
			}
			ct_Shadow.color = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["color"]);
			ct_Shadow.opacity = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["opacity"]);
			ct_Shadow.offset = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["offset"]);
			ct_Shadow.color2 = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["color2"]);
			ct_Shadow.offset2 = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["offset2"]);
			ct_Shadow.origin = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["origin"]);
			ct_Shadow.matrix = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["matrix"]);
			return ct_Shadow;
		}

		// Token: 0x06003A0A RID: 14858 RVA: 0x0008BFD4 File Offset: 0x0008A1D4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<v:{0}", nodeName));
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "id", this.id);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "on", this.on);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "type", this.type.ToString());
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "obscured", this.obscured);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "color", this.color);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "opacity", this.opacity);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "offset", this.offset);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "color2", this.color2);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "offset2", this.offset2);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "origin", this.origin);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "matrix", this.matrix);
			sw.Write(">");
			sw.Write(string.Format("</v:{0}>", nodeName));
		}

		// Token: 0x17001592 RID: 5522
		// (get) Token: 0x06003A0B RID: 14859 RVA: 0x0008C0D3 File Offset: 0x0008A2D3
		// (set) Token: 0x06003A0C RID: 14860 RVA: 0x0008C0DB File Offset: 0x0008A2DB
		[XmlAttribute]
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

		// Token: 0x17001593 RID: 5523
		// (get) Token: 0x06003A0D RID: 14861 RVA: 0x0008C0E4 File Offset: 0x0008A2E4
		// (set) Token: 0x06003A0E RID: 14862 RVA: 0x0008C0EC File Offset: 0x0008A2EC
		[XmlAttribute]
		public ST_TrueFalse on
		{
			get
			{
				return this.onField;
			}
			set
			{
				this.onField = value;
			}
		}

		// Token: 0x17001594 RID: 5524
		// (get) Token: 0x06003A0F RID: 14863 RVA: 0x0008C0F5 File Offset: 0x0008A2F5
		// (set) Token: 0x06003A10 RID: 14864 RVA: 0x0008C0FD File Offset: 0x0008A2FD
		[XmlIgnore]
		public bool onSpecified
		{
			get
			{
				return this.onFieldSpecified;
			}
			set
			{
				this.onFieldSpecified = value;
			}
		}

		// Token: 0x17001595 RID: 5525
		// (get) Token: 0x06003A11 RID: 14865 RVA: 0x0008C106 File Offset: 0x0008A306
		// (set) Token: 0x06003A12 RID: 14866 RVA: 0x0008C10E File Offset: 0x0008A30E
		[XmlAttribute]
		public ST_ShadowType type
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

		// Token: 0x17001596 RID: 5526
		// (get) Token: 0x06003A13 RID: 14867 RVA: 0x0008C117 File Offset: 0x0008A317
		// (set) Token: 0x06003A14 RID: 14868 RVA: 0x0008C11F File Offset: 0x0008A31F
		[XmlIgnore]
		public bool typeSpecified
		{
			get
			{
				return this.typeFieldSpecified;
			}
			set
			{
				this.typeFieldSpecified = value;
			}
		}

		// Token: 0x17001597 RID: 5527
		// (get) Token: 0x06003A15 RID: 14869 RVA: 0x0008C128 File Offset: 0x0008A328
		// (set) Token: 0x06003A16 RID: 14870 RVA: 0x0008C130 File Offset: 0x0008A330
		[XmlAttribute]
		public ST_TrueFalse obscured
		{
			get
			{
				return this.obscuredField;
			}
			set
			{
				this.obscuredField = value;
			}
		}

		// Token: 0x17001598 RID: 5528
		// (get) Token: 0x06003A17 RID: 14871 RVA: 0x0008C139 File Offset: 0x0008A339
		// (set) Token: 0x06003A18 RID: 14872 RVA: 0x0008C141 File Offset: 0x0008A341
		[XmlIgnore]
		public bool obscuredSpecified
		{
			get
			{
				return this.obscuredFieldSpecified;
			}
			set
			{
				this.obscuredFieldSpecified = value;
			}
		}

		// Token: 0x17001599 RID: 5529
		// (get) Token: 0x06003A19 RID: 14873 RVA: 0x0008C14A File Offset: 0x0008A34A
		// (set) Token: 0x06003A1A RID: 14874 RVA: 0x0008C152 File Offset: 0x0008A352
		[XmlAttribute]
		public string color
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

		// Token: 0x1700159A RID: 5530
		// (get) Token: 0x06003A1B RID: 14875 RVA: 0x0008C15B File Offset: 0x0008A35B
		// (set) Token: 0x06003A1C RID: 14876 RVA: 0x0008C163 File Offset: 0x0008A363
		[XmlAttribute]
		public string opacity
		{
			get
			{
				return this.opacityField;
			}
			set
			{
				this.opacityField = value;
			}
		}

		// Token: 0x1700159B RID: 5531
		// (get) Token: 0x06003A1D RID: 14877 RVA: 0x0008C16C File Offset: 0x0008A36C
		// (set) Token: 0x06003A1E RID: 14878 RVA: 0x0008C174 File Offset: 0x0008A374
		[XmlAttribute]
		public string offset
		{
			get
			{
				return this.offsetField;
			}
			set
			{
				this.offsetField = value;
			}
		}

		// Token: 0x1700159C RID: 5532
		// (get) Token: 0x06003A1F RID: 14879 RVA: 0x0008C17D File Offset: 0x0008A37D
		// (set) Token: 0x06003A20 RID: 14880 RVA: 0x0008C185 File Offset: 0x0008A385
		[XmlAttribute]
		public string color2
		{
			get
			{
				return this.color2Field;
			}
			set
			{
				this.color2Field = value;
			}
		}

		// Token: 0x1700159D RID: 5533
		// (get) Token: 0x06003A21 RID: 14881 RVA: 0x0008C18E File Offset: 0x0008A38E
		// (set) Token: 0x06003A22 RID: 14882 RVA: 0x0008C196 File Offset: 0x0008A396
		[XmlAttribute]
		public string offset2
		{
			get
			{
				return this.offset2Field;
			}
			set
			{
				this.offset2Field = value;
			}
		}

		// Token: 0x1700159E RID: 5534
		// (get) Token: 0x06003A23 RID: 14883 RVA: 0x0008C19F File Offset: 0x0008A39F
		// (set) Token: 0x06003A24 RID: 14884 RVA: 0x0008C1A7 File Offset: 0x0008A3A7
		[XmlAttribute]
		public string origin
		{
			get
			{
				return this.originField;
			}
			set
			{
				this.originField = value;
			}
		}

		// Token: 0x1700159F RID: 5535
		// (get) Token: 0x06003A25 RID: 14885 RVA: 0x0008C1B0 File Offset: 0x0008A3B0
		// (set) Token: 0x06003A26 RID: 14886 RVA: 0x0008C1B8 File Offset: 0x0008A3B8
		[XmlAttribute]
		public string matrix
		{
			get
			{
				return this.matrixField;
			}
			set
			{
				this.matrixField = value;
			}
		}

		// Token: 0x0400246C RID: 9324
		private string idField;

		// Token: 0x0400246D RID: 9325
		private ST_TrueFalse onField;

		// Token: 0x0400246E RID: 9326
		private bool onFieldSpecified;

		// Token: 0x0400246F RID: 9327
		private ST_ShadowType typeField;

		// Token: 0x04002470 RID: 9328
		private bool typeFieldSpecified;

		// Token: 0x04002471 RID: 9329
		private ST_TrueFalse obscuredField;

		// Token: 0x04002472 RID: 9330
		private bool obscuredFieldSpecified;

		// Token: 0x04002473 RID: 9331
		private string colorField;

		// Token: 0x04002474 RID: 9332
		private string opacityField;

		// Token: 0x04002475 RID: 9333
		private string offsetField;

		// Token: 0x04002476 RID: 9334
		private string color2Field;

		// Token: 0x04002477 RID: 9335
		private string offset2Field;

		// Token: 0x04002478 RID: 9336
		private string originField;

		// Token: 0x04002479 RID: 9337
		private string matrixField;
	}
}
