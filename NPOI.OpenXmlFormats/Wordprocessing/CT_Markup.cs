using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002B3 RID: 691
	[XmlInclude(typeof(CT_TrackChangeRange))]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlInclude(typeof(CT_ParaRPrChange))]
	[XmlInclude(typeof(CT_TblGridChange))]
	[XmlInclude(typeof(CT_MarkupRange))]
	[XmlInclude(typeof(CT_BookmarkRange))]
	[XmlInclude(typeof(CT_Bookmark))]
	[XmlInclude(typeof(CT_MoveBookmark))]
	[XmlInclude(typeof(CT_TrackChange))]
	[XmlInclude(typeof(CT_RunTrackChange))]
	[XmlInclude(typeof(CT_RPrChange))]
	[XmlInclude(typeof(CT_TcPrChange))]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlInclude(typeof(CT_SectPrChange))]
	[XmlInclude(typeof(CT_TblPrChange))]
	[XmlInclude(typeof(CT_TrPrChange))]
	[XmlInclude(typeof(CT_PPrChange))]
	[XmlInclude(typeof(CT_TblPrExChange))]
	[XmlInclude(typeof(CT_TrackChangeNumbering))]
	[XmlInclude(typeof(CT_Comment))]
	[XmlInclude(typeof(CT_CellMergeTrackChange))]
	[Serializable]
	public class CT_Markup
	{
		// Token: 0x06001EDD RID: 7901 RVA: 0x00049208 File Offset: 0x00047408
		public static CT_Markup Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_Markup
			{
				id = XmlHelper.ReadString(node.Attributes["w:id"])
			};
		}

		// Token: 0x06001EDE RID: 7902 RVA: 0x0004923C File Offset: 0x0004743C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:id", this.id);
			sw.Write("/>");
		}

		// Token: 0x17000B5B RID: 2907
		// (get) Token: 0x06001EDF RID: 7903 RVA: 0x0004926B File Offset: 0x0004746B
		// (set) Token: 0x06001EE0 RID: 7904 RVA: 0x00049273 File Offset: 0x00047473
		public string id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x04000FA1 RID: 4001
		private string idField;
	}
}
