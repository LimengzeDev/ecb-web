using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000AD RID: 173
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_StrVal
	{
		// Token: 0x06000684 RID: 1668 RVA: 0x0000F33C File Offset: 0x0000D53C
		public static CT_StrVal Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_StrVal ct_StrVal = new CT_StrVal();
			ct_StrVal.idx = XmlHelper.ReadUInt(node.Attributes["idx"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "v")
				{
					ct_StrVal.v = xmlNode.InnerText;
				}
			}
			return ct_StrVal;
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x0000F3D4 File Offset: 0x0000D5D4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "idx", this.idx, true);
			sw.Write(">");
			if (this.v != null)
			{
				sw.Write(string.Format("<c:v>{0}</c:v>", this.v));
			}
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000686 RID: 1670 RVA: 0x0000F440 File Offset: 0x0000D640
		// (set) Token: 0x06000687 RID: 1671 RVA: 0x0000F448 File Offset: 0x0000D648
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

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000688 RID: 1672 RVA: 0x0000F451 File Offset: 0x0000D651
		// (set) Token: 0x06000689 RID: 1673 RVA: 0x0000F459 File Offset: 0x0000D659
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

		// Token: 0x040003B1 RID: 945
		private string vField;

		// Token: 0x040003B2 RID: 946
		private uint idxField;
	}
}
