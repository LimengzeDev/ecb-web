using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000223 RID: 547
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_MeasureDimensionMaps
	{
		// Token: 0x06001583 RID: 5507 RVA: 0x000337E0 File Offset: 0x000319E0
		public static CT_MeasureDimensionMaps Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_MeasureDimensionMaps ct_MeasureDimensionMaps = new CT_MeasureDimensionMaps();
			if (node.Attributes["count"] != null)
			{
				ct_MeasureDimensionMaps.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_MeasureDimensionMaps.map = new List<CT_MeasureDimensionMap>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "map")
				{
					ct_MeasureDimensionMaps.map.Add(CT_MeasureDimensionMap.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_MeasureDimensionMaps;
		}

		// Token: 0x06001584 RID: 5508 RVA: 0x0003389C File Offset: 0x00031A9C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.map != null)
			{
				foreach (CT_MeasureDimensionMap ct_MeasureDimensionMap in this.map)
				{
					ct_MeasureDimensionMap.Write(sw, "map");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001585 RID: 5509 RVA: 0x0003393C File Offset: 0x00031B3C
		public CT_MeasureDimensionMaps()
		{
			this.mapField = new List<CT_MeasureDimensionMap>();
		}

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x06001586 RID: 5510 RVA: 0x0003394F File Offset: 0x00031B4F
		// (set) Token: 0x06001587 RID: 5511 RVA: 0x00033957 File Offset: 0x00031B57
		[XmlElement("map", Order = 0)]
		public List<CT_MeasureDimensionMap> map
		{
			get
			{
				return this.mapField;
			}
			set
			{
				this.mapField = value;
			}
		}

		// Token: 0x17000822 RID: 2082
		// (get) Token: 0x06001588 RID: 5512 RVA: 0x00033960 File Offset: 0x00031B60
		// (set) Token: 0x06001589 RID: 5513 RVA: 0x00033968 File Offset: 0x00031B68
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

		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x0600158A RID: 5514 RVA: 0x00033971 File Offset: 0x00031B71
		// (set) Token: 0x0600158B RID: 5515 RVA: 0x00033979 File Offset: 0x00031B79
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

		// Token: 0x04000BA6 RID: 2982
		private List<CT_MeasureDimensionMap> mapField;

		// Token: 0x04000BA7 RID: 2983
		private uint countField;

		// Token: 0x04000BA8 RID: 2984
		private bool countFieldSpecified;
	}
}
