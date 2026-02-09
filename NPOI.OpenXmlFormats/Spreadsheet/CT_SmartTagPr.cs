using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000296 RID: 662
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_SmartTagPr
	{
		// Token: 0x06001E3A RID: 7738 RVA: 0x0004802C File Offset: 0x0004622C
		public static CT_SmartTagPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SmartTagPr ct_SmartTagPr = new CT_SmartTagPr();
			ct_SmartTagPr.embed = XmlHelper.ReadBool(node.Attributes["embed"]);
			if (node.Attributes["show"] != null)
			{
				ct_SmartTagPr.show = (ST_SmartTagShow)Enum.Parse(typeof(ST_SmartTagShow), node.Attributes["show"].Value);
			}
			return ct_SmartTagPr;
		}

		// Token: 0x06001E3B RID: 7739 RVA: 0x000480A4 File Offset: 0x000462A4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "embed", this.embed);
			XmlHelper.WriteAttribute(sw, "show", this.show.ToString());
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001E3C RID: 7740 RVA: 0x0004810A File Offset: 0x0004630A
		public CT_SmartTagPr()
		{
			this.embedField = false;
			this.showField = ST_SmartTagShow.all;
		}

		// Token: 0x17000B30 RID: 2864
		// (get) Token: 0x06001E3D RID: 7741 RVA: 0x00048120 File Offset: 0x00046320
		// (set) Token: 0x06001E3E RID: 7742 RVA: 0x00048128 File Offset: 0x00046328
		[DefaultValue(false)]
		[XmlAttribute]
		public bool embed
		{
			get
			{
				return this.embedField;
			}
			set
			{
				this.embedField = value;
			}
		}

		// Token: 0x17000B31 RID: 2865
		// (get) Token: 0x06001E3F RID: 7743 RVA: 0x00048131 File Offset: 0x00046331
		// (set) Token: 0x06001E40 RID: 7744 RVA: 0x00048139 File Offset: 0x00046339
		[DefaultValue(ST_SmartTagShow.all)]
		[XmlAttribute]
		public ST_SmartTagShow show
		{
			get
			{
				return this.showField;
			}
			set
			{
				this.showField = value;
			}
		}

		// Token: 0x04000F65 RID: 3941
		private bool embedField;

		// Token: 0x04000F66 RID: 3942
		private ST_SmartTagShow showField;
	}
}
