using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;
using NPOI.OpenXmlFormats.Util;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005D8 RID: 1496
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = true)]
	[Serializable]
	public class CT_Lock
	{
		// Token: 0x170016BE RID: 5822
		// (get) Token: 0x06003C8A RID: 15498 RVA: 0x0008F0E2 File Offset: 0x0008D2E2
		// (set) Token: 0x06003C8B RID: 15499 RVA: 0x0008F0EA File Offset: 0x0008D2EA
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "urn:schemas-microsoft-com:vml")]
		public ST_Ext ext
		{
			get
			{
				return this.extField;
			}
			set
			{
				this.extField = value;
			}
		}

		// Token: 0x170016BF RID: 5823
		// (get) Token: 0x06003C8C RID: 15500 RVA: 0x0008F0F3 File Offset: 0x0008D2F3
		[XmlIgnore]
		public bool extSpecified
		{
			get
			{
				return ST_Ext.NONE != this.extField;
			}
		}

		// Token: 0x170016C0 RID: 5824
		// (get) Token: 0x06003C8D RID: 15501 RVA: 0x0008F101 File Offset: 0x0008D301
		// (set) Token: 0x06003C8E RID: 15502 RVA: 0x0008F109 File Offset: 0x0008D309
		[XmlAttribute]
		public ST_TrueFalse position
		{
			get
			{
				return this.positionField;
			}
			set
			{
				this.positionField = value;
			}
		}

		// Token: 0x170016C1 RID: 5825
		// (get) Token: 0x06003C8F RID: 15503 RVA: 0x0008F112 File Offset: 0x0008D312
		// (set) Token: 0x06003C90 RID: 15504 RVA: 0x0008F11A File Offset: 0x0008D31A
		[XmlIgnore]
		public bool positionSpecified
		{
			get
			{
				return this.positionFieldSpecified;
			}
			set
			{
				this.positionFieldSpecified = value;
			}
		}

		// Token: 0x170016C2 RID: 5826
		// (get) Token: 0x06003C91 RID: 15505 RVA: 0x0008F123 File Offset: 0x0008D323
		// (set) Token: 0x06003C92 RID: 15506 RVA: 0x0008F12B File Offset: 0x0008D32B
		[XmlAttribute]
		public ST_TrueFalse selection
		{
			get
			{
				return this.selectionField;
			}
			set
			{
				this.selectionField = value;
			}
		}

		// Token: 0x170016C3 RID: 5827
		// (get) Token: 0x06003C93 RID: 15507 RVA: 0x0008F134 File Offset: 0x0008D334
		// (set) Token: 0x06003C94 RID: 15508 RVA: 0x0008F13C File Offset: 0x0008D33C
		[XmlIgnore]
		public bool selectionSpecified
		{
			get
			{
				return this.selectionFieldSpecified;
			}
			set
			{
				this.selectionFieldSpecified = value;
			}
		}

		// Token: 0x170016C4 RID: 5828
		// (get) Token: 0x06003C95 RID: 15509 RVA: 0x0008F145 File Offset: 0x0008D345
		// (set) Token: 0x06003C96 RID: 15510 RVA: 0x0008F14D File Offset: 0x0008D34D
		[XmlAttribute]
		public ST_TrueFalse grouping
		{
			get
			{
				return this.groupingField;
			}
			set
			{
				this.groupingField = value;
			}
		}

		// Token: 0x170016C5 RID: 5829
		// (get) Token: 0x06003C97 RID: 15511 RVA: 0x0008F156 File Offset: 0x0008D356
		// (set) Token: 0x06003C98 RID: 15512 RVA: 0x0008F15E File Offset: 0x0008D35E
		[XmlIgnore]
		public bool groupingSpecified
		{
			get
			{
				return this.groupingFieldSpecified;
			}
			set
			{
				this.groupingFieldSpecified = value;
			}
		}

		// Token: 0x170016C6 RID: 5830
		// (get) Token: 0x06003C99 RID: 15513 RVA: 0x0008F167 File Offset: 0x0008D367
		// (set) Token: 0x06003C9A RID: 15514 RVA: 0x0008F16F File Offset: 0x0008D36F
		[XmlAttribute]
		public ST_TrueFalse ungrouping
		{
			get
			{
				return this.ungroupingField;
			}
			set
			{
				this.ungroupingField = value;
			}
		}

		// Token: 0x170016C7 RID: 5831
		// (get) Token: 0x06003C9B RID: 15515 RVA: 0x0008F178 File Offset: 0x0008D378
		// (set) Token: 0x06003C9C RID: 15516 RVA: 0x0008F180 File Offset: 0x0008D380
		[XmlIgnore]
		public bool ungroupingSpecified
		{
			get
			{
				return this.ungroupingFieldSpecified;
			}
			set
			{
				this.ungroupingFieldSpecified = value;
			}
		}

		// Token: 0x170016C8 RID: 5832
		// (get) Token: 0x06003C9D RID: 15517 RVA: 0x0008F189 File Offset: 0x0008D389
		// (set) Token: 0x06003C9E RID: 15518 RVA: 0x0008F191 File Offset: 0x0008D391
		[XmlAttribute]
		public ST_TrueFalse rotation
		{
			get
			{
				return this.rotationField;
			}
			set
			{
				this.rotationField = value;
			}
		}

		// Token: 0x170016C9 RID: 5833
		// (get) Token: 0x06003C9F RID: 15519 RVA: 0x0008F19A File Offset: 0x0008D39A
		// (set) Token: 0x06003CA0 RID: 15520 RVA: 0x0008F1A2 File Offset: 0x0008D3A2
		[XmlIgnore]
		public bool rotationSpecified
		{
			get
			{
				return this.rotationFieldSpecified;
			}
			set
			{
				this.rotationFieldSpecified = value;
			}
		}

		// Token: 0x170016CA RID: 5834
		// (get) Token: 0x06003CA1 RID: 15521 RVA: 0x0008F1AB File Offset: 0x0008D3AB
		// (set) Token: 0x06003CA2 RID: 15522 RVA: 0x0008F1B3 File Offset: 0x0008D3B3
		[XmlAttribute]
		public ST_TrueFalse cropping
		{
			get
			{
				return this.croppingField;
			}
			set
			{
				this.croppingField = value;
			}
		}

		// Token: 0x170016CB RID: 5835
		// (get) Token: 0x06003CA3 RID: 15523 RVA: 0x0008F1BC File Offset: 0x0008D3BC
		// (set) Token: 0x06003CA4 RID: 15524 RVA: 0x0008F1C4 File Offset: 0x0008D3C4
		[XmlIgnore]
		public bool croppingSpecified
		{
			get
			{
				return this.croppingFieldSpecified;
			}
			set
			{
				this.croppingFieldSpecified = value;
			}
		}

		// Token: 0x170016CC RID: 5836
		// (get) Token: 0x06003CA5 RID: 15525 RVA: 0x0008F1CD File Offset: 0x0008D3CD
		// (set) Token: 0x06003CA6 RID: 15526 RVA: 0x0008F1D5 File Offset: 0x0008D3D5
		[XmlAttribute]
		public ST_TrueFalse verticies
		{
			get
			{
				return this.verticiesField;
			}
			set
			{
				this.verticiesField = value;
			}
		}

		// Token: 0x170016CD RID: 5837
		// (get) Token: 0x06003CA7 RID: 15527 RVA: 0x0008F1DE File Offset: 0x0008D3DE
		// (set) Token: 0x06003CA8 RID: 15528 RVA: 0x0008F1E6 File Offset: 0x0008D3E6
		[XmlIgnore]
		public bool verticiesSpecified
		{
			get
			{
				return this.verticiesFieldSpecified;
			}
			set
			{
				this.verticiesFieldSpecified = value;
			}
		}

		// Token: 0x170016CE RID: 5838
		// (get) Token: 0x06003CA9 RID: 15529 RVA: 0x0008F1EF File Offset: 0x0008D3EF
		// (set) Token: 0x06003CAA RID: 15530 RVA: 0x0008F1F7 File Offset: 0x0008D3F7
		[XmlAttribute]
		public ST_TrueFalse adjusthandles
		{
			get
			{
				return this.adjusthandlesField;
			}
			set
			{
				this.adjusthandlesField = value;
			}
		}

		// Token: 0x170016CF RID: 5839
		// (get) Token: 0x06003CAB RID: 15531 RVA: 0x0008F200 File Offset: 0x0008D400
		// (set) Token: 0x06003CAC RID: 15532 RVA: 0x0008F208 File Offset: 0x0008D408
		[XmlIgnore]
		public bool adjusthandlesSpecified
		{
			get
			{
				return this.adjusthandlesFieldSpecified;
			}
			set
			{
				this.adjusthandlesFieldSpecified = value;
			}
		}

		// Token: 0x170016D0 RID: 5840
		// (get) Token: 0x06003CAD RID: 15533 RVA: 0x0008F211 File Offset: 0x0008D411
		// (set) Token: 0x06003CAE RID: 15534 RVA: 0x0008F219 File Offset: 0x0008D419
		[XmlAttribute]
		public ST_TrueFalse text
		{
			get
			{
				return this.textField;
			}
			set
			{
				this.textField = value;
			}
		}

		// Token: 0x170016D1 RID: 5841
		// (get) Token: 0x06003CAF RID: 15535 RVA: 0x0008F222 File Offset: 0x0008D422
		// (set) Token: 0x06003CB0 RID: 15536 RVA: 0x0008F22A File Offset: 0x0008D42A
		[XmlIgnore]
		public bool textSpecified
		{
			get
			{
				return this.textFieldSpecified;
			}
			set
			{
				this.textFieldSpecified = value;
			}
		}

		// Token: 0x170016D2 RID: 5842
		// (get) Token: 0x06003CB1 RID: 15537 RVA: 0x0008F233 File Offset: 0x0008D433
		// (set) Token: 0x06003CB2 RID: 15538 RVA: 0x0008F23B File Offset: 0x0008D43B
		[XmlAttribute]
		public ST_TrueFalse aspectratio
		{
			get
			{
				return this.aspectratioField;
			}
			set
			{
				this.aspectratioField = value;
			}
		}

		// Token: 0x170016D3 RID: 5843
		// (get) Token: 0x06003CB3 RID: 15539 RVA: 0x0008F244 File Offset: 0x0008D444
		// (set) Token: 0x06003CB4 RID: 15540 RVA: 0x0008F24C File Offset: 0x0008D44C
		[XmlIgnore]
		public bool aspectratioSpecified
		{
			get
			{
				return this.aspectratioFieldSpecified;
			}
			set
			{
				this.aspectratioFieldSpecified = value;
			}
		}

		// Token: 0x170016D4 RID: 5844
		// (get) Token: 0x06003CB5 RID: 15541 RVA: 0x0008F255 File Offset: 0x0008D455
		// (set) Token: 0x06003CB6 RID: 15542 RVA: 0x0008F25D File Offset: 0x0008D45D
		[XmlAttribute]
		public ST_TrueFalse shapetype
		{
			get
			{
				return this.shapetypeField;
			}
			set
			{
				this.shapetypeField = value;
			}
		}

		// Token: 0x170016D5 RID: 5845
		// (get) Token: 0x06003CB7 RID: 15543 RVA: 0x0008F266 File Offset: 0x0008D466
		// (set) Token: 0x06003CB8 RID: 15544 RVA: 0x0008F26E File Offset: 0x0008D46E
		[XmlIgnore]
		public bool shapetypeSpecified
		{
			get
			{
				return this.shapetypeFieldSpecified;
			}
			set
			{
				this.shapetypeFieldSpecified = value;
			}
		}

		// Token: 0x06003CB9 RID: 15545 RVA: 0x0008F278 File Offset: 0x0008D478
		public static CT_Lock Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Lock ct_Lock = new CT_Lock();
			if (node.Attributes["v:ext"] != null)
			{
				ct_Lock.ext = (ST_Ext)Enum.Parse(typeof(ST_Ext), node.Attributes["v:ext"].Value);
			}
			if (node.Attributes["position"] != null)
			{
				ct_Lock.position = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse(node.Attributes["position"]);
			}
			if (node.Attributes["selection"] != null)
			{
				ct_Lock.selection = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse(node.Attributes["selection"]);
			}
			if (node.Attributes["grouping"] != null)
			{
				ct_Lock.grouping = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse(node.Attributes["grouping"]);
			}
			if (node.Attributes["ungrouping"] != null)
			{
				ct_Lock.ungrouping = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse(node.Attributes["ungrouping"]);
			}
			if (node.Attributes["rotation"] != null)
			{
				ct_Lock.rotation = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse(node.Attributes["rotation"]);
			}
			if (node.Attributes["cropping"] != null)
			{
				ct_Lock.cropping = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse(node.Attributes["cropping"]);
			}
			if (node.Attributes["verticies"] != null)
			{
				ct_Lock.verticies = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse(node.Attributes["verticies"]);
			}
			if (node.Attributes["adjusthandles"] != null)
			{
				ct_Lock.adjusthandles = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse(node.Attributes["adjusthandles"]);
			}
			if (node.Attributes["text"] != null)
			{
				ct_Lock.text = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse(node.Attributes["text"]);
			}
			if (node.Attributes["aspectratio"] != null)
			{
				ct_Lock.aspectratio = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse(node.Attributes["aspectratio"]);
			}
			if (node.Attributes["shapetype"] != null)
			{
				ct_Lock.shapetype = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse(node.Attributes["shapetype"]);
			}
			return ct_Lock;
		}

		// Token: 0x06003CBA RID: 15546 RVA: 0x0008F4C4 File Offset: 0x0008D6C4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<o:{0}", nodeName));
			if (this.ext != ST_Ext.NONE)
			{
				NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "v:ext", this.ext.ToString());
			}
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "position", this.position);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "selection", this.selection);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "grouping", this.grouping);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "ungrouping", this.ungrouping);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "rotation", this.rotation);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "cropping", this.cropping);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "verticies", this.verticies);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "adjusthandles", this.adjusthandles);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "text", this.text);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "aspectratio", this.aspectratio);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "shapetype", this.shapetype);
			sw.Write("/>");
		}

		// Token: 0x04002655 RID: 9813
		private ST_Ext extField;

		// Token: 0x04002656 RID: 9814
		private ST_TrueFalse positionField;

		// Token: 0x04002657 RID: 9815
		private bool positionFieldSpecified;

		// Token: 0x04002658 RID: 9816
		private ST_TrueFalse selectionField;

		// Token: 0x04002659 RID: 9817
		private bool selectionFieldSpecified;

		// Token: 0x0400265A RID: 9818
		private ST_TrueFalse groupingField;

		// Token: 0x0400265B RID: 9819
		private bool groupingFieldSpecified;

		// Token: 0x0400265C RID: 9820
		private ST_TrueFalse ungroupingField;

		// Token: 0x0400265D RID: 9821
		private bool ungroupingFieldSpecified;

		// Token: 0x0400265E RID: 9822
		private ST_TrueFalse rotationField;

		// Token: 0x0400265F RID: 9823
		private bool rotationFieldSpecified;

		// Token: 0x04002660 RID: 9824
		private ST_TrueFalse croppingField;

		// Token: 0x04002661 RID: 9825
		private bool croppingFieldSpecified;

		// Token: 0x04002662 RID: 9826
		private ST_TrueFalse verticiesField;

		// Token: 0x04002663 RID: 9827
		private bool verticiesFieldSpecified;

		// Token: 0x04002664 RID: 9828
		private ST_TrueFalse adjusthandlesField;

		// Token: 0x04002665 RID: 9829
		private bool adjusthandlesFieldSpecified;

		// Token: 0x04002666 RID: 9830
		private ST_TrueFalse textField;

		// Token: 0x04002667 RID: 9831
		private bool textFieldSpecified;

		// Token: 0x04002668 RID: 9832
		private ST_TrueFalse aspectratioField;

		// Token: 0x04002669 RID: 9833
		private bool aspectratioFieldSpecified;

		// Token: 0x0400266A RID: 9834
		private ST_TrueFalse shapetypeField;

		// Token: 0x0400266B RID: 9835
		private bool shapetypeFieldSpecified;
	}
}
