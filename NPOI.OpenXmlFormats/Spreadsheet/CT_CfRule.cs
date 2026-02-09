using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000503 RID: 1283
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_CfRule
	{
		// Token: 0x060032F3 RID: 13043 RVA: 0x000800BF File Offset: 0x0007E2BF
		public CT_CfRule()
		{
			this.dxfIdSpecified = false;
			this.stopIfTrueField = false;
			this.aboveAverageField = true;
			this.percentField = false;
			this.bottomField = false;
			this.equalAverageField = false;
		}

		// Token: 0x060032F4 RID: 13044 RVA: 0x000800F4 File Offset: 0x0007E2F4
		public static CT_CfRule Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CfRule ct_CfRule = new CT_CfRule();
			if (node.Attributes["type"] != null)
			{
				ct_CfRule.type = (ST_CfType)Enum.Parse(typeof(ST_CfType), node.Attributes["type"].Value);
			}
			if (node.Attributes["dxfId"] != null)
			{
				ct_CfRule.dxfId = XmlHelper.ReadUInt(node.Attributes["dxfId"]);
				ct_CfRule.dxfIdFieldSpecified = true;
			}
			ct_CfRule.priority = XmlHelper.ReadInt(node.Attributes["priority"]);
			ct_CfRule.stopIfTrue = XmlHelper.ReadBool(node.Attributes["stopIfTrue"]);
			if (node.Attributes["aboveAverage"] != null)
			{
				ct_CfRule.aboveAverage = XmlHelper.ReadBool(node.Attributes["aboveAverage"]);
			}
			ct_CfRule.percent = XmlHelper.ReadBool(node.Attributes["percent"]);
			ct_CfRule.bottom = XmlHelper.ReadBool(node.Attributes["bottom"]);
			if (node.Attributes["operator"] != null)
			{
				ct_CfRule.@operator = new ST_ConditionalFormattingOperator?((ST_ConditionalFormattingOperator)Enum.Parse(typeof(ST_ConditionalFormattingOperator), node.Attributes["operator"].Value));
			}
			ct_CfRule.text = XmlHelper.ReadString(node.Attributes["text"]);
			if (node.Attributes["timePeriod"] != null)
			{
				ct_CfRule.timePeriod = new ST_TimePeriod?((ST_TimePeriod)Enum.Parse(typeof(ST_TimePeriod), node.Attributes["timePeriod"].Value));
			}
			ct_CfRule.rank = XmlHelper.ReadUInt(node.Attributes["rank"]);
			ct_CfRule.stdDev = XmlHelper.ReadInt(node.Attributes["stdDev"]);
			ct_CfRule.equalAverage = XmlHelper.ReadBool(node.Attributes["equalAverage"]);
			ct_CfRule.formula = new List<string>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "colorScale")
				{
					ct_CfRule.colorScale = CT_ColorScale.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dataBar")
				{
					ct_CfRule.dataBar = CT_DataBar.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "iconSet")
				{
					ct_CfRule.iconSet = CT_IconSet.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_CfRule.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "formula")
				{
					ct_CfRule.formula.Add(xmlNode.InnerText);
				}
			}
			return ct_CfRule;
		}

		// Token: 0x060032F5 RID: 13045 RVA: 0x00080414 File Offset: 0x0007E614
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "type", this.type.ToString());
			if (this.dxfIdSpecified)
			{
				XmlHelper.WriteAttribute(sw, "dxfId", this.dxfId, true);
			}
			XmlHelper.WriteAttribute(sw, "priority", this.priority, true);
			if (this.stopIfTrue)
			{
				XmlHelper.WriteAttribute(sw, "stopIfTrue", this.stopIfTrue);
			}
			if (this.aboveAverage)
			{
				XmlHelper.WriteAttribute(sw, "aboveAverage", this.aboveAverage, true);
			}
			if (this.percent)
			{
				XmlHelper.WriteAttribute(sw, "percent", this.percent);
			}
			if (this.bottom)
			{
				XmlHelper.WriteAttribute(sw, "bottom", this.bottom);
			}
			if (this.@operator != null)
			{
				XmlHelper.WriteAttribute(sw, "operator", this.@operator.ToString());
			}
			XmlHelper.WriteAttribute(sw, "text", this.text);
			if (this.timePeriodField != null)
			{
				XmlHelper.WriteAttribute(sw, "timePeriod", this.timePeriod.ToString());
			}
			XmlHelper.WriteAttribute(sw, "rank", this.rank);
			XmlHelper.WriteAttribute(sw, "stdDev", this.stdDev);
			if (this.equalAverageField)
			{
				XmlHelper.WriteAttribute(sw, "equalAverage", this.equalAverage);
			}
			sw.Write(">");
			if (this.colorScale != null)
			{
				this.colorScale.Write(sw, "colorScale");
			}
			if (this.dataBar != null)
			{
				this.dataBar.Write(sw, "dataBar");
			}
			if (this.iconSet != null)
			{
				this.iconSet.Write(sw, "iconSet");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			if (this.formula != null)
			{
				foreach (string xml in this.formula)
				{
					sw.Write(string.Format("<formula>{0}</formula>", XmlHelper.EncodeXml(xml)));
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x060032F6 RID: 13046 RVA: 0x00080668 File Offset: 0x0007E868
		public bool IsSetDxfId()
		{
			return this.dxfIdFieldSpecified;
		}

		// Token: 0x060032F7 RID: 13047 RVA: 0x00080670 File Offset: 0x0007E870
		public void AddFormula(string formula)
		{
			if (this.formula == null)
			{
				this.formula = new List<string>();
			}
			this.formula.Add(formula);
		}

		// Token: 0x060032F8 RID: 13048 RVA: 0x00080694 File Offset: 0x0007E894
		public void Set(CT_CfRule src)
		{
			this.formula = src.formula;
			this.stopIfTrue = src.stopIfTrue;
			this.bottom = src.bottom;
			this.percent = src.percent;
			this.dxfId = src.dxfId;
			this.priority = src.priority;
			this.@operator = src.@operator;
			this.type = src.type;
			this.equalAverage = src.equalAverage;
			this.aboveAverage = src.aboveAverage;
			this.colorScale = src.colorScale;
			this.dataBar = src.dataBar;
			this.iconSet = src.iconSet;
			this.extLst = src.extLst;
		}

		// Token: 0x060032F9 RID: 13049 RVA: 0x00080749 File Offset: 0x0007E949
		public int sizeOfFormulaArray()
		{
			return this.formula.Count;
		}

		// Token: 0x060032FA RID: 13050 RVA: 0x00080756 File Offset: 0x0007E956
		public string GetFormulaArray(int index)
		{
			return this.formula[index];
		}

		// Token: 0x170012AB RID: 4779
		// (get) Token: 0x060032FB RID: 13051 RVA: 0x00080764 File Offset: 0x0007E964
		// (set) Token: 0x060032FC RID: 13052 RVA: 0x0008076C File Offset: 0x0007E96C
		[XmlElement]
		public List<string> formula
		{
			get
			{
				return this.formulaField;
			}
			set
			{
				this.formulaField = value;
			}
		}

		// Token: 0x170012AC RID: 4780
		// (get) Token: 0x060032FD RID: 13053 RVA: 0x00080775 File Offset: 0x0007E975
		// (set) Token: 0x060032FE RID: 13054 RVA: 0x0008077D File Offset: 0x0007E97D
		[XmlElement]
		public CT_ColorScale colorScale
		{
			get
			{
				return this.colorScaleField;
			}
			set
			{
				this.colorScaleField = value;
			}
		}

		// Token: 0x170012AD RID: 4781
		// (get) Token: 0x060032FF RID: 13055 RVA: 0x00080786 File Offset: 0x0007E986
		// (set) Token: 0x06003300 RID: 13056 RVA: 0x0008078E File Offset: 0x0007E98E
		[XmlElement]
		public CT_DataBar dataBar
		{
			get
			{
				return this.dataBarField;
			}
			set
			{
				this.dataBarField = value;
			}
		}

		// Token: 0x170012AE RID: 4782
		// (get) Token: 0x06003301 RID: 13057 RVA: 0x00080797 File Offset: 0x0007E997
		// (set) Token: 0x06003302 RID: 13058 RVA: 0x0008079F File Offset: 0x0007E99F
		[XmlElement]
		public CT_IconSet iconSet
		{
			get
			{
				return this.iconSetField;
			}
			set
			{
				this.iconSetField = value;
			}
		}

		// Token: 0x170012AF RID: 4783
		// (get) Token: 0x06003303 RID: 13059 RVA: 0x000807A8 File Offset: 0x0007E9A8
		// (set) Token: 0x06003304 RID: 13060 RVA: 0x000807B0 File Offset: 0x0007E9B0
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

		// Token: 0x170012B0 RID: 4784
		// (get) Token: 0x06003305 RID: 13061 RVA: 0x000807B9 File Offset: 0x0007E9B9
		// (set) Token: 0x06003306 RID: 13062 RVA: 0x000807C1 File Offset: 0x0007E9C1
		[XmlAttribute]
		public ST_CfType type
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

		// Token: 0x170012B1 RID: 4785
		// (get) Token: 0x06003307 RID: 13063 RVA: 0x000807CA File Offset: 0x0007E9CA
		// (set) Token: 0x06003308 RID: 13064 RVA: 0x000807D2 File Offset: 0x0007E9D2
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

		// Token: 0x170012B2 RID: 4786
		// (get) Token: 0x06003309 RID: 13065 RVA: 0x000807DB File Offset: 0x0007E9DB
		// (set) Token: 0x0600330A RID: 13066 RVA: 0x000807E3 File Offset: 0x0007E9E3
		[XmlAttribute]
		public uint dxfId
		{
			get
			{
				return this.dxfIdField;
			}
			set
			{
				this.dxfIdField = value;
				this.dxfIdFieldSpecified = true;
			}
		}

		// Token: 0x170012B3 RID: 4787
		// (get) Token: 0x0600330B RID: 13067 RVA: 0x000807F3 File Offset: 0x0007E9F3
		// (set) Token: 0x0600330C RID: 13068 RVA: 0x000807FB File Offset: 0x0007E9FB
		[XmlIgnore]
		public bool dxfIdSpecified
		{
			get
			{
				return this.dxfIdFieldSpecified;
			}
			set
			{
				this.dxfIdFieldSpecified = value;
			}
		}

		// Token: 0x170012B4 RID: 4788
		// (get) Token: 0x0600330D RID: 13069 RVA: 0x00080804 File Offset: 0x0007EA04
		// (set) Token: 0x0600330E RID: 13070 RVA: 0x0008080C File Offset: 0x0007EA0C
		[XmlAttribute]
		public int priority
		{
			get
			{
				return this.priorityField;
			}
			set
			{
				this.priorityField = value;
			}
		}

		// Token: 0x170012B5 RID: 4789
		// (get) Token: 0x0600330F RID: 13071 RVA: 0x00080815 File Offset: 0x0007EA15
		// (set) Token: 0x06003310 RID: 13072 RVA: 0x0008081D File Offset: 0x0007EA1D
		[XmlAttribute]
		[DefaultValue(false)]
		public bool stopIfTrue
		{
			get
			{
				return this.stopIfTrueField;
			}
			set
			{
				this.stopIfTrueField = value;
			}
		}

		// Token: 0x170012B6 RID: 4790
		// (get) Token: 0x06003311 RID: 13073 RVA: 0x00080826 File Offset: 0x0007EA26
		// (set) Token: 0x06003312 RID: 13074 RVA: 0x0008082E File Offset: 0x0007EA2E
		[DefaultValue(true)]
		[XmlAttribute]
		public bool aboveAverage
		{
			get
			{
				return this.aboveAverageField;
			}
			set
			{
				this.aboveAverageField = value;
			}
		}

		// Token: 0x170012B7 RID: 4791
		// (get) Token: 0x06003313 RID: 13075 RVA: 0x00080837 File Offset: 0x0007EA37
		// (set) Token: 0x06003314 RID: 13076 RVA: 0x0008083F File Offset: 0x0007EA3F
		[DefaultValue(false)]
		[XmlAttribute]
		public bool percent
		{
			get
			{
				return this.percentField;
			}
			set
			{
				this.percentField = value;
			}
		}

		// Token: 0x170012B8 RID: 4792
		// (get) Token: 0x06003315 RID: 13077 RVA: 0x00080848 File Offset: 0x0007EA48
		// (set) Token: 0x06003316 RID: 13078 RVA: 0x00080850 File Offset: 0x0007EA50
		[DefaultValue(false)]
		public bool bottom
		{
			get
			{
				return this.bottomField;
			}
			set
			{
				this.bottomField = value;
			}
		}

		// Token: 0x170012B9 RID: 4793
		// (get) Token: 0x06003317 RID: 13079 RVA: 0x00080859 File Offset: 0x0007EA59
		// (set) Token: 0x06003318 RID: 13080 RVA: 0x00080861 File Offset: 0x0007EA61
		[XmlAttribute]
		public ST_ConditionalFormattingOperator? @operator
		{
			get
			{
				return this.operatorField;
			}
			set
			{
				this.operatorField = value;
			}
		}

		// Token: 0x170012BA RID: 4794
		// (get) Token: 0x06003319 RID: 13081 RVA: 0x0008086A File Offset: 0x0007EA6A
		// (set) Token: 0x0600331A RID: 13082 RVA: 0x00080872 File Offset: 0x0007EA72
		[XmlIgnore]
		public bool operatorSpecified
		{
			get
			{
				return this.operatorFieldSpecified;
			}
			set
			{
				this.operatorFieldSpecified = value;
			}
		}

		// Token: 0x170012BB RID: 4795
		// (get) Token: 0x0600331B RID: 13083 RVA: 0x0008087B File Offset: 0x0007EA7B
		// (set) Token: 0x0600331C RID: 13084 RVA: 0x00080883 File Offset: 0x0007EA83
		[XmlAttribute]
		public string text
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

		// Token: 0x170012BC RID: 4796
		// (get) Token: 0x0600331D RID: 13085 RVA: 0x0008088C File Offset: 0x0007EA8C
		// (set) Token: 0x0600331E RID: 13086 RVA: 0x00080894 File Offset: 0x0007EA94
		[XmlAttribute]
		public ST_TimePeriod? timePeriod
		{
			get
			{
				return this.timePeriodField;
			}
			set
			{
				this.timePeriodField = value;
			}
		}

		// Token: 0x170012BD RID: 4797
		// (get) Token: 0x0600331F RID: 13087 RVA: 0x0008089D File Offset: 0x0007EA9D
		// (set) Token: 0x06003320 RID: 13088 RVA: 0x000808A5 File Offset: 0x0007EAA5
		[XmlIgnore]
		public bool timePeriodSpecified
		{
			get
			{
				return this.timePeriodFieldSpecified;
			}
			set
			{
				this.timePeriodFieldSpecified = value;
			}
		}

		// Token: 0x170012BE RID: 4798
		// (get) Token: 0x06003321 RID: 13089 RVA: 0x000808AE File Offset: 0x0007EAAE
		// (set) Token: 0x06003322 RID: 13090 RVA: 0x000808B6 File Offset: 0x0007EAB6
		[XmlAttribute]
		public uint rank
		{
			get
			{
				return this.rankField;
			}
			set
			{
				this.rankField = value;
			}
		}

		// Token: 0x170012BF RID: 4799
		// (get) Token: 0x06003323 RID: 13091 RVA: 0x000808BF File Offset: 0x0007EABF
		// (set) Token: 0x06003324 RID: 13092 RVA: 0x000808C7 File Offset: 0x0007EAC7
		[XmlIgnore]
		public bool rankSpecified
		{
			get
			{
				return this.rankFieldSpecified;
			}
			set
			{
				this.rankFieldSpecified = value;
			}
		}

		// Token: 0x170012C0 RID: 4800
		// (get) Token: 0x06003325 RID: 13093 RVA: 0x000808D0 File Offset: 0x0007EAD0
		// (set) Token: 0x06003326 RID: 13094 RVA: 0x000808D8 File Offset: 0x0007EAD8
		[XmlAttribute]
		public int stdDev
		{
			get
			{
				return this.stdDevField;
			}
			set
			{
				this.stdDevField = value;
			}
		}

		// Token: 0x170012C1 RID: 4801
		// (get) Token: 0x06003327 RID: 13095 RVA: 0x000808E1 File Offset: 0x0007EAE1
		// (set) Token: 0x06003328 RID: 13096 RVA: 0x000808E9 File Offset: 0x0007EAE9
		[XmlIgnore]
		public bool stdDevSpecified
		{
			get
			{
				return this.stdDevFieldSpecified;
			}
			set
			{
				this.stdDevFieldSpecified = value;
			}
		}

		// Token: 0x170012C2 RID: 4802
		// (get) Token: 0x06003329 RID: 13097 RVA: 0x000808F2 File Offset: 0x0007EAF2
		// (set) Token: 0x0600332A RID: 13098 RVA: 0x000808FA File Offset: 0x0007EAFA
		[DefaultValue(false)]
		[XmlAttribute]
		public bool equalAverage
		{
			get
			{
				return this.equalAverageField;
			}
			set
			{
				this.equalAverageField = value;
			}
		}

		// Token: 0x0400206F RID: 8303
		private List<string> formulaField;

		// Token: 0x04002070 RID: 8304
		private CT_ColorScale colorScaleField;

		// Token: 0x04002071 RID: 8305
		private CT_DataBar dataBarField;

		// Token: 0x04002072 RID: 8306
		private CT_IconSet iconSetField;

		// Token: 0x04002073 RID: 8307
		private CT_ExtensionList extLstField;

		// Token: 0x04002074 RID: 8308
		private ST_CfType typeField;

		// Token: 0x04002075 RID: 8309
		private bool typeFieldSpecified;

		// Token: 0x04002076 RID: 8310
		private uint dxfIdField;

		// Token: 0x04002077 RID: 8311
		private bool dxfIdFieldSpecified;

		// Token: 0x04002078 RID: 8312
		private int priorityField;

		// Token: 0x04002079 RID: 8313
		private bool stopIfTrueField;

		// Token: 0x0400207A RID: 8314
		private bool aboveAverageField;

		// Token: 0x0400207B RID: 8315
		private bool percentField;

		// Token: 0x0400207C RID: 8316
		private bool bottomField;

		// Token: 0x0400207D RID: 8317
		private ST_ConditionalFormattingOperator? operatorField;

		// Token: 0x0400207E RID: 8318
		private bool operatorFieldSpecified;

		// Token: 0x0400207F RID: 8319
		private string textField;

		// Token: 0x04002080 RID: 8320
		private ST_TimePeriod? timePeriodField;

		// Token: 0x04002081 RID: 8321
		private bool timePeriodFieldSpecified;

		// Token: 0x04002082 RID: 8322
		private uint rankField;

		// Token: 0x04002083 RID: 8323
		private bool rankFieldSpecified;

		// Token: 0x04002084 RID: 8324
		private int stdDevField;

		// Token: 0x04002085 RID: 8325
		private bool stdDevFieldSpecified;

		// Token: 0x04002086 RID: 8326
		private bool equalAverageField;
	}
}
