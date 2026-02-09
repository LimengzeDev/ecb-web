using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000E2 RID: 226
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_NumVal
	{
		// Token: 0x06000880 RID: 2176 RVA: 0x00014290 File Offset: 0x00012490
		public static CT_NumVal Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_NumVal ct_NumVal = new CT_NumVal();
			if (node.Attributes["idx"] != null)
			{
				ct_NumVal.idx = XmlHelper.ReadUInt(node.Attributes["idx"]);
			}
			ct_NumVal.formatCode = XmlHelper.ReadString(node.Attributes["formatCode"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "v")
				{
					ct_NumVal.v = xmlNode.InnerText;
				}
			}
			return ct_NumVal;
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x00014354 File Offset: 0x00012554
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "idx", this.idx, true);
			XmlHelper.WriteAttribute(sw, "formatCode", this.formatCode);
			sw.Write(">");
			if (this.v != null)
			{
				sw.Write(string.Format("<c:v>{0}</c:v>", this.v));
			}
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000882 RID: 2178 RVA: 0x000143D1 File Offset: 0x000125D1
		// (set) Token: 0x06000883 RID: 2179 RVA: 0x000143D9 File Offset: 0x000125D9
		[XmlElement(Order = 0)]
		public string v
		{
			get
			{
				return this.vField;
			}
			set
			{
				this.vField = value;
			}
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06000884 RID: 2180 RVA: 0x000143E2 File Offset: 0x000125E2
		// (set) Token: 0x06000885 RID: 2181 RVA: 0x000143EA File Offset: 0x000125EA
		[XmlAttribute]
		public uint idx
		{
			get
			{
				return this.idxField;
			}
			set
			{
				this.idxField = value;
			}
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06000886 RID: 2182 RVA: 0x000143F3 File Offset: 0x000125F3
		// (set) Token: 0x06000887 RID: 2183 RVA: 0x000143FB File Offset: 0x000125FB
		[XmlAttribute]
		public string formatCode
		{
			get
			{
				return this.formatCodeField;
			}
			set
			{
				this.formatCodeField = value;
			}
		}

		// Token: 0x040004B8 RID: 1208
		private string vField;

		// Token: 0x040004B9 RID: 1209
		private uint idxField;

		// Token: 0x040004BA RID: 1210
		private string formatCodeField;
	}
}
