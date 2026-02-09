using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004F1 RID: 1265
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_Scenarios
	{
		// Token: 0x060031E5 RID: 12773 RVA: 0x0007D8B8 File Offset: 0x0007BAB8
		public static CT_Scenarios Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Scenarios ct_Scenarios = new CT_Scenarios();
			ct_Scenarios.current = XmlHelper.ReadUInt(node.Attributes["current"]);
			ct_Scenarios.show = XmlHelper.ReadUInt(node.Attributes["show"]);
			ct_Scenarios.scenario = new List<CT_Scenario>();
			ct_Scenarios.sqref = XmlHelper.ReadString(node.Attributes["sqref"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "scenario")
				{
					ct_Scenarios.scenario.Add(CT_Scenario.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Scenarios;
		}

		// Token: 0x060031E6 RID: 12774 RVA: 0x0007D998 File Offset: 0x0007BB98
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "current", this.current);
			XmlHelper.WriteAttribute(sw, "show", this.show);
			XmlHelper.WriteAttribute(sw, "sqref", this.sqref);
			sw.Write(">");
			if (this.scenario != null)
			{
				foreach (CT_Scenario ct_Scenario in this.scenario)
				{
					ct_Scenario.Write(sw, "scenario");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x1700123C RID: 4668
		// (get) Token: 0x060031E7 RID: 12775 RVA: 0x0007DA58 File Offset: 0x0007BC58
		// (set) Token: 0x060031E8 RID: 12776 RVA: 0x0007DA60 File Offset: 0x0007BC60
		[XmlElement]
		public List<CT_Scenario> scenario
		{
			get
			{
				return this.scenarioField;
			}
			set
			{
				this.scenarioField = value;
			}
		}

		// Token: 0x1700123D RID: 4669
		// (get) Token: 0x060031E9 RID: 12777 RVA: 0x0007DA69 File Offset: 0x0007BC69
		// (set) Token: 0x060031EA RID: 12778 RVA: 0x0007DA71 File Offset: 0x0007BC71
		[XmlAttribute]
		public uint current
		{
			get
			{
				return this.currentField;
			}
			set
			{
				this.currentField = value;
			}
		}

		// Token: 0x1700123E RID: 4670
		// (get) Token: 0x060031EB RID: 12779 RVA: 0x0007DA7A File Offset: 0x0007BC7A
		// (set) Token: 0x060031EC RID: 12780 RVA: 0x0007DA82 File Offset: 0x0007BC82
		[XmlIgnore]
		public bool currentSpecified
		{
			get
			{
				return this.currentFieldSpecified;
			}
			set
			{
				this.currentFieldSpecified = value;
			}
		}

		// Token: 0x1700123F RID: 4671
		// (get) Token: 0x060031ED RID: 12781 RVA: 0x0007DA8B File Offset: 0x0007BC8B
		// (set) Token: 0x060031EE RID: 12782 RVA: 0x0007DA93 File Offset: 0x0007BC93
		[XmlAttribute]
		public uint show
		{
			get
			{
				return this.showField;
			}
			set
			{
				this.showField = value;
			}
		}

		// Token: 0x17001240 RID: 4672
		// (get) Token: 0x060031EF RID: 12783 RVA: 0x0007DA9C File Offset: 0x0007BC9C
		// (set) Token: 0x060031F0 RID: 12784 RVA: 0x0007DAA4 File Offset: 0x0007BCA4
		[XmlIgnore]
		public bool showSpecified
		{
			get
			{
				return this.showFieldSpecified;
			}
			set
			{
				this.showFieldSpecified = value;
			}
		}

		// Token: 0x17001241 RID: 4673
		// (get) Token: 0x060031F1 RID: 12785 RVA: 0x0007DAAD File Offset: 0x0007BCAD
		// (set) Token: 0x060031F2 RID: 12786 RVA: 0x0007DAB5 File Offset: 0x0007BCB5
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

		// Token: 0x04001FEF RID: 8175
		private List<CT_Scenario> scenarioField;

		// Token: 0x04001FF0 RID: 8176
		private uint currentField;

		// Token: 0x04001FF1 RID: 8177
		private bool currentFieldSpecified;

		// Token: 0x04001FF2 RID: 8178
		private uint showField;

		// Token: 0x04001FF3 RID: 8179
		private bool showFieldSpecified;

		// Token: 0x04001FF4 RID: 8180
		private string sqrefField;
	}
}
