using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000209 RID: 521
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_GroupLevels
	{
		// Token: 0x0600143A RID: 5178 RVA: 0x000303D8 File Offset: 0x0002E5D8
		public static CT_GroupLevels Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_GroupLevels ct_GroupLevels = new CT_GroupLevels();
			if (node.Attributes["count"] != null)
			{
				ct_GroupLevels.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_GroupLevels.groupLevel = new List<CT_GroupLevel>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "groupLevel")
				{
					ct_GroupLevels.groupLevel.Add(CT_GroupLevel.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_GroupLevels;
		}

		// Token: 0x0600143B RID: 5179 RVA: 0x00030494 File Offset: 0x0002E694
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.groupLevel != null)
			{
				foreach (CT_GroupLevel ct_GroupLevel in this.groupLevel)
				{
					ct_GroupLevel.Write(sw, "groupLevel");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x0600143C RID: 5180 RVA: 0x00030534 File Offset: 0x0002E734
		public CT_GroupLevels()
		{
			this.groupLevelField = new List<CT_GroupLevel>();
		}

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x0600143D RID: 5181 RVA: 0x00030547 File Offset: 0x0002E747
		// (set) Token: 0x0600143E RID: 5182 RVA: 0x0003054F File Offset: 0x0002E74F
		[XmlElement("groupLevel", Order = 0)]
		public List<CT_GroupLevel> groupLevel
		{
			get
			{
				return this.groupLevelField;
			}
			set
			{
				this.groupLevelField = value;
			}
		}

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x0600143F RID: 5183 RVA: 0x00030558 File Offset: 0x0002E758
		// (set) Token: 0x06001440 RID: 5184 RVA: 0x00030560 File Offset: 0x0002E760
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

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x06001441 RID: 5185 RVA: 0x00030569 File Offset: 0x0002E769
		// (set) Token: 0x06001442 RID: 5186 RVA: 0x00030571 File Offset: 0x0002E771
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

		// Token: 0x04000B1F RID: 2847
		private List<CT_GroupLevel> groupLevelField;

		// Token: 0x04000B20 RID: 2848
		private uint countField;

		// Token: 0x04000B21 RID: 2849
		private bool countFieldSpecified;
	}
}
