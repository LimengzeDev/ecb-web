using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000214 RID: 532
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_Sets
	{
		// Token: 0x060014F1 RID: 5361 RVA: 0x00032004 File Offset: 0x00030204
		public static CT_Sets Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Sets ct_Sets = new CT_Sets();
			if (node.Attributes["count"] != null)
			{
				ct_Sets.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_Sets.set = new List<CT_Set>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "set")
				{
					ct_Sets.set.Add(CT_Set.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Sets;
		}

		// Token: 0x060014F2 RID: 5362 RVA: 0x000320C0 File Offset: 0x000302C0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.set != null)
			{
				foreach (CT_Set ct_Set in this.set)
				{
					ct_Set.Write(sw, "set");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x060014F3 RID: 5363 RVA: 0x00032160 File Offset: 0x00030360
		public CT_Sets()
		{
			this.setField = new List<CT_Set>();
		}

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x060014F4 RID: 5364 RVA: 0x00032173 File Offset: 0x00030373
		// (set) Token: 0x060014F5 RID: 5365 RVA: 0x0003217B File Offset: 0x0003037B
		[XmlElement("set", Order = 0)]
		public List<CT_Set> set
		{
			get
			{
				return this.setField;
			}
			set
			{
				this.setField = value;
			}
		}

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x060014F6 RID: 5366 RVA: 0x00032184 File Offset: 0x00030384
		// (set) Token: 0x060014F7 RID: 5367 RVA: 0x0003218C File Offset: 0x0003038C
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

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x060014F8 RID: 5368 RVA: 0x00032195 File Offset: 0x00030395
		// (set) Token: 0x060014F9 RID: 5369 RVA: 0x0003219D File Offset: 0x0003039D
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

		// Token: 0x04000B6A RID: 2922
		private List<CT_Set> setField;

		// Token: 0x04000B6B RID: 2923
		private uint countField;

		// Token: 0x04000B6C RID: 2924
		private bool countFieldSpecified;
	}
}
