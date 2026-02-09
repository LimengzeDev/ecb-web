using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200026D RID: 621
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_CellXfs
	{
		// Token: 0x06001AAE RID: 6830 RVA: 0x0003F95C File Offset: 0x0003DB5C
		public static CT_CellXfs Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CellXfs ct_CellXfs = new CT_CellXfs();
			ct_CellXfs.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			ct_CellXfs.xf = new List<CT_Xf>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "xf")
				{
					ct_CellXfs.xf.Add(CT_Xf.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_CellXfs;
		}

		// Token: 0x06001AAF RID: 6831 RVA: 0x0003FA04 File Offset: 0x0003DC04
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

		// Token: 0x06001AB1 RID: 6833 RVA: 0x0003FAAC File Offset: 0x0003DCAC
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

		// Token: 0x17000A20 RID: 2592
		// (get) Token: 0x06001AB2 RID: 6834 RVA: 0x0003FADF File Offset: 0x0003DCDF
		// (set) Token: 0x06001AB3 RID: 6835 RVA: 0x0003FAE7 File Offset: 0x0003DCE7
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

		// Token: 0x17000A21 RID: 2593
		// (get) Token: 0x06001AB4 RID: 6836 RVA: 0x0003FAF0 File Offset: 0x0003DCF0
		// (set) Token: 0x06001AB5 RID: 6837 RVA: 0x0003FAF8 File Offset: 0x0003DCF8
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

		// Token: 0x17000A22 RID: 2594
		// (get) Token: 0x06001AB6 RID: 6838 RVA: 0x0003FB01 File Offset: 0x0003DD01
		// (set) Token: 0x06001AB7 RID: 6839 RVA: 0x0003FB09 File Offset: 0x0003DD09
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

		// Token: 0x04000E3F RID: 3647
		private List<CT_Xf> xfField;

		// Token: 0x04000E40 RID: 3648
		private uint countField;

		// Token: 0x04000E41 RID: 3649
		private bool countFieldSpecified;
	}
}
