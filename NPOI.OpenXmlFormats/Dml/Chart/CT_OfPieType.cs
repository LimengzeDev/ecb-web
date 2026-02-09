using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x0200002B RID: 43
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_OfPieType
	{
		// Token: 0x060001C4 RID: 452 RVA: 0x000069FE File Offset: 0x00004BFE
		public CT_OfPieType()
		{
			this.valField = ST_OfPieType.pie;
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00006A10 File Offset: 0x00004C10
		public static CT_OfPieType Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_OfPieType ct_OfPieType = new CT_OfPieType();
			if (node.Attributes["val"] != null)
			{
				ct_OfPieType.val = (ST_OfPieType)Enum.Parse(typeof(ST_OfPieType), node.Attributes["val"].Value);
			}
			return ct_OfPieType;
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x00006A6C File Offset: 0x00004C6C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x00006AC1 File Offset: 0x00004CC1
		// (set) Token: 0x060001C8 RID: 456 RVA: 0x00006AC9 File Offset: 0x00004CC9
		[DefaultValue(ST_OfPieType.pie)]
		[XmlAttribute]
		public ST_OfPieType val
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

		// Token: 0x040000C7 RID: 199
		private ST_OfPieType valField;
	}
}
