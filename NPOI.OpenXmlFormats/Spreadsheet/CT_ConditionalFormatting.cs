using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000502 RID: 1282
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_ConditionalFormatting
	{
		// Token: 0x060032E4 RID: 13028 RVA: 0x0007FE2C File Offset: 0x0007E02C
		public static CT_ConditionalFormatting Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ConditionalFormatting ct_ConditionalFormatting = new CT_ConditionalFormatting();
			ct_ConditionalFormatting.pivot = XmlHelper.ReadBool(node.Attributes["pivot"]);
			ct_ConditionalFormatting.sqref = XmlHelper.ReadString(node.Attributes["sqref"]);
			ct_ConditionalFormatting.cfRule = new List<CT_CfRule>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "extLst")
				{
					ct_ConditionalFormatting.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cfRule")
				{
					ct_ConditionalFormatting.cfRule.Add(CT_CfRule.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_ConditionalFormatting;
		}

		// Token: 0x060032E5 RID: 13029 RVA: 0x0007FF10 File Offset: 0x0007E110
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			if (this.pivot)
			{
				XmlHelper.WriteAttribute(sw, "pivot", this.pivot);
			}
			XmlHelper.WriteAttribute(sw, "sqref", this.sqref);
			sw.Write(">");
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			if (this.cfRule != null)
			{
				foreach (CT_CfRule ct_CfRule in this.cfRule)
				{
					ct_CfRule.Write(sw, "cfRule");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x060032E6 RID: 13030 RVA: 0x0007FFE0 File Offset: 0x0007E1E0
		public CT_ConditionalFormatting()
		{
			this.pivotField = false;
		}

		// Token: 0x060032E7 RID: 13031 RVA: 0x0007FFEF File Offset: 0x0007E1EF
		public int sizeOfCfRuleArray()
		{
			if (this.cfRule == null)
			{
				return 0;
			}
			return this.cfRule.Count;
		}

		// Token: 0x060032E8 RID: 13032 RVA: 0x00080006 File Offset: 0x0007E206
		public void Set(CT_ConditionalFormatting obj)
		{
			this.cfRuleField = obj.cfRuleField;
			this.extLstField = obj.extLstField;
			this.pivotField = obj.pivotField;
			this.sqrefField = obj.sqrefField;
		}

		// Token: 0x060032E9 RID: 13033 RVA: 0x00080038 File Offset: 0x0007E238
		public CT_CfRule GetCfRuleArray(int index)
		{
			return this.cfRule[index];
		}

		// Token: 0x060032EA RID: 13034 RVA: 0x00080048 File Offset: 0x0007E248
		public CT_CfRule AddNewCfRule()
		{
			if (this.cfRule == null)
			{
				this.cfRule = new List<CT_CfRule>();
			}
			CT_CfRule ct_CfRule = new CT_CfRule();
			this.cfRule.Add(ct_CfRule);
			return ct_CfRule;
		}

		// Token: 0x170012A7 RID: 4775
		// (get) Token: 0x060032EB RID: 13035 RVA: 0x0008007B File Offset: 0x0007E27B
		// (set) Token: 0x060032EC RID: 13036 RVA: 0x00080083 File Offset: 0x0007E283
		[XmlElement]
		public List<CT_CfRule> cfRule
		{
			get
			{
				return this.cfRuleField;
			}
			set
			{
				this.cfRuleField = value;
			}
		}

		// Token: 0x170012A8 RID: 4776
		// (get) Token: 0x060032ED RID: 13037 RVA: 0x0008008C File Offset: 0x0007E28C
		// (set) Token: 0x060032EE RID: 13038 RVA: 0x00080094 File Offset: 0x0007E294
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

		// Token: 0x170012A9 RID: 4777
		// (get) Token: 0x060032EF RID: 13039 RVA: 0x0008009D File Offset: 0x0007E29D
		// (set) Token: 0x060032F0 RID: 13040 RVA: 0x000800A5 File Offset: 0x0007E2A5
		[XmlAttribute]
		[DefaultValue(false)]
		public bool pivot
		{
			get
			{
				return this.pivotField;
			}
			set
			{
				this.pivotField = value;
			}
		}

		// Token: 0x170012AA RID: 4778
		// (get) Token: 0x060032F1 RID: 13041 RVA: 0x000800AE File Offset: 0x0007E2AE
		// (set) Token: 0x060032F2 RID: 13042 RVA: 0x000800B6 File Offset: 0x0007E2B6
		[XmlAttribute]
		public string sqref
		{
			get
			{
				return this.sqrefField;
			}
			set
			{
				this.sqrefField = value;
			}
		}

		// Token: 0x0400206B RID: 8299
		private List<CT_CfRule> cfRuleField;

		// Token: 0x0400206C RID: 8300
		private CT_ExtensionList extLstField;

		// Token: 0x0400206D RID: 8301
		private bool pivotField;

		// Token: 0x0400206E RID: 8302
		private string sqrefField;
	}
}
