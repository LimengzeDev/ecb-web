using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000283 RID: 643
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_MergeCells
	{
		// Token: 0x06001CE2 RID: 7394 RVA: 0x00044F38 File Offset: 0x00043138
		public static CT_MergeCells Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_MergeCells ct_MergeCells = new CT_MergeCells();
			ct_MergeCells.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			ct_MergeCells.mergeCell = new List<CT_MergeCell>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "mergeCell")
				{
					ct_MergeCells.mergeCell.Add(CT_MergeCell.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_MergeCells;
		}

		// Token: 0x06001CE3 RID: 7395 RVA: 0x00044FE0 File Offset: 0x000431E0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.mergeCell != null)
			{
				foreach (CT_MergeCell ct_MergeCell in this.mergeCell)
				{
					ct_MergeCell.Write(sw, "mergeCell");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001CE4 RID: 7396 RVA: 0x00045080 File Offset: 0x00043280
		public CT_MergeCells()
		{
			this.mergeCellField = new List<CT_MergeCell>();
		}

		// Token: 0x06001CE5 RID: 7397 RVA: 0x00045093 File Offset: 0x00043293
		public CT_MergeCell GetMergeCellArray(int index)
		{
			return this.mergeCellField[index];
		}

		// Token: 0x06001CE6 RID: 7398 RVA: 0x000450A1 File Offset: 0x000432A1
		public void SetMergeCellArray(CT_MergeCell[] array)
		{
			this.mergeCell = new List<CT_MergeCell>(array);
		}

		// Token: 0x06001CE7 RID: 7399 RVA: 0x000450AF File Offset: 0x000432AF
		public int sizeOfMergeCellArray()
		{
			return this.mergeCell.Count;
		}

		// Token: 0x06001CE8 RID: 7400 RVA: 0x000450BC File Offset: 0x000432BC
		public CT_MergeCell AddNewMergeCell()
		{
			CT_MergeCell ct_MergeCell = new CT_MergeCell();
			this.mergeCell.Add(ct_MergeCell);
			return ct_MergeCell;
		}

		// Token: 0x17000AB6 RID: 2742
		// (get) Token: 0x06001CE9 RID: 7401 RVA: 0x000450DC File Offset: 0x000432DC
		// (set) Token: 0x06001CEA RID: 7402 RVA: 0x000450E4 File Offset: 0x000432E4
		[XmlElement]
		public List<CT_MergeCell> mergeCell
		{
			get
			{
				return this.mergeCellField;
			}
			set
			{
				this.mergeCellField = value;
			}
		}

		// Token: 0x17000AB7 RID: 2743
		// (get) Token: 0x06001CEB RID: 7403 RVA: 0x000450ED File Offset: 0x000432ED
		// (set) Token: 0x06001CEC RID: 7404 RVA: 0x000450F5 File Offset: 0x000432F5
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

		// Token: 0x17000AB8 RID: 2744
		// (get) Token: 0x06001CED RID: 7405 RVA: 0x000450FE File Offset: 0x000432FE
		// (set) Token: 0x06001CEE RID: 7406 RVA: 0x00045106 File Offset: 0x00043306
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

		// Token: 0x04000ED4 RID: 3796
		private List<CT_MergeCell> mergeCellField;

		// Token: 0x04000ED5 RID: 3797
		private uint countField;

		// Token: 0x04000ED6 RID: 3798
		private bool countFieldSpecified;
	}
}
