using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002B9 RID: 697
	[XmlInclude(typeof(CT_SectPrChange))]
	[XmlInclude(typeof(CT_TcPrChange))]
	[XmlInclude(typeof(CT_TblPrExChange))]
	[XmlInclude(typeof(CT_TrPrChange))]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlInclude(typeof(CT_RunTrackChange))]
	[XmlInclude(typeof(CT_RPrChange))]
	[XmlInclude(typeof(CT_ParaRPrChange))]
	[XmlInclude(typeof(CT_PPrChange))]
	[XmlInclude(typeof(CT_TblPrChange))]
	[XmlInclude(typeof(CT_TrackChangeNumbering))]
	[XmlInclude(typeof(CT_Comment))]
	[XmlInclude(typeof(CT_TrackChangeRange))]
	[XmlInclude(typeof(CT_CellMergeTrackChange))]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_TrackChange : CT_Markup
	{
		// Token: 0x17000B64 RID: 2916
		// (get) Token: 0x06001EFF RID: 7935 RVA: 0x0004986D File Offset: 0x00047A6D
		// (set) Token: 0x06001F00 RID: 7936 RVA: 0x00049875 File Offset: 0x00047A75
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string author
		{
			get
			{
				return this.authorField;
			}
			set
			{
				this.authorField = value;
			}
		}

		// Token: 0x17000B65 RID: 2917
		// (get) Token: 0x06001F01 RID: 7937 RVA: 0x0004987E File Offset: 0x00047A7E
		// (set) Token: 0x06001F02 RID: 7938 RVA: 0x00049886 File Offset: 0x00047A86
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string date
		{
			get
			{
				return this.dateField;
			}
			set
			{
				this.dateField = value;
			}
		}

		// Token: 0x17000B66 RID: 2918
		// (get) Token: 0x06001F03 RID: 7939 RVA: 0x0004988F File Offset: 0x00047A8F
		// (set) Token: 0x06001F04 RID: 7940 RVA: 0x00049897 File Offset: 0x00047A97
		[XmlIgnore]
		public bool dateSpecified
		{
			get
			{
				return this.dateFieldSpecified;
			}
			set
			{
				this.dateFieldSpecified = value;
			}
		}

		// Token: 0x06001F05 RID: 7941 RVA: 0x000498A0 File Offset: 0x00047AA0
		public new static CT_TrackChange Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_TrackChange
			{
				author = XmlHelper.ReadString(node.Attributes["w:author"]),
				date = XmlHelper.ReadString(node.Attributes["w:date"]),
				id = XmlHelper.ReadString(node.Attributes["w:id"])
			};
		}

		// Token: 0x06001F06 RID: 7942 RVA: 0x0004990C File Offset: 0x00047B0C
		internal new void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:author", this.author, true);
			XmlHelper.WriteAttribute(sw, "w:date", this.date);
			XmlHelper.WriteAttribute(sw, "w:id", base.id, true);
			sw.Write("/>");
		}

		// Token: 0x04000FAA RID: 4010
		private string authorField;

		// Token: 0x04000FAB RID: 4011
		private string dateField;

		// Token: 0x04000FAC RID: 4012
		private bool dateFieldSpecified;
	}
}
