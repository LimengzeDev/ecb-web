using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004E4 RID: 1252
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_PivotSelection
	{
		// Token: 0x060030F0 RID: 12528 RVA: 0x0007B770 File Offset: 0x00079970
		public CT_PivotSelection()
		{
			this.pivotAreaField = new CT_PivotArea();
			this.paneField = ST_Pane.topLeft;
			this.showHeaderField = false;
			this.labelField = false;
			this.dataField = false;
			this.extendableField = false;
			this.countField = 0U;
			this.dimensionField = 0U;
			this.startField = 0U;
			this.minField = 0U;
			this.maxField = 0U;
			this.activeRowField = 0U;
			this.activeColField = 0U;
			this.previousRowField = 0U;
			this.previousColField = 0U;
			this.clickField = 0U;
		}

		// Token: 0x060030F1 RID: 12529 RVA: 0x0007B7F8 File Offset: 0x000799F8
		public static CT_PivotSelection Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PivotSelection ct_PivotSelection = new CT_PivotSelection();
			if (node.Attributes["pane"] != null)
			{
				ct_PivotSelection.pane = (ST_Pane)Enum.Parse(typeof(ST_Pane), node.Attributes["pane"].Value);
			}
			ct_PivotSelection.showHeader = XmlHelper.ReadBool(node.Attributes["showHeader"]);
			ct_PivotSelection.label = XmlHelper.ReadBool(node.Attributes["label"]);
			ct_PivotSelection.data = XmlHelper.ReadBool(node.Attributes["data"]);
			ct_PivotSelection.extendable = XmlHelper.ReadBool(node.Attributes["extendable"]);
			ct_PivotSelection.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			if (node.Attributes["axis"] != null)
			{
				ct_PivotSelection.axis = (ST_Axis)Enum.Parse(typeof(ST_Axis), node.Attributes["axis"].Value);
			}
			ct_PivotSelection.dimension = XmlHelper.ReadUInt(node.Attributes["dimension"]);
			ct_PivotSelection.start = XmlHelper.ReadUInt(node.Attributes["start"]);
			ct_PivotSelection.min = XmlHelper.ReadUInt(node.Attributes["min"]);
			ct_PivotSelection.max = XmlHelper.ReadUInt(node.Attributes["max"]);
			ct_PivotSelection.activeRow = XmlHelper.ReadUInt(node.Attributes["activeRow"]);
			ct_PivotSelection.activeCol = XmlHelper.ReadUInt(node.Attributes["activeCol"]);
			ct_PivotSelection.previousRow = XmlHelper.ReadUInt(node.Attributes["previousRow"]);
			ct_PivotSelection.previousCol = XmlHelper.ReadUInt(node.Attributes["previousCol"]);
			ct_PivotSelection.click = XmlHelper.ReadUInt(node.Attributes["click"]);
			ct_PivotSelection.id = XmlHelper.ReadString(node.Attributes["id", "http://schemas.openxmlformats.org/officeDocument/2006/relationships"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "pivotArea")
				{
					ct_PivotSelection.pivotArea = CT_PivotArea.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_PivotSelection;
		}

		// Token: 0x060030F2 RID: 12530 RVA: 0x0007BA94 File Offset: 0x00079C94
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "pane", this.pane.ToString());
			XmlHelper.WriteAttribute(sw, "showHeader", this.showHeader);
			XmlHelper.WriteAttribute(sw, "label", this.label);
			XmlHelper.WriteAttribute(sw, "data", this.data);
			XmlHelper.WriteAttribute(sw, "extendable", this.extendable);
			XmlHelper.WriteAttribute(sw, "count", this.count);
			XmlHelper.WriteAttribute(sw, "axis", this.axis.ToString());
			XmlHelper.WriteAttribute(sw, "dimension", this.dimension);
			XmlHelper.WriteAttribute(sw, "start", this.start);
			XmlHelper.WriteAttribute(sw, "min", this.min);
			XmlHelper.WriteAttribute(sw, "max", this.max);
			XmlHelper.WriteAttribute(sw, "activeRow", this.activeRow);
			XmlHelper.WriteAttribute(sw, "activeCol", this.activeCol);
			XmlHelper.WriteAttribute(sw, "previousRow", this.previousRow);
			XmlHelper.WriteAttribute(sw, "previousCol", this.previousCol);
			XmlHelper.WriteAttribute(sw, "click", this.click);
			XmlHelper.WriteAttribute(sw, "r:id", this.id);
			sw.Write(">");
			if (this.pivotArea != null)
			{
				this.pivotArea.Write(sw, "pivotArea");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x170011D2 RID: 4562
		// (get) Token: 0x060030F3 RID: 12531 RVA: 0x0007BC1C File Offset: 0x00079E1C
		// (set) Token: 0x060030F4 RID: 12532 RVA: 0x0007BC24 File Offset: 0x00079E24
		public CT_PivotArea pivotArea
		{
			get
			{
				return this.pivotAreaField;
			}
			set
			{
				this.pivotAreaField = value;
			}
		}

		// Token: 0x170011D3 RID: 4563
		// (get) Token: 0x060030F5 RID: 12533 RVA: 0x0007BC2D File Offset: 0x00079E2D
		// (set) Token: 0x060030F6 RID: 12534 RVA: 0x0007BC35 File Offset: 0x00079E35
		[DefaultValue(ST_Pane.topLeft)]
		[XmlAttribute]
		public ST_Pane pane
		{
			get
			{
				return this.paneField;
			}
			set
			{
				this.paneField = value;
			}
		}

		// Token: 0x170011D4 RID: 4564
		// (get) Token: 0x060030F7 RID: 12535 RVA: 0x0007BC3E File Offset: 0x00079E3E
		// (set) Token: 0x060030F8 RID: 12536 RVA: 0x0007BC46 File Offset: 0x00079E46
		[XmlAttribute]
		[DefaultValue(false)]
		public bool showHeader
		{
			get
			{
				return this.showHeaderField;
			}
			set
			{
				this.showHeaderField = value;
			}
		}

		// Token: 0x170011D5 RID: 4565
		// (get) Token: 0x060030F9 RID: 12537 RVA: 0x0007BC4F File Offset: 0x00079E4F
		// (set) Token: 0x060030FA RID: 12538 RVA: 0x0007BC57 File Offset: 0x00079E57
		[DefaultValue(false)]
		[XmlAttribute]
		public bool label
		{
			get
			{
				return this.labelField;
			}
			set
			{
				this.labelField = value;
			}
		}

		// Token: 0x170011D6 RID: 4566
		// (get) Token: 0x060030FB RID: 12539 RVA: 0x0007BC60 File Offset: 0x00079E60
		// (set) Token: 0x060030FC RID: 12540 RVA: 0x0007BC68 File Offset: 0x00079E68
		[DefaultValue(false)]
		[XmlAttribute]
		public bool data
		{
			get
			{
				return this.dataField;
			}
			set
			{
				this.dataField = value;
			}
		}

		// Token: 0x170011D7 RID: 4567
		// (get) Token: 0x060030FD RID: 12541 RVA: 0x0007BC71 File Offset: 0x00079E71
		// (set) Token: 0x060030FE RID: 12542 RVA: 0x0007BC79 File Offset: 0x00079E79
		[XmlAttribute]
		[DefaultValue(false)]
		public bool extendable
		{
			get
			{
				return this.extendableField;
			}
			set
			{
				this.extendableField = value;
			}
		}

		// Token: 0x170011D8 RID: 4568
		// (get) Token: 0x060030FF RID: 12543 RVA: 0x0007BC82 File Offset: 0x00079E82
		// (set) Token: 0x06003100 RID: 12544 RVA: 0x0007BC8A File Offset: 0x00079E8A
		[DefaultValue(typeof(uint), "0")]
		[XmlAttribute]
		public uint count
		{
			get
			{
				return this.countField;
			}
			set
			{
				this.countField = value;
			}
		}

		// Token: 0x170011D9 RID: 4569
		// (get) Token: 0x06003101 RID: 12545 RVA: 0x0007BC93 File Offset: 0x00079E93
		// (set) Token: 0x06003102 RID: 12546 RVA: 0x0007BC9B File Offset: 0x00079E9B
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

		// Token: 0x170011DA RID: 4570
		// (get) Token: 0x06003103 RID: 12547 RVA: 0x0007BCA4 File Offset: 0x00079EA4
		// (set) Token: 0x06003104 RID: 12548 RVA: 0x0007BCAC File Offset: 0x00079EAC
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

		// Token: 0x170011DB RID: 4571
		// (get) Token: 0x06003105 RID: 12549 RVA: 0x0007BCB5 File Offset: 0x00079EB5
		// (set) Token: 0x06003106 RID: 12550 RVA: 0x0007BCBD File Offset: 0x00079EBD
		[XmlAttribute]
		[DefaultValue(typeof(uint), "0")]
		public uint dimension
		{
			get
			{
				return this.dimensionField;
			}
			set
			{
				this.dimensionField = value;
			}
		}

		// Token: 0x170011DC RID: 4572
		// (get) Token: 0x06003107 RID: 12551 RVA: 0x0007BCC6 File Offset: 0x00079EC6
		// (set) Token: 0x06003108 RID: 12552 RVA: 0x0007BCCE File Offset: 0x00079ECE
		[DefaultValue(typeof(uint), "0")]
		[XmlAttribute]
		public uint start
		{
			get
			{
				return this.startField;
			}
			set
			{
				this.startField = value;
			}
		}

		// Token: 0x170011DD RID: 4573
		// (get) Token: 0x06003109 RID: 12553 RVA: 0x0007BCD7 File Offset: 0x00079ED7
		// (set) Token: 0x0600310A RID: 12554 RVA: 0x0007BCDF File Offset: 0x00079EDF
		[XmlAttribute]
		[DefaultValue(typeof(uint), "0")]
		public uint min
		{
			get
			{
				return this.minField;
			}
			set
			{
				this.minField = value;
			}
		}

		// Token: 0x170011DE RID: 4574
		// (get) Token: 0x0600310B RID: 12555 RVA: 0x0007BCE8 File Offset: 0x00079EE8
		// (set) Token: 0x0600310C RID: 12556 RVA: 0x0007BCF0 File Offset: 0x00079EF0
		[DefaultValue(typeof(uint), "0")]
		[XmlAttribute]
		public uint max
		{
			get
			{
				return this.maxField;
			}
			set
			{
				this.maxField = value;
			}
		}

		// Token: 0x170011DF RID: 4575
		// (get) Token: 0x0600310D RID: 12557 RVA: 0x0007BCF9 File Offset: 0x00079EF9
		// (set) Token: 0x0600310E RID: 12558 RVA: 0x0007BD01 File Offset: 0x00079F01
		[XmlAttribute]
		[DefaultValue(typeof(uint), "0")]
		public uint activeRow
		{
			get
			{
				return this.activeRowField;
			}
			set
			{
				this.activeRowField = value;
			}
		}

		// Token: 0x170011E0 RID: 4576
		// (get) Token: 0x0600310F RID: 12559 RVA: 0x0007BD0A File Offset: 0x00079F0A
		// (set) Token: 0x06003110 RID: 12560 RVA: 0x0007BD12 File Offset: 0x00079F12
		[XmlAttribute]
		[DefaultValue(typeof(uint), "0")]
		public uint activeCol
		{
			get
			{
				return this.activeColField;
			}
			set
			{
				this.activeColField = value;
			}
		}

		// Token: 0x170011E1 RID: 4577
		// (get) Token: 0x06003111 RID: 12561 RVA: 0x0007BD1B File Offset: 0x00079F1B
		// (set) Token: 0x06003112 RID: 12562 RVA: 0x0007BD23 File Offset: 0x00079F23
		[DefaultValue(typeof(uint), "0")]
		[XmlAttribute]
		public uint previousRow
		{
			get
			{
				return this.previousRowField;
			}
			set
			{
				this.previousRowField = value;
			}
		}

		// Token: 0x170011E2 RID: 4578
		// (get) Token: 0x06003113 RID: 12563 RVA: 0x0007BD2C File Offset: 0x00079F2C
		// (set) Token: 0x06003114 RID: 12564 RVA: 0x0007BD34 File Offset: 0x00079F34
		[DefaultValue(typeof(uint), "0")]
		[XmlAttribute]
		public uint previousCol
		{
			get
			{
				return this.previousColField;
			}
			set
			{
				this.previousColField = value;
			}
		}

		// Token: 0x170011E3 RID: 4579
		// (get) Token: 0x06003115 RID: 12565 RVA: 0x0007BD3D File Offset: 0x00079F3D
		// (set) Token: 0x06003116 RID: 12566 RVA: 0x0007BD45 File Offset: 0x00079F45
		[XmlAttribute]
		[DefaultValue(typeof(uint), "0")]
		public uint click
		{
			get
			{
				return this.clickField;
			}
			set
			{
				this.clickField = value;
			}
		}

		// Token: 0x170011E4 RID: 4580
		// (get) Token: 0x06003117 RID: 12567 RVA: 0x0007BD4E File Offset: 0x00079F4E
		// (set) Token: 0x06003118 RID: 12568 RVA: 0x0007BD56 File Offset: 0x00079F56
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships")]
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

		// Token: 0x04001F75 RID: 8053
		private CT_PivotArea pivotAreaField;

		// Token: 0x04001F76 RID: 8054
		private ST_Pane paneField;

		// Token: 0x04001F77 RID: 8055
		private bool showHeaderField;

		// Token: 0x04001F78 RID: 8056
		private bool labelField;

		// Token: 0x04001F79 RID: 8057
		private bool dataField;

		// Token: 0x04001F7A RID: 8058
		private bool extendableField;

		// Token: 0x04001F7B RID: 8059
		private uint countField;

		// Token: 0x04001F7C RID: 8060
		private ST_Axis axisField;

		// Token: 0x04001F7D RID: 8061
		private bool axisFieldSpecified;

		// Token: 0x04001F7E RID: 8062
		private uint dimensionField;

		// Token: 0x04001F7F RID: 8063
		private uint startField;

		// Token: 0x04001F80 RID: 8064
		private uint minField;

		// Token: 0x04001F81 RID: 8065
		private uint maxField;

		// Token: 0x04001F82 RID: 8066
		private uint activeRowField;

		// Token: 0x04001F83 RID: 8067
		private uint activeColField;

		// Token: 0x04001F84 RID: 8068
		private uint previousRowField;

		// Token: 0x04001F85 RID: 8069
		private uint previousColField;

		// Token: 0x04001F86 RID: 8070
		private uint clickField;

		// Token: 0x04001F87 RID: 8071
		private string idField;
	}
}
