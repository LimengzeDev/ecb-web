using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000224 RID: 548
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_MeasureDimensionMap
	{
		// Token: 0x0600158C RID: 5516 RVA: 0x00033984 File Offset: 0x00031B84
		public static CT_MeasureDimensionMap Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_MeasureDimensionMap ct_MeasureDimensionMap = new CT_MeasureDimensionMap();
			if (node.Attributes["measureGroup"] != null)
			{
				ct_MeasureDimensionMap.measureGroup = XmlHelper.ReadUInt(node.Attributes["measureGroup"]);
			}
			if (node.Attributes["dimension"] != null)
			{
				ct_MeasureDimensionMap.dimension = XmlHelper.ReadUInt(node.Attributes["dimension"]);
			}
			return ct_MeasureDimensionMap;
		}

		// Token: 0x0600158D RID: 5517 RVA: 0x000339F7 File Offset: 0x00031BF7
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "measureGroup", this.measureGroup);
			XmlHelper.WriteAttribute(sw, "dimension", this.dimension);
			sw.Write("/>");
		}

		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x0600158E RID: 5518 RVA: 0x00033A37 File Offset: 0x00031C37
		// (set) Token: 0x0600158F RID: 5519 RVA: 0x00033A3F File Offset: 0x00031C3F
		[XmlAttribute]
		public uint measureGroup
		{
			get
			{
				return this.measureGroupField;
			}
			set
			{
				this.measureGroupField = value;
			}
		}

		// Token: 0x17000825 RID: 2085
		// (get) Token: 0x06001590 RID: 5520 RVA: 0x00033A48 File Offset: 0x00031C48
		// (set) Token: 0x06001591 RID: 5521 RVA: 0x00033A50 File Offset: 0x00031C50
		[XmlIgnore]
		public bool measureGroupSpecified
		{
			get
			{
				return this.measureGroupFieldSpecified;
			}
			set
			{
				this.measureGroupFieldSpecified = value;
			}
		}

		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x06001592 RID: 5522 RVA: 0x00033A59 File Offset: 0x00031C59
		// (set) Token: 0x06001593 RID: 5523 RVA: 0x00033A61 File Offset: 0x00031C61
		[XmlAttribute]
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

		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x06001594 RID: 5524 RVA: 0x00033A6A File Offset: 0x00031C6A
		// (set) Token: 0x06001595 RID: 5525 RVA: 0x00033A72 File Offset: 0x00031C72
		[XmlIgnore]
		public bool dimensionSpecified
		{
			get
			{
				return this.dimensionFieldSpecified;
			}
			set
			{
				this.dimensionFieldSpecified = value;
			}
		}

		// Token: 0x04000BA9 RID: 2985
		private uint measureGroupField;

		// Token: 0x04000BAA RID: 2986
		private bool measureGroupFieldSpecified;

		// Token: 0x04000BAB RID: 2987
		private uint dimensionField;

		// Token: 0x04000BAC RID: 2988
		private bool dimensionFieldSpecified;
	}
}
