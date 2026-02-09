using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000678 RID: 1656
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_VMerge
	{
		// Token: 0x060045EA RID: 17898 RVA: 0x000A95C3 File Offset: 0x000A77C3
		public CT_VMerge()
		{
			this.valField = ST_Merge.@continue;
		}

		// Token: 0x060045EB RID: 17899 RVA: 0x000A95D4 File Offset: 0x000A77D4
		public static CT_VMerge Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_VMerge ct_VMerge = new CT_VMerge();
			if (node.Attributes["w:val"] != null)
			{
				ct_VMerge.val = (ST_Merge)Enum.Parse(typeof(ST_Merge), node.Attributes["w:val"].Value);
			}
			return ct_VMerge;
		}

		// Token: 0x060045EC RID: 17900 RVA: 0x000A9630 File Offset: 0x000A7830
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			if (this.valField != ST_Merge.@continue)
			{
				XmlHelper.WriteAttribute(sw, "w:val", this.val.ToString());
			}
			sw.Write("/>");
		}

		// Token: 0x17001A81 RID: 6785
		// (get) Token: 0x060045ED RID: 17901 RVA: 0x000A967C File Offset: 0x000A787C
		// (set) Token: 0x060045EE RID: 17902 RVA: 0x000A9684 File Offset: 0x000A7884
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_Merge val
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

		// Token: 0x17001A82 RID: 6786
		// (get) Token: 0x060045EF RID: 17903 RVA: 0x000A968D File Offset: 0x000A788D
		// (set) Token: 0x060045F0 RID: 17904 RVA: 0x000A9695 File Offset: 0x000A7895
		[XmlIgnore]
		public bool valSpecified
		{
			get
			{
				return this.valFieldSpecified;
			}
			set
			{
				this.valFieldSpecified = value;
			}
		}

		// Token: 0x04002BF0 RID: 11248
		private ST_Merge valField;

		// Token: 0x04002BF1 RID: 11249
		private bool valFieldSpecified;
	}
}
