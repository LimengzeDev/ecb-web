using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200026C RID: 620
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_CellStyles
	{
		// Token: 0x17000A1D RID: 2589
		// (get) Token: 0x06001AA6 RID: 6822 RVA: 0x0003F7E0 File Offset: 0x0003D9E0
		// (set) Token: 0x06001AA7 RID: 6823 RVA: 0x0003F7E8 File Offset: 0x0003D9E8
		[XmlElement]
		public List<CT_CellStyle> cellStyle
		{
			get
			{
				return this.cellStyleField;
			}
			set
			{
				this.cellStyleField = value;
			}
		}

		// Token: 0x17000A1E RID: 2590
		// (get) Token: 0x06001AA8 RID: 6824 RVA: 0x0003F7F1 File Offset: 0x0003D9F1
		// (set) Token: 0x06001AA9 RID: 6825 RVA: 0x0003F7F9 File Offset: 0x0003D9F9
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

		// Token: 0x17000A1F RID: 2591
		// (get) Token: 0x06001AAA RID: 6826 RVA: 0x0003F802 File Offset: 0x0003DA02
		// (set) Token: 0x06001AAB RID: 6827 RVA: 0x0003F80A File Offset: 0x0003DA0A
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

		// Token: 0x06001AAC RID: 6828 RVA: 0x0003F814 File Offset: 0x0003DA14
		public static CT_CellStyles Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CellStyles ct_CellStyles = new CT_CellStyles();
			ct_CellStyles.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			ct_CellStyles.cellStyle = new List<CT_CellStyle>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "cellStyle")
				{
					ct_CellStyles.cellStyle.Add(CT_CellStyle.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_CellStyles;
		}

		// Token: 0x06001AAD RID: 6829 RVA: 0x0003F8BC File Offset: 0x0003DABC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.cellStyle != null)
			{
				foreach (CT_CellStyle ct_CellStyle in this.cellStyle)
				{
					ct_CellStyle.Write(sw, "cellStyle");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04000E3C RID: 3644
		private List<CT_CellStyle> cellStyleField;

		// Token: 0x04000E3D RID: 3645
		private uint countField;

		// Token: 0x04000E3E RID: 3646
		private bool countFieldSpecified;
	}
}
