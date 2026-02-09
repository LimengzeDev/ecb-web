using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000ED RID: 237
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_Shape
	{
		// Token: 0x060008D9 RID: 2265 RVA: 0x000152E3 File Offset: 0x000134E3
		public CT_Shape()
		{
			this.valField = ST_Shape.box;
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x000152F4 File Offset: 0x000134F4
		public static CT_Shape Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Shape ct_Shape = new CT_Shape();
			if (node.Attributes["val"] != null)
			{
				ct_Shape.val = (ST_Shape)Enum.Parse(typeof(ST_Shape), node.Attributes["val"].Value);
			}
			return ct_Shape;
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x00015350 File Offset: 0x00013550
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x060008DC RID: 2268 RVA: 0x000153A5 File Offset: 0x000135A5
		// (set) Token: 0x060008DD RID: 2269 RVA: 0x000153AD File Offset: 0x000135AD
		[DefaultValue(ST_Shape.box)]
		[XmlAttribute]
		public ST_Shape val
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

		// Token: 0x040004D9 RID: 1241
		private ST_Shape valField;
	}
}
