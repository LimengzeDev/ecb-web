using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004E7 RID: 1255
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_PivotAreaReference
	{
		// Token: 0x06003147 RID: 12615 RVA: 0x0007C3D0 File Offset: 0x0007A5D0
		public static CT_PivotAreaReference Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PivotAreaReference ct_PivotAreaReference = new CT_PivotAreaReference();
			ct_PivotAreaReference.field = XmlHelper.ReadUInt(node.Attributes["field"]);
			ct_PivotAreaReference.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			ct_PivotAreaReference.selected = XmlHelper.ReadBool(node.Attributes["selected"]);
			ct_PivotAreaReference.byPosition = XmlHelper.ReadBool(node.Attributes["byPosition"]);
			ct_PivotAreaReference.relative = XmlHelper.ReadBool(node.Attributes["relative"]);
			ct_PivotAreaReference.defaultSubtotal = XmlHelper.ReadBool(node.Attributes["defaultSubtotal"]);
			ct_PivotAreaReference.sumSubtotal = XmlHelper.ReadBool(node.Attributes["sumSubtotal"]);
			ct_PivotAreaReference.countASubtotal = XmlHelper.ReadBool(node.Attributes["countASubtotal"]);
			ct_PivotAreaReference.avgSubtotal = XmlHelper.ReadBool(node.Attributes["avgSubtotal"]);
			ct_PivotAreaReference.maxSubtotal = XmlHelper.ReadBool(node.Attributes["maxSubtotal"]);
			ct_PivotAreaReference.minSubtotal = XmlHelper.ReadBool(node.Attributes["minSubtotal"]);
			ct_PivotAreaReference.productSubtotal = XmlHelper.ReadBool(node.Attributes["productSubtotal"]);
			ct_PivotAreaReference.countSubtotal = XmlHelper.ReadBool(node.Attributes["countSubtotal"]);
			ct_PivotAreaReference.stdDevSubtotal = XmlHelper.ReadBool(node.Attributes["stdDevSubtotal"]);
			ct_PivotAreaReference.stdDevPSubtotal = XmlHelper.ReadBool(node.Attributes["stdDevPSubtotal"]);
			ct_PivotAreaReference.varSubtotal = XmlHelper.ReadBool(node.Attributes["varSubtotal"]);
			ct_PivotAreaReference.varPSubtotal = XmlHelper.ReadBool(node.Attributes["varPSubtotal"]);
			ct_PivotAreaReference.x = new List<CT_Index>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "extLst")
				{
					ct_PivotAreaReference.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "x")
				{
					ct_PivotAreaReference.x.Add(CT_Index.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_PivotAreaReference;
		}

		// Token: 0x06003148 RID: 12616 RVA: 0x0007C64C File Offset: 0x0007A84C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "field", this.field);
			XmlHelper.WriteAttribute(sw, "count", this.count);
			XmlHelper.WriteAttribute(sw, "selected", this.selected);
			XmlHelper.WriteAttribute(sw, "byPosition", this.byPosition);
			XmlHelper.WriteAttribute(sw, "relative", this.relative);
			XmlHelper.WriteAttribute(sw, "defaultSubtotal", this.defaultSubtotal);
			XmlHelper.WriteAttribute(sw, "sumSubtotal", this.sumSubtotal);
			XmlHelper.WriteAttribute(sw, "countASubtotal", this.countASubtotal);
			XmlHelper.WriteAttribute(sw, "avgSubtotal", this.avgSubtotal);
			XmlHelper.WriteAttribute(sw, "maxSubtotal", this.maxSubtotal);
			XmlHelper.WriteAttribute(sw, "minSubtotal", this.minSubtotal);
			XmlHelper.WriteAttribute(sw, "productSubtotal", this.productSubtotal);
			XmlHelper.WriteAttribute(sw, "countSubtotal", this.countSubtotal);
			XmlHelper.WriteAttribute(sw, "stdDevSubtotal", this.stdDevSubtotal);
			XmlHelper.WriteAttribute(sw, "stdDevPSubtotal", this.stdDevPSubtotal);
			XmlHelper.WriteAttribute(sw, "varSubtotal", this.varSubtotal);
			XmlHelper.WriteAttribute(sw, "varPSubtotal", this.varPSubtotal);
			sw.Write(">");
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			if (this.x != null)
			{
				foreach (CT_Index ct_Index in this.x)
				{
					ct_Index.Write(sw, "x");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06003149 RID: 12617 RVA: 0x0007C814 File Offset: 0x0007AA14
		public CT_PivotAreaReference()
		{
			this.extLstField = new CT_ExtensionList();
			this.xField = new List<CT_Index>();
			this.selectedField = true;
			this.byPositionField = false;
			this.relativeField = false;
			this.defaultSubtotalField = false;
			this.sumSubtotalField = false;
			this.countASubtotalField = false;
			this.avgSubtotalField = false;
			this.maxSubtotalField = false;
			this.minSubtotalField = false;
			this.productSubtotalField = false;
			this.countSubtotalField = false;
			this.stdDevSubtotalField = false;
			this.stdDevPSubtotalField = false;
			this.varSubtotalField = false;
			this.varPSubtotalField = false;
		}

		// Token: 0x170011F9 RID: 4601
		// (get) Token: 0x0600314A RID: 12618 RVA: 0x0007C8A6 File Offset: 0x0007AAA6
		// (set) Token: 0x0600314B RID: 12619 RVA: 0x0007C8AE File Offset: 0x0007AAAE
		public List<CT_Index> x
		{
			get
			{
				return this.xField;
			}
			set
			{
				this.xField = value;
			}
		}

		// Token: 0x170011FA RID: 4602
		// (get) Token: 0x0600314C RID: 12620 RVA: 0x0007C8B7 File Offset: 0x0007AAB7
		// (set) Token: 0x0600314D RID: 12621 RVA: 0x0007C8BF File Offset: 0x0007AABF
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

		// Token: 0x170011FB RID: 4603
		// (get) Token: 0x0600314E RID: 12622 RVA: 0x0007C8C8 File Offset: 0x0007AAC8
		// (set) Token: 0x0600314F RID: 12623 RVA: 0x0007C8D0 File Offset: 0x0007AAD0
		public uint field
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

		// Token: 0x170011FC RID: 4604
		// (get) Token: 0x06003150 RID: 12624 RVA: 0x0007C8D9 File Offset: 0x0007AAD9
		// (set) Token: 0x06003151 RID: 12625 RVA: 0x0007C8E1 File Offset: 0x0007AAE1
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

		// Token: 0x170011FD RID: 4605
		// (get) Token: 0x06003152 RID: 12626 RVA: 0x0007C8EA File Offset: 0x0007AAEA
		// (set) Token: 0x06003153 RID: 12627 RVA: 0x0007C8F2 File Offset: 0x0007AAF2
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

		// Token: 0x170011FE RID: 4606
		// (get) Token: 0x06003154 RID: 12628 RVA: 0x0007C8FB File Offset: 0x0007AAFB
		// (set) Token: 0x06003155 RID: 12629 RVA: 0x0007C903 File Offset: 0x0007AB03
		[XmlIgnore]
		public bool countSpecified
		{
			get
			{
				return this.countFieldSpecified;
			}
			set
			{
				this.countFieldSpecified = value;
			}
		}

		// Token: 0x170011FF RID: 4607
		// (get) Token: 0x06003156 RID: 12630 RVA: 0x0007C90C File Offset: 0x0007AB0C
		// (set) Token: 0x06003157 RID: 12631 RVA: 0x0007C914 File Offset: 0x0007AB14
		[DefaultValue(true)]
		public bool selected
		{
			get
			{
				return this.selectedField;
			}
			set
			{
				this.selectedField = value;
			}
		}

		// Token: 0x17001200 RID: 4608
		// (get) Token: 0x06003158 RID: 12632 RVA: 0x0007C91D File Offset: 0x0007AB1D
		// (set) Token: 0x06003159 RID: 12633 RVA: 0x0007C925 File Offset: 0x0007AB25
		[DefaultValue(false)]
		public bool byPosition
		{
			get
			{
				return this.byPositionField;
			}
			set
			{
				this.byPositionField = value;
			}
		}

		// Token: 0x17001201 RID: 4609
		// (get) Token: 0x0600315A RID: 12634 RVA: 0x0007C92E File Offset: 0x0007AB2E
		// (set) Token: 0x0600315B RID: 12635 RVA: 0x0007C936 File Offset: 0x0007AB36
		[DefaultValue(false)]
		public bool relative
		{
			get
			{
				return this.relativeField;
			}
			set
			{
				this.relativeField = value;
			}
		}

		// Token: 0x17001202 RID: 4610
		// (get) Token: 0x0600315C RID: 12636 RVA: 0x0007C93F File Offset: 0x0007AB3F
		// (set) Token: 0x0600315D RID: 12637 RVA: 0x0007C947 File Offset: 0x0007AB47
		[DefaultValue(false)]
		public bool defaultSubtotal
		{
			get
			{
				return this.defaultSubtotalField;
			}
			set
			{
				this.defaultSubtotalField = value;
			}
		}

		// Token: 0x17001203 RID: 4611
		// (get) Token: 0x0600315E RID: 12638 RVA: 0x0007C950 File Offset: 0x0007AB50
		// (set) Token: 0x0600315F RID: 12639 RVA: 0x0007C958 File Offset: 0x0007AB58
		[DefaultValue(false)]
		public bool sumSubtotal
		{
			get
			{
				return this.sumSubtotalField;
			}
			set
			{
				this.sumSubtotalField = value;
			}
		}

		// Token: 0x17001204 RID: 4612
		// (get) Token: 0x06003160 RID: 12640 RVA: 0x0007C961 File Offset: 0x0007AB61
		// (set) Token: 0x06003161 RID: 12641 RVA: 0x0007C969 File Offset: 0x0007AB69
		[DefaultValue(false)]
		public bool countASubtotal
		{
			get
			{
				return this.countASubtotalField;
			}
			set
			{
				this.countASubtotalField = value;
			}
		}

		// Token: 0x17001205 RID: 4613
		// (get) Token: 0x06003162 RID: 12642 RVA: 0x0007C972 File Offset: 0x0007AB72
		// (set) Token: 0x06003163 RID: 12643 RVA: 0x0007C97A File Offset: 0x0007AB7A
		[DefaultValue(false)]
		public bool avgSubtotal
		{
			get
			{
				return this.avgSubtotalField;
			}
			set
			{
				this.avgSubtotalField = value;
			}
		}

		// Token: 0x17001206 RID: 4614
		// (get) Token: 0x06003164 RID: 12644 RVA: 0x0007C983 File Offset: 0x0007AB83
		// (set) Token: 0x06003165 RID: 12645 RVA: 0x0007C98B File Offset: 0x0007AB8B
		[DefaultValue(false)]
		public bool maxSubtotal
		{
			get
			{
				return this.maxSubtotalField;
			}
			set
			{
				this.maxSubtotalField = value;
			}
		}

		// Token: 0x17001207 RID: 4615
		// (get) Token: 0x06003166 RID: 12646 RVA: 0x0007C994 File Offset: 0x0007AB94
		// (set) Token: 0x06003167 RID: 12647 RVA: 0x0007C99C File Offset: 0x0007AB9C
		[DefaultValue(false)]
		public bool minSubtotal
		{
			get
			{
				return this.minSubtotalField;
			}
			set
			{
				this.minSubtotalField = value;
			}
		}

		// Token: 0x17001208 RID: 4616
		// (get) Token: 0x06003168 RID: 12648 RVA: 0x0007C9A5 File Offset: 0x0007ABA5
		// (set) Token: 0x06003169 RID: 12649 RVA: 0x0007C9AD File Offset: 0x0007ABAD
		[DefaultValue(false)]
		public bool productSubtotal
		{
			get
			{
				return this.productSubtotalField;
			}
			set
			{
				this.productSubtotalField = value;
			}
		}

		// Token: 0x17001209 RID: 4617
		// (get) Token: 0x0600316A RID: 12650 RVA: 0x0007C9B6 File Offset: 0x0007ABB6
		// (set) Token: 0x0600316B RID: 12651 RVA: 0x0007C9BE File Offset: 0x0007ABBE
		[DefaultValue(false)]
		public bool countSubtotal
		{
			get
			{
				return this.countSubtotalField;
			}
			set
			{
				this.countSubtotalField = value;
			}
		}

		// Token: 0x1700120A RID: 4618
		// (get) Token: 0x0600316C RID: 12652 RVA: 0x0007C9C7 File Offset: 0x0007ABC7
		// (set) Token: 0x0600316D RID: 12653 RVA: 0x0007C9CF File Offset: 0x0007ABCF
		[DefaultValue(false)]
		public bool stdDevSubtotal
		{
			get
			{
				return this.stdDevSubtotalField;
			}
			set
			{
				this.stdDevSubtotalField = value;
			}
		}

		// Token: 0x1700120B RID: 4619
		// (get) Token: 0x0600316E RID: 12654 RVA: 0x0007C9D8 File Offset: 0x0007ABD8
		// (set) Token: 0x0600316F RID: 12655 RVA: 0x0007C9E0 File Offset: 0x0007ABE0
		[DefaultValue(false)]
		public bool stdDevPSubtotal
		{
			get
			{
				return this.stdDevPSubtotalField;
			}
			set
			{
				this.stdDevPSubtotalField = value;
			}
		}

		// Token: 0x1700120C RID: 4620
		// (get) Token: 0x06003170 RID: 12656 RVA: 0x0007C9E9 File Offset: 0x0007ABE9
		// (set) Token: 0x06003171 RID: 12657 RVA: 0x0007C9F1 File Offset: 0x0007ABF1
		[DefaultValue(false)]
		public bool varSubtotal
		{
			get
			{
				return this.varSubtotalField;
			}
			set
			{
				this.varSubtotalField = value;
			}
		}

		// Token: 0x1700120D RID: 4621
		// (get) Token: 0x06003172 RID: 12658 RVA: 0x0007C9FA File Offset: 0x0007ABFA
		// (set) Token: 0x06003173 RID: 12659 RVA: 0x0007CA02 File Offset: 0x0007AC02
		[DefaultValue(false)]
		public bool varPSubtotal
		{
			get
			{
				return this.varPSubtotalField;
			}
			set
			{
				this.varPSubtotalField = value;
			}
		}

		// Token: 0x04001F9C RID: 8092
		private List<CT_Index> xField;

		// Token: 0x04001F9D RID: 8093
		private CT_ExtensionList extLstField;

		// Token: 0x04001F9E RID: 8094
		private uint fieldField;

		// Token: 0x04001F9F RID: 8095
		private bool fieldFieldSpecified;

		// Token: 0x04001FA0 RID: 8096
		private uint countField;

		// Token: 0x04001FA1 RID: 8097
		private bool countFieldSpecified;

		// Token: 0x04001FA2 RID: 8098
		private bool selectedField;

		// Token: 0x04001FA3 RID: 8099
		private bool byPositionField;

		// Token: 0x04001FA4 RID: 8100
		private bool relativeField;

		// Token: 0x04001FA5 RID: 8101
		private bool defaultSubtotalField;

		// Token: 0x04001FA6 RID: 8102
		private bool sumSubtotalField;

		// Token: 0x04001FA7 RID: 8103
		private bool countASubtotalField;

		// Token: 0x04001FA8 RID: 8104
		private bool avgSubtotalField;

		// Token: 0x04001FA9 RID: 8105
		private bool maxSubtotalField;

		// Token: 0x04001FAA RID: 8106
		private bool minSubtotalField;

		// Token: 0x04001FAB RID: 8107
		private bool productSubtotalField;

		// Token: 0x04001FAC RID: 8108
		private bool countSubtotalField;

		// Token: 0x04001FAD RID: 8109
		private bool stdDevSubtotalField;

		// Token: 0x04001FAE RID: 8110
		private bool stdDevPSubtotalField;

		// Token: 0x04001FAF RID: 8111
		private bool varSubtotalField;

		// Token: 0x04001FB0 RID: 8112
		private bool varPSubtotalField;
	}
}
