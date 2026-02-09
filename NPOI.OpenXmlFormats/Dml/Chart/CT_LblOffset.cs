using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000B9 RID: 185
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_LblOffset
	{
		// Token: 0x060006DC RID: 1756 RVA: 0x000100C7 File Offset: 0x0000E2C7
		public CT_LblOffset()
		{
			this.valField = 100;
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x000100D8 File Offset: 0x0000E2D8
		public static CT_LblOffset Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_LblOffset ct_LblOffset = new CT_LblOffset();
			if (node.Attributes["val"] != null)
			{
				ct_LblOffset.val = XmlHelper.ReadUShort(node.Attributes["val"]);
			}
			return ct_LblOffset;
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x0001011E File Offset: 0x0000E31E
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", (int)this.val);
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x060006DF RID: 1759 RVA: 0x0001015E File Offset: 0x0000E35E
		// (set) Token: 0x060006E0 RID: 1760 RVA: 0x00010166 File Offset: 0x0000E366
		[DefaultValue(typeof(ushort), "100")]
		[XmlAttribute]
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

		// Token: 0x040003E3 RID: 995
		private ushort valField;
	}
}
