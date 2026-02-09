using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004E5 RID: 1253
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_PivotArea
	{
		// Token: 0x06003119 RID: 12569 RVA: 0x0007BD5F File Offset: 0x00079F5F
		public CT_PivotArea()
		{
			this.typeField = ST_PivotAreaType.normal;
			this.dataOnlyField = true;
			this.labelOnlyField = false;
			this.grandRowField = false;
			this.grandColField = false;
			this.cacheIndexField = false;
			this.outlineField = true;
			this.collapsedLevelsAreSubtotalsField = false;
		}

		// Token: 0x0600311A RID: 12570 RVA: 0x0007BDA0 File Offset: 0x00079FA0
		public static CT_PivotArea Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PivotArea ct_PivotArea = new CT_PivotArea();
			ct_PivotArea.field = XmlHelper.ReadInt(node.Attributes["field"]);
			if (node.Attributes["type"] != null)
			{
				ct_PivotArea.type = (ST_PivotAreaType)Enum.Parse(typeof(ST_PivotAreaType), node.Attributes["type"].Value);
			}
			ct_PivotArea.dataOnly = XmlHelper.ReadBool(node.Attributes["dataOnly"]);
			ct_PivotArea.labelOnly = XmlHelper.ReadBool(node.Attributes["labelOnly"]);
			ct_PivotArea.grandRow = XmlHelper.ReadBool(node.Attributes["grandRow"]);
			ct_PivotArea.grandCol = XmlHelper.ReadBool(node.Attributes["grandCol"]);
			ct_PivotArea.cacheIndex = XmlHelper.ReadBool(node.Attributes["cacheIndex"]);
			ct_PivotArea.outline = XmlHelper.ReadBool(node.Attributes["outline"]);
			ct_PivotArea.offset = XmlHelper.ReadString(node.Attributes["offset"]);
			ct_PivotArea.collapsedLevelsAreSubtotals = XmlHelper.ReadBool(node.Attributes["collapsedLevelsAreSubtotals"]);
			if (node.Attributes["axis"] != null)
			{
				ct_PivotArea.axis = (ST_Axis)Enum.Parse(typeof(ST_Axis), node.Attributes["axis"].Value);
			}
			ct_PivotArea.fieldPosition = XmlHelper.ReadUInt(node.Attributes["fieldPosition"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "references")
				{
					ct_PivotArea.references = CT_PivotAreaReferences.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_PivotArea.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_PivotArea;
		}

		// Token: 0x0600311B RID: 12571 RVA: 0x0007BFD0 File Offset: 0x0007A1D0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "field", this.field);
			XmlHelper.WriteAttribute(sw, "type", this.type.ToString());
			XmlHelper.WriteAttribute(sw, "dataOnly", this.dataOnly);
			XmlHelper.WriteAttribute(sw, "labelOnly", this.labelOnly);
			XmlHelper.WriteAttribute(sw, "grandRow", this.grandRow);
			XmlHelper.WriteAttribute(sw, "grandCol", this.grandCol);
			XmlHelper.WriteAttribute(sw, "cacheIndex", this.cacheIndex);
			XmlHelper.WriteAttribute(sw, "outline", this.outline);
			XmlHelper.WriteAttribute(sw, "offset", this.offset);
			XmlHelper.WriteAttribute(sw, "collapsedLevelsAreSubtotals", this.collapsedLevelsAreSubtotals);
			XmlHelper.WriteAttribute(sw, "axis", this.axis.ToString());
			XmlHelper.WriteAttribute(sw, "fieldPosition", this.fieldPosition);
			sw.Write(">");
			if (this.references != null)
			{
				this.references.Write(sw, "references");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x170011E5 RID: 4581
		// (get) Token: 0x0600311C RID: 12572 RVA: 0x0007C11C File Offset: 0x0007A31C
		// (set) Token: 0x0600311D RID: 12573 RVA: 0x0007C124 File Offset: 0x0007A324
		public CT_PivotAreaReferences references
		{
			get
			{
				return this.referencesField;
			}
			set
			{
				this.referencesField = value;
			}
		}

		// Token: 0x170011E6 RID: 4582
		// (get) Token: 0x0600311E RID: 12574 RVA: 0x0007C12D File Offset: 0x0007A32D
		// (set) Token: 0x0600311F RID: 12575 RVA: 0x0007C135 File Offset: 0x0007A335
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

		// Token: 0x170011E7 RID: 4583
		// (get) Token: 0x06003120 RID: 12576 RVA: 0x0007C13E File Offset: 0x0007A33E
		// (set) Token: 0x06003121 RID: 12577 RVA: 0x0007C146 File Offset: 0x0007A346
		[XmlAttribute]
		public int field
		{
			get
			{
				return this.fieldField;
			}
			set
			{
				this.fieldField = value;
			}
		}

		// Token: 0x170011E8 RID: 4584
		// (get) Token: 0x06003122 RID: 12578 RVA: 0x0007C14F File Offset: 0x0007A34F
		// (set) Token: 0x06003123 RID: 12579 RVA: 0x0007C157 File Offset: 0x0007A357
		[XmlIgnore]
		public bool fieldSpecified
		{
			get
			{
				return this.fieldFieldSpecified;
			}
			set
			{
				this.fieldFieldSpecified = value;
			}
		}

		// Token: 0x170011E9 RID: 4585
		// (get) Token: 0x06003124 RID: 12580 RVA: 0x0007C160 File Offset: 0x0007A360
		// (set) Token: 0x06003125 RID: 12581 RVA: 0x0007C168 File Offset: 0x0007A368
		[XmlAttribute]
		[DefaultValue(ST_PivotAreaType.normal)]
		public ST_PivotAreaType type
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

		// Token: 0x170011EA RID: 4586
		// (get) Token: 0x06003126 RID: 12582 RVA: 0x0007C171 File Offset: 0x0007A371
		// (set) Token: 0x06003127 RID: 12583 RVA: 0x0007C179 File Offset: 0x0007A379
		[DefaultValue(true)]
		[XmlAttribute]
		public bool dataOnly
		{
			get
			{
				return this.dataOnlyField;
			}
			set
			{
				this.dataOnlyField = value;
			}
		}

		// Token: 0x170011EB RID: 4587
		// (get) Token: 0x06003128 RID: 12584 RVA: 0x0007C182 File Offset: 0x0007A382
		// (set) Token: 0x06003129 RID: 12585 RVA: 0x0007C18A File Offset: 0x0007A38A
		[XmlAttribute]
		[DefaultValue(false)]
		public bool labelOnly
		{
			get
			{
				return this.labelOnlyField;
			}
			set
			{
				this.labelOnlyField = value;
			}
		}

		// Token: 0x170011EC RID: 4588
		// (get) Token: 0x0600312A RID: 12586 RVA: 0x0007C193 File Offset: 0x0007A393
		// (set) Token: 0x0600312B RID: 12587 RVA: 0x0007C19B File Offset: 0x0007A39B
		[DefaultValue(false)]
		[XmlAttribute]
		public bool grandRow
		{
			get
			{
				return this.grandRowField;
			}
			set
			{
				this.grandRowField = value;
			}
		}

		// Token: 0x170011ED RID: 4589
		// (get) Token: 0x0600312C RID: 12588 RVA: 0x0007C1A4 File Offset: 0x0007A3A4
		// (set) Token: 0x0600312D RID: 12589 RVA: 0x0007C1AC File Offset: 0x0007A3AC
		[DefaultValue(false)]
		[XmlAttribute]
		public bool grandCol
		{
			get
			{
				return this.grandColField;
			}
			set
			{
				this.grandColField = value;
			}
		}

		// Token: 0x170011EE RID: 4590
		// (get) Token: 0x0600312E RID: 12590 RVA: 0x0007C1B5 File Offset: 0x0007A3B5
		// (set) Token: 0x0600312F RID: 12591 RVA: 0x0007C1BD File Offset: 0x0007A3BD
		[XmlAttribute]
		[DefaultValue(false)]
		public bool cacheIndex
		{
			get
			{
				return this.cacheIndexField;
			}
			set
			{
				this.cacheIndexField = value;
			}
		}

		// Token: 0x170011EF RID: 4591
		// (get) Token: 0x06003130 RID: 12592 RVA: 0x0007C1C6 File Offset: 0x0007A3C6
		// (set) Token: 0x06003131 RID: 12593 RVA: 0x0007C1CE File Offset: 0x0007A3CE
		[XmlAttribute]
		[DefaultValue(true)]
		public bool outline
		{
			get
			{
				return this.outlineField;
			}
			set
			{
				this.outlineField = value;
			}
		}

		// Token: 0x170011F0 RID: 4592
		// (get) Token: 0x06003132 RID: 12594 RVA: 0x0007C1D7 File Offset: 0x0007A3D7
		// (set) Token: 0x06003133 RID: 12595 RVA: 0x0007C1DF File Offset: 0x0007A3DF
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

		// Token: 0x170011F1 RID: 4593
		// (get) Token: 0x06003134 RID: 12596 RVA: 0x0007C1E8 File Offset: 0x0007A3E8
		// (set) Token: 0x06003135 RID: 12597 RVA: 0x0007C1F0 File Offset: 0x0007A3F0
		[XmlAttribute]
		[DefaultValue(false)]
		public bool collapsedLevelsAreSubtotals
		{
			get
			{
				return this.collapsedLevelsAreSubtotalsField;
			}
			set
			{
				this.collapsedLevelsAreSubtotalsField = value;
			}
		}

		// Token: 0x170011F2 RID: 4594
		// (get) Token: 0x06003136 RID: 12598 RVA: 0x0007C1F9 File Offset: 0x0007A3F9
		// (set) Token: 0x06003137 RID: 12599 RVA: 0x0007C201 File Offset: 0x0007A401
		[XmlAttribute]
		public ST_Axis axis
		{
			get
			{
				return this.axisField;
			}
			set
			{
				this.axisField = value;
			}
		}

		// Token: 0x170011F3 RID: 4595
		// (get) Token: 0x06003138 RID: 12600 RVA: 0x0007C20A File Offset: 0x0007A40A
		// (set) Token: 0x06003139 RID: 12601 RVA: 0x0007C212 File Offset: 0x0007A412
		[XmlIgnore]
		public bool axisSpecified
		{
			get
			{
				return this.axisFieldSpecified;
			}
			set
			{
				this.axisFieldSpecified = value;
			}
		}

		// Token: 0x170011F4 RID: 4596
		// (get) Token: 0x0600313A RID: 12602 RVA: 0x0007C21B File Offset: 0x0007A41B
		// (set) Token: 0x0600313B RID: 12603 RVA: 0x0007C223 File Offset: 0x0007A423
		[XmlAttribute]
		public uint fieldPosition
		{
			get
			{
				return this.fieldPositionField;
			}
			set
			{
				this.fieldPositionField = value;
			}
		}

		// Token: 0x170011F5 RID: 4597
		// (get) Token: 0x0600313C RID: 12604 RVA: 0x0007C22C File Offset: 0x0007A42C
		// (set) Token: 0x0600313D RID: 12605 RVA: 0x0007C234 File Offset: 0x0007A434
		[XmlIgnore]
		public bool fieldPositionSpecified
		{
			get
			{
				return this.fieldPositionFieldSpecified;
			}
			set
			{
				this.fieldPositionFieldSpecified = value;
			}
		}

		// Token: 0x04001F88 RID: 8072
		private CT_PivotAreaReferences referencesField;

		// Token: 0x04001F89 RID: 8073
		private CT_ExtensionList extLstField;

		// Token: 0x04001F8A RID: 8074
		private int fieldField;

		// Token: 0x04001F8B RID: 8075
		private bool fieldFieldSpecified;

		// Token: 0x04001F8C RID: 8076
		private ST_PivotAreaType typeField;

		// Token: 0x04001F8D RID: 8077
		private bool dataOnlyField;

		// Token: 0x04001F8E RID: 8078
		private bool labelOnlyField;

		// Token: 0x04001F8F RID: 8079
		private bool grandRowField;

		// Token: 0x04001F90 RID: 8080
		private bool grandColField;

		// Token: 0x04001F91 RID: 8081
		private bool cacheIndexField;

		// Token: 0x04001F92 RID: 8082
		private bool outlineField;

		// Token: 0x04001F93 RID: 8083
		private string offsetField;

		// Token: 0x04001F94 RID: 8084
		private bool collapsedLevelsAreSubtotalsField;

		// Token: 0x04001F95 RID: 8085
		private ST_Axis axisField;

		// Token: 0x04001F96 RID: 8086
		private bool axisFieldSpecified;

		// Token: 0x04001F97 RID: 8087
		private uint fieldPositionField;

		// Token: 0x04001F98 RID: 8088
		private bool fieldPositionFieldSpecified;
	}
}
