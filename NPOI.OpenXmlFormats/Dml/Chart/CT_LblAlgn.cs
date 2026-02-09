using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000BB RID: 187
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_LblAlgn
	{
		// Token: 0x060006E6 RID: 1766 RVA: 0x00010210 File Offset: 0x0000E410
		public static CT_LblAlgn Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_LblAlgn ct_LblAlgn = new CT_LblAlgn();
			if (node.Attributes["val"] != null)
			{
				ct_LblAlgn.val = (ST_LblAlgn)Enum.Parse(typeof(ST_LblAlgn), node.Attributes["val"].Value);
			}
			return ct_LblAlgn;
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x0001026C File Offset: 0x0000E46C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x060006E8 RID: 1768 RVA: 0x000102C1 File Offset: 0x0000E4C1
		// (set) Token: 0x060006E9 RID: 1769 RVA: 0x000102C9 File Offset: 0x0000E4C9
		[XmlAttribute]
		public ST_LblAlgn val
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

		// Token: 0x040003E5 RID: 997
		private ST_LblAlgn valField;
	}
}
