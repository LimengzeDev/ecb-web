using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000E9 RID: 233
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_SecondPieSize
	{
		// Token: 0x060008CA RID: 2250 RVA: 0x000150B9 File Offset: 0x000132B9
		public CT_SecondPieSize()
		{
			this.valField = 75;
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x000150CC File Offset: 0x000132CC
		public static CT_SecondPieSize Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SecondPieSize ct_SecondPieSize = new CT_SecondPieSize();
			if (node.Attributes["val"] != null)
			{
				ct_SecondPieSize.val = XmlHelper.ReadUShort(node.Attributes["val"]);
			}
			return ct_SecondPieSize;
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x00015112 File Offset: 0x00013312
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", (int)this.val);
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x060008CD RID: 2253 RVA: 0x00015152 File Offset: 0x00013352
		// (set) Token: 0x060008CE RID: 2254 RVA: 0x0001515A File Offset: 0x0001335A
		[XmlAttribute]
		[DefaultValue(typeof(ushort), "75")]
		public ushort val
		{
			get
			{
				return this.valField;
			}
			set
			{
				this.valField = value;
			}
		}

		// Token: 0x040004D0 RID: 1232
		private ushort valField;
	}
}
