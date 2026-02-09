using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000272 RID: 626
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_Fills
	{
		// Token: 0x06001AF3 RID: 6899 RVA: 0x0004056C File Offset: 0x0003E76C
		public static CT_Fills Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Fills ct_Fills = new CT_Fills();
			ct_Fills.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			ct_Fills.fill = new List<CT_Fill>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "fill")
				{
					ct_Fills.fill.Add(CT_Fill.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Fills;
		}

		// Token: 0x06001AF4 RID: 6900 RVA: 0x00040614 File Offset: 0x0003E814
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.fill != null)
			{
				foreach (CT_Fill ct_Fill in this.fill)
				{
					ct_Fill.Write(sw, "fill");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x17000A32 RID: 2610
		// (get) Token: 0x06001AF5 RID: 6901 RVA: 0x000406B4 File Offset: 0x0003E8B4
		// (set) Token: 0x06001AF6 RID: 6902 RVA: 0x000406BC File Offset: 0x0003E8BC
		[XmlElement]
		public List<CT_Fill> fill
		{
			get
			{
				return this.fillField;
			}
			set
			{
				this.fillField = value;
			}
		}

		// Token: 0x06001AF7 RID: 6903 RVA: 0x000406C5 File Offset: 0x0003E8C5
		public void SetFillArray(List<CT_Fill> array)
		{
			this.fillField = array;
		}

		// Token: 0x17000A33 RID: 2611
		// (get) Token: 0x06001AF8 RID: 6904 RVA: 0x000406CE File Offset: 0x0003E8CE
		// (set) Token: 0x06001AF9 RID: 6905 RVA: 0x000406D6 File Offset: 0x0003E8D6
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

		// Token: 0x17000A34 RID: 2612
		// (get) Token: 0x06001AFA RID: 6906 RVA: 0x000406DF File Offset: 0x0003E8DF
		// (set) Token: 0x06001AFB RID: 6907 RVA: 0x000406E7 File Offset: 0x0003E8E7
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

		// Token: 0x04000E51 RID: 3665
		private List<CT_Fill> fillField;

		// Token: 0x04000E52 RID: 3666
		private uint countField;

		// Token: 0x04000E53 RID: 3667
		private bool countFieldSpecified;
	}
}
