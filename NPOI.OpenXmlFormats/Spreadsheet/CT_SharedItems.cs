using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020001F6 RID: 502
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_SharedItems
	{
		// Token: 0x060012B1 RID: 4785 RVA: 0x0002C7F0 File Offset: 0x0002A9F0
		public static CT_SharedItems Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SharedItems ct_SharedItems = new CT_SharedItems();
			if (node.Attributes["containsSemiMixedTypes"] != null)
			{
				ct_SharedItems.containsSemiMixedTypes = XmlHelper.ReadBool(node.Attributes["containsSemiMixedTypes"]);
			}
			if (node.Attributes["containsNonDate"] != null)
			{
				ct_SharedItems.containsNonDate = XmlHelper.ReadBool(node.Attributes["containsNonDate"]);
			}
			if (node.Attributes["containsDate"] != null)
			{
				ct_SharedItems.containsDate = XmlHelper.ReadBool(node.Attributes["containsDate"]);
			}
			if (node.Attributes["containsString"] != null)
			{
				ct_SharedItems.containsString = XmlHelper.ReadBool(node.Attributes["containsString"]);
			}
			if (node.Attributes["containsBlank"] != null)
			{
				ct_SharedItems.containsBlank = XmlHelper.ReadBool(node.Attributes["containsBlank"]);
			}
			if (node.Attributes["containsMixedTypes"] != null)
			{
				ct_SharedItems.containsMixedTypes = XmlHelper.ReadBool(node.Attributes["containsMixedTypes"]);
			}
			if (node.Attributes["containsNumber"] != null)
			{
				ct_SharedItems.containsNumber = XmlHelper.ReadBool(node.Attributes["containsNumber"]);
			}
			if (node.Attributes["containsInteger"] != null)
			{
				ct_SharedItems.containsInteger = XmlHelper.ReadBool(node.Attributes["containsInteger"]);
			}
			if (node.Attributes["minValue"] != null)
			{
				ct_SharedItems.minValue = XmlHelper.ReadDouble(node.Attributes["minValue"]);
			}
			if (node.Attributes["maxValue"] != null)
			{
				ct_SharedItems.maxValue = XmlHelper.ReadDouble(node.Attributes["maxValue"]);
			}
			if (node.Attributes["minDate"] != null)
			{
				ct_SharedItems.minDate = XmlHelper.ReadDateTime(node.Attributes["minDate"]);
			}
			if (node.Attributes["maxDate"] != null)
			{
				ct_SharedItems.maxDate = XmlHelper.ReadDateTime(node.Attributes["maxDate"]);
			}
			if (node.Attributes["count"] != null)
			{
				ct_SharedItems.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			if (node.Attributes["longText"] != null)
			{
				ct_SharedItems.longText = XmlHelper.ReadBool(node.Attributes["longText"]);
			}
			ct_SharedItems.Items = new List<object>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "n")
				{
					ct_SharedItems.Items.Add(CT_Number.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "b")
				{
					ct_SharedItems.Items.Add(CT_Boolean.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "d")
				{
					ct_SharedItems.Items.Add(CT_DateTime.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "e")
				{
					ct_SharedItems.Items.Add(CT_Error.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "m")
				{
					ct_SharedItems.Items.Add(CT_Missing.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "s")
				{
					ct_SharedItems.Items.Add(CT_String.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_SharedItems;
		}

		// Token: 0x060012B2 RID: 4786 RVA: 0x0002CBCC File Offset: 0x0002ADCC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "containsSemiMixedTypes", this.containsSemiMixedTypes);
			XmlHelper.WriteAttribute(sw, "containsNonDate", this.containsNonDate);
			XmlHelper.WriteAttribute(sw, "containsDate", this.containsDate);
			XmlHelper.WriteAttribute(sw, "containsString", this.containsString);
			XmlHelper.WriteAttribute(sw, "containsBlank", this.containsBlank);
			XmlHelper.WriteAttribute(sw, "containsMixedTypes", this.containsMixedTypes);
			XmlHelper.WriteAttribute(sw, "containsNumber", this.containsNumber);
			XmlHelper.WriteAttribute(sw, "containsInteger", this.containsInteger);
			XmlHelper.WriteAttribute(sw, "minValue", this.minValue);
			XmlHelper.WriteAttribute(sw, "maxValue", this.maxValue);
			XmlHelper.WriteAttribute(sw, "minDate", this.minDate);
			XmlHelper.WriteAttribute(sw, "maxDate", this.maxDate);
			XmlHelper.WriteAttribute(sw, "count", this.count);
			XmlHelper.WriteAttribute(sw, "longText", this.longText);
			sw.Write(">");
			foreach (object obj in this.Items)
			{
				if (obj is CT_Number)
				{
					((CT_Number)obj).Write(sw, "n");
				}
				else if (obj is CT_Boolean)
				{
					((CT_Boolean)obj).Write(sw, "b");
				}
				else if (obj is CT_DateTime)
				{
					((CT_DateTime)obj).Write(sw, "d");
				}
				else if (obj is CT_Error)
				{
					((CT_Error)obj).Write(sw, "e");
				}
				else if (obj is CT_Missing)
				{
					((CT_Missing)obj).Write(sw, "m");
				}
				else if (obj is CT_String)
				{
					((CT_String)obj).Write(sw, "s");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x060012B3 RID: 4787 RVA: 0x0002CDDC File Offset: 0x0002AFDC
		public CT_SharedItems()
		{
			this.itemsField = new List<object>();
			this.containsSemiMixedTypesField = true;
			this.containsNonDateField = true;
			this.containsDateField = false;
			this.containsStringField = true;
			this.containsBlankField = false;
			this.containsMixedTypesField = false;
			this.containsNumberField = false;
			this.containsIntegerField = false;
			this.longTextField = false;
		}

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x060012B4 RID: 4788 RVA: 0x0002CE39 File Offset: 0x0002B039
		// (set) Token: 0x060012B5 RID: 4789 RVA: 0x0002CE41 File Offset: 0x0002B041
		[XmlElement("s", typeof(CT_String), Order = 0)]
		[XmlElement("m", typeof(CT_Missing), Order = 0)]
		[XmlElement("n", typeof(CT_Number), Order = 0)]
		[XmlElement("d", typeof(CT_DateTime), Order = 0)]
		[XmlElement("e", typeof(CT_Error), Order = 0)]
		[XmlElement("b", typeof(CT_Boolean), Order = 0)]
		public List<object> Items
		{
			get
			{
				return this.itemsField;
			}
			set
			{
				this.itemsField = value;
			}
		}

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x060012B6 RID: 4790 RVA: 0x0002CE4A File Offset: 0x0002B04A
		// (set) Token: 0x060012B7 RID: 4791 RVA: 0x0002CE52 File Offset: 0x0002B052
		[XmlAttribute]
		[DefaultValue(true)]
		public bool containsSemiMixedTypes
		{
			get
			{
				return this.containsSemiMixedTypesField;
			}
			set
			{
				this.containsSemiMixedTypesField = value;
			}
		}

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x060012B8 RID: 4792 RVA: 0x0002CE5B File Offset: 0x0002B05B
		// (set) Token: 0x060012B9 RID: 4793 RVA: 0x0002CE63 File Offset: 0x0002B063
		[DefaultValue(true)]
		[XmlAttribute]
		public bool containsNonDate
		{
			get
			{
				return this.containsNonDateField;
			}
			set
			{
				this.containsNonDateField = value;
			}
		}

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x060012BA RID: 4794 RVA: 0x0002CE6C File Offset: 0x0002B06C
		// (set) Token: 0x060012BB RID: 4795 RVA: 0x0002CE74 File Offset: 0x0002B074
		[XmlAttribute]
		[DefaultValue(false)]
		public bool containsDate
		{
			get
			{
				return this.containsDateField;
			}
			set
			{
				this.containsDateField = value;
			}
		}

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x060012BC RID: 4796 RVA: 0x0002CE7D File Offset: 0x0002B07D
		// (set) Token: 0x060012BD RID: 4797 RVA: 0x0002CE85 File Offset: 0x0002B085
		[DefaultValue(true)]
		[XmlAttribute]
		public bool containsString
		{
			get
			{
				return this.containsStringField;
			}
			set
			{
				this.containsStringField = value;
			}
		}

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x060012BE RID: 4798 RVA: 0x0002CE8E File Offset: 0x0002B08E
		// (set) Token: 0x060012BF RID: 4799 RVA: 0x0002CE96 File Offset: 0x0002B096
		[DefaultValue(false)]
		[XmlAttribute]
		public bool containsBlank
		{
			get
			{
				return this.containsBlankField;
			}
			set
			{
				this.containsBlankField = value;
			}
		}

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x060012C0 RID: 4800 RVA: 0x0002CE9F File Offset: 0x0002B09F
		// (set) Token: 0x060012C1 RID: 4801 RVA: 0x0002CEA7 File Offset: 0x0002B0A7
		[XmlAttribute]
		[DefaultValue(false)]
		public bool containsMixedTypes
		{
			get
			{
				return this.containsMixedTypesField;
			}
			set
			{
				this.containsMixedTypesField = value;
			}
		}

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x060012C2 RID: 4802 RVA: 0x0002CEB0 File Offset: 0x0002B0B0
		// (set) Token: 0x060012C3 RID: 4803 RVA: 0x0002CEB8 File Offset: 0x0002B0B8
		[XmlAttribute]
		[DefaultValue(false)]
		public bool containsNumber
		{
			get
			{
				return this.containsNumberField;
			}
			set
			{
				this.containsNumberField = value;
			}
		}

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x060012C4 RID: 4804 RVA: 0x0002CEC1 File Offset: 0x0002B0C1
		// (set) Token: 0x060012C5 RID: 4805 RVA: 0x0002CEC9 File Offset: 0x0002B0C9
		[XmlAttribute]
		[DefaultValue(false)]
		public bool containsInteger
		{
			get
			{
				return this.containsIntegerField;
			}
			set
			{
				this.containsIntegerField = value;
			}
		}

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x060012C6 RID: 4806 RVA: 0x0002CED2 File Offset: 0x0002B0D2
		// (set) Token: 0x060012C7 RID: 4807 RVA: 0x0002CEDA File Offset: 0x0002B0DA
		[XmlAttribute]
		public double minValue
		{
			get
			{
				return this.minValueField;
			}
			set
			{
				this.minValueField = value;
			}
		}

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x060012C8 RID: 4808 RVA: 0x0002CEE3 File Offset: 0x0002B0E3
		// (set) Token: 0x060012C9 RID: 4809 RVA: 0x0002CEEB File Offset: 0x0002B0EB
		[XmlIgnore]
		public bool minValueSpecified
		{
			get
			{
				return this.minValueFieldSpecified;
			}
			set
			{
				this.minValueFieldSpecified = value;
			}
		}

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x060012CA RID: 4810 RVA: 0x0002CEF4 File Offset: 0x0002B0F4
		// (set) Token: 0x060012CB RID: 4811 RVA: 0x0002CEFC File Offset: 0x0002B0FC
		[XmlAttribute]
		public double maxValue
		{
			get
			{
				return this.maxValueField;
			}
			set
			{
				this.maxValueField = value;
			}
		}

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x060012CC RID: 4812 RVA: 0x0002CF05 File Offset: 0x0002B105
		// (set) Token: 0x060012CD RID: 4813 RVA: 0x0002CF0D File Offset: 0x0002B10D
		[XmlIgnore]
		public bool maxValueSpecified
		{
			get
			{
				return this.maxValueFieldSpecified;
			}
			set
			{
				this.maxValueFieldSpecified = value;
			}
		}

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x060012CE RID: 4814 RVA: 0x0002CF16 File Offset: 0x0002B116
		// (set) Token: 0x060012CF RID: 4815 RVA: 0x0002CF1E File Offset: 0x0002B11E
		[XmlAttribute]
		public DateTime? minDate
		{
			get
			{
				return this.minDateField;
			}
			set
			{
				this.minDateField = value;
			}
		}

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x060012D0 RID: 4816 RVA: 0x0002CF27 File Offset: 0x0002B127
		// (set) Token: 0x060012D1 RID: 4817 RVA: 0x0002CF2F File Offset: 0x0002B12F
		[XmlIgnore]
		public bool minDateSpecified
		{
			get
			{
				return this.minDateFieldSpecified;
			}
			set
			{
				this.minDateFieldSpecified = value;
			}
		}

		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x060012D2 RID: 4818 RVA: 0x0002CF38 File Offset: 0x0002B138
		// (set) Token: 0x060012D3 RID: 4819 RVA: 0x0002CF40 File Offset: 0x0002B140
		[XmlAttribute]
		public DateTime? maxDate
		{
			get
			{
				return this.maxDateField;
			}
			set
			{
				this.maxDateField = value;
			}
		}

		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x060012D4 RID: 4820 RVA: 0x0002CF49 File Offset: 0x0002B149
		// (set) Token: 0x060012D5 RID: 4821 RVA: 0x0002CF51 File Offset: 0x0002B151
		[XmlIgnore]
		public bool maxDateSpecified
		{
			get
			{
				return this.maxDateFieldSpecified;
			}
			set
			{
				this.maxDateFieldSpecified = value;
			}
		}

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x060012D6 RID: 4822 RVA: 0x0002CF5A File Offset: 0x0002B15A
		// (set) Token: 0x060012D7 RID: 4823 RVA: 0x0002CF62 File Offset: 0x0002B162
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

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x060012D8 RID: 4824 RVA: 0x0002CF6B File Offset: 0x0002B16B
		// (set) Token: 0x060012D9 RID: 4825 RVA: 0x0002CF73 File Offset: 0x0002B173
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

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x060012DA RID: 4826 RVA: 0x0002CF7C File Offset: 0x0002B17C
		// (set) Token: 0x060012DB RID: 4827 RVA: 0x0002CF84 File Offset: 0x0002B184
		[XmlAttribute]
		[DefaultValue(false)]
		public bool longText
		{
			get
			{
				return this.longTextField;
			}
			set
			{
				this.longTextField = value;
			}
		}

		// Token: 0x04000A6D RID: 2669
		private List<object> itemsField;

		// Token: 0x04000A6E RID: 2670
		private bool containsSemiMixedTypesField;

		// Token: 0x04000A6F RID: 2671
		private bool containsNonDateField;

		// Token: 0x04000A70 RID: 2672
		private bool containsDateField;

		// Token: 0x04000A71 RID: 2673
		private bool containsStringField;

		// Token: 0x04000A72 RID: 2674
		private bool containsBlankField;

		// Token: 0x04000A73 RID: 2675
		private bool containsMixedTypesField;

		// Token: 0x04000A74 RID: 2676
		private bool containsNumberField;

		// Token: 0x04000A75 RID: 2677
		private bool containsIntegerField;

		// Token: 0x04000A76 RID: 2678
		private double minValueField;

		// Token: 0x04000A77 RID: 2679
		private bool minValueFieldSpecified;

		// Token: 0x04000A78 RID: 2680
		private double maxValueField;

		// Token: 0x04000A79 RID: 2681
		private bool maxValueFieldSpecified;

		// Token: 0x04000A7A RID: 2682
		private DateTime? minDateField;

		// Token: 0x04000A7B RID: 2683
		private bool minDateFieldSpecified;

		// Token: 0x04000A7C RID: 2684
		private DateTime? maxDateField;

		// Token: 0x04000A7D RID: 2685
		private bool maxDateFieldSpecified;

		// Token: 0x04000A7E RID: 2686
		private uint countField;

		// Token: 0x04000A7F RID: 2687
		private bool countFieldSpecified;

		// Token: 0x04000A80 RID: 2688
		private bool longTextField;
	}
}
