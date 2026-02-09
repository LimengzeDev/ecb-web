using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004F8 RID: 1272
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_PageBreak
	{
		// Token: 0x06003273 RID: 12915 RVA: 0x0007ED4F File Offset: 0x0007CF4F
		public CT_PageBreak()
		{
			this.brkField = new List<CT_Break>();
			this.countField = 0U;
			this.manualBreakCountField = 0U;
		}

		// Token: 0x06003274 RID: 12916 RVA: 0x0007ED70 File Offset: 0x0007CF70
		public int sizeOfBrkArray()
		{
			return this.brkField.Count;
		}

		// Token: 0x06003275 RID: 12917 RVA: 0x0007ED80 File Offset: 0x0007CF80
		public CT_Break AddNewBrk()
		{
			CT_Break ct_Break = new CT_Break();
			this.brkField.Add(ct_Break);
			return ct_Break;
		}

		// Token: 0x06003276 RID: 12918 RVA: 0x0007EDA0 File Offset: 0x0007CFA0
		public void RemoveBrk(int index)
		{
			this.brkField.RemoveAt(index);
		}

		// Token: 0x17001279 RID: 4729
		// (get) Token: 0x06003277 RID: 12919 RVA: 0x0007EDAE File Offset: 0x0007CFAE
		// (set) Token: 0x06003278 RID: 12920 RVA: 0x0007EDB6 File Offset: 0x0007CFB6
		public List<CT_Break> brk
		{
			get
			{
				return this.brkField;
			}
			set
			{
				this.brkField = value;
			}
		}

		// Token: 0x1700127A RID: 4730
		// (get) Token: 0x06003279 RID: 12921 RVA: 0x0007EDBF File Offset: 0x0007CFBF
		// (set) Token: 0x0600327A RID: 12922 RVA: 0x0007EDC7 File Offset: 0x0007CFC7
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

		// Token: 0x1700127B RID: 4731
		// (get) Token: 0x0600327B RID: 12923 RVA: 0x0007EDD0 File Offset: 0x0007CFD0
		// (set) Token: 0x0600327C RID: 12924 RVA: 0x0007EDD8 File Offset: 0x0007CFD8
		[DefaultValue(typeof(uint), "0")]
		public uint manualBreakCount
		{
			get
			{
				return this.manualBreakCountField;
			}
			set
			{
				this.manualBreakCountField = value;
			}
		}

		// Token: 0x0600327D RID: 12925 RVA: 0x0007EDE4 File Offset: 0x0007CFE4
		public static CT_PageBreak Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PageBreak ct_PageBreak = new CT_PageBreak();
			ct_PageBreak.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			ct_PageBreak.manualBreakCount = XmlHelper.ReadUInt(node.Attributes["manualBreakCount"]);
			ct_PageBreak.brk = new List<CT_Break>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "brk")
				{
					ct_PageBreak.brk.Add(CT_Break.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_PageBreak;
		}

		// Token: 0x0600327E RID: 12926 RVA: 0x0007EEA8 File Offset: 0x0007D0A8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			XmlHelper.WriteAttribute(sw, "manualBreakCount", this.manualBreakCount);
			sw.Write(">");
			if (this.brk != null)
			{
				foreach (CT_Break ct_Break in this.brk)
				{
					ct_Break.Write(sw, "brk");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x0400202D RID: 8237
		private List<CT_Break> brkField;

		// Token: 0x0400202E RID: 8238
		private uint countField;

		// Token: 0x0400202F RID: 8239
		private uint manualBreakCountField;
	}
}
