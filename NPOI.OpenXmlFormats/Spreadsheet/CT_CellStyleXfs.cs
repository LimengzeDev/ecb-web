using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000262 RID: 610
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_CellStyleXfs
	{
		// Token: 0x060019C1 RID: 6593 RVA: 0x0003DB74 File Offset: 0x0003BD74
		public static CT_CellStyleXfs Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CellStyleXfs ct_CellStyleXfs = new CT_CellStyleXfs();
			ct_CellStyleXfs.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			ct_CellStyleXfs.xf = new List<CT_Xf>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "xf")
				{
					ct_CellStyleXfs.xf.Add(CT_Xf.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_CellStyleXfs;
		}

		// Token: 0x060019C2 RID: 6594 RVA: 0x0003DC1C File Offset: 0x0003BE1C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.xf != null)
			{
				foreach (CT_Xf ct_Xf in this.xf)
				{
					ct_Xf.Write(sw, "xf");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x060019C4 RID: 6596 RVA: 0x0003DCC4 File Offset: 0x0003BEC4
		public CT_Xf AddNewXf()
		{
			if (this.xfField == null)
			{
				this.xfField = new List<CT_Xf>();
			}
			CT_Xf ct_Xf = new CT_Xf();
			this.xfField.Add(ct_Xf);
			return ct_Xf;
		}

		// Token: 0x170009D0 RID: 2512
		// (get) Token: 0x060019C5 RID: 6597 RVA: 0x0003DCF7 File Offset: 0x0003BEF7
		// (set) Token: 0x060019C6 RID: 6598 RVA: 0x0003DCFF File Offset: 0x0003BEFF
		[XmlElement]
		public List<CT_Xf> xf
		{
			get
			{
				return this.xfField;
			}
			set
			{
				this.xfField = value;
			}
		}

		// Token: 0x170009D1 RID: 2513
		// (get) Token: 0x060019C7 RID: 6599 RVA: 0x0003DD08 File Offset: 0x0003BF08
		// (set) Token: 0x060019C8 RID: 6600 RVA: 0x0003DD10 File Offset: 0x0003BF10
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

		// Token: 0x170009D2 RID: 2514
		// (get) Token: 0x060019C9 RID: 6601 RVA: 0x0003DD19 File Offset: 0x0003BF19
		// (set) Token: 0x060019CA RID: 6602 RVA: 0x0003DD21 File Offset: 0x0003BF21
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

		// Token: 0x04000DEF RID: 3567
		private List<CT_Xf> xfField;

		// Token: 0x04000DF0 RID: 3568
		private uint countField;

		// Token: 0x04000DF1 RID: 3569
		private bool countFieldSpecified;
	}
}
