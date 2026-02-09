using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000B1 RID: 177
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_TickLblPos
	{
		// Token: 0x06000697 RID: 1687 RVA: 0x0000F5E8 File Offset: 0x0000D7E8
		public CT_TickLblPos()
		{
			this.valField = ST_TickLblPos.nextTo;
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x0000F5F8 File Offset: 0x0000D7F8
		public static CT_TickLblPos Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TickLblPos ct_TickLblPos = new CT_TickLblPos();
			if (node.Attributes["val"] != null)
			{
				ct_TickLblPos.val = (ST_TickLblPos)Enum.Parse(typeof(ST_TickLblPos), node.Attributes["val"].Value);
			}
			return ct_TickLblPos;
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x0000F652 File Offset: 0x0000D852
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val.ToString());
			sw.Write("/>");
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x0600069A RID: 1690 RVA: 0x0000F68B File Offset: 0x0000D88B
		// (set) Token: 0x0600069B RID: 1691 RVA: 0x0000F693 File Offset: 0x0000D893
		[DefaultValue(ST_TickLblPos.nextTo)]
		[XmlAttribute]
		public ST_TickLblPos val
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

		// Token: 0x040003BB RID: 955
		private ST_TickLblPos valField;
	}
}
