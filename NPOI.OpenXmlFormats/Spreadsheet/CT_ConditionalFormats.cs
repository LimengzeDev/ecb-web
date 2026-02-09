using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200023D RID: 573
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_ConditionalFormats
	{
		// Token: 0x060017A3 RID: 6051 RVA: 0x00038CF0 File Offset: 0x00036EF0
		public static CT_ConditionalFormats Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ConditionalFormats ct_ConditionalFormats = new CT_ConditionalFormats();
			if (node.Attributes["count"] != null)
			{
				ct_ConditionalFormats.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_ConditionalFormats.conditionalFormat = new List<CT_ConditionalFormat>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "conditionalFormat")
				{
					ct_ConditionalFormats.conditionalFormat.Add(CT_ConditionalFormat.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_ConditionalFormats;
		}

		// Token: 0x060017A4 RID: 6052 RVA: 0x00038DAC File Offset: 0x00036FAC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.conditionalFormat != null)
			{
				foreach (CT_ConditionalFormat ct_ConditionalFormat in this.conditionalFormat)
				{
					ct_ConditionalFormat.Write(sw, "conditionalFormat");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x060017A5 RID: 6053 RVA: 0x00038E4C File Offset: 0x0003704C
		public CT_ConditionalFormats()
		{
			this.conditionalFormatField = new List<CT_ConditionalFormat>();
			this.countField = 0U;
		}

		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x060017A6 RID: 6054 RVA: 0x00038E66 File Offset: 0x00037066
		// (set) Token: 0x060017A7 RID: 6055 RVA: 0x00038E6E File Offset: 0x0003706E
		[XmlElement("conditionalFormat", Order = 0)]
		public List<CT_ConditionalFormat> conditionalFormat
		{
			get
			{
				return this.conditionalFormatField;
			}
			set
			{
				this.conditionalFormatField = value;
			}
		}

		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x060017A8 RID: 6056 RVA: 0x00038E77 File Offset: 0x00037077
		// (set) Token: 0x060017A9 RID: 6057 RVA: 0x00038E7F File Offset: 0x0003707F
		[XmlAttribute]
		[DefaultValue(typeof(uint), "0")]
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

		// Token: 0x04000CAB RID: 3243
		private List<CT_ConditionalFormat> conditionalFormatField;

		// Token: 0x04000CAC RID: 3244
		private uint countField;
	}
}
