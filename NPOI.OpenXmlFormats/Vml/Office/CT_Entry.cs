using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005E0 RID: 1504
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_Entry
	{
		// Token: 0x17001700 RID: 5888
		// (get) Token: 0x06003D17 RID: 15639 RVA: 0x0008FCC0 File Offset: 0x0008DEC0
		// (set) Token: 0x06003D18 RID: 15640 RVA: 0x0008FCCD File Offset: 0x0008DECD
		[XmlAttribute]
		public int @new
		{
			get
			{
				return this.newField.Value;
			}
			set
			{
				this.newField = new int?(value);
			}
		}

		// Token: 0x17001701 RID: 5889
		// (get) Token: 0x06003D19 RID: 15641 RVA: 0x0008FCDB File Offset: 0x0008DEDB
		[XmlIgnore]
		public bool newSpecified
		{
			get
			{
				return this.newField != null;
			}
		}

		// Token: 0x17001702 RID: 5890
		// (get) Token: 0x06003D1A RID: 15642 RVA: 0x0008FCE8 File Offset: 0x0008DEE8
		// (set) Token: 0x06003D1B RID: 15643 RVA: 0x0008FCF5 File Offset: 0x0008DEF5
		[XmlAttribute]
		public int old
		{
			get
			{
				return this.oldField.Value;
			}
			set
			{
				this.oldField = new int?(value);
			}
		}

		// Token: 0x17001703 RID: 5891
		// (get) Token: 0x06003D1C RID: 15644 RVA: 0x0008FD03 File Offset: 0x0008DF03
		[XmlIgnore]
		public bool oldSpecified
		{
			get
			{
				return this.oldField != null;
			}
		}

		// Token: 0x06003D1D RID: 15645 RVA: 0x0008FD10 File Offset: 0x0008DF10
		public static CT_Entry Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Entry ct_Entry = new CT_Entry();
			if (node.Attributes["new"] != null)
			{
				ct_Entry.@new = XmlHelper.ReadInt(node.Attributes["new"]);
			}
			if (node.Attributes["old"] != null)
			{
				ct_Entry.old = XmlHelper.ReadInt(node.Attributes["old"]);
			}
			return ct_Entry;
		}

		// Token: 0x06003D1E RID: 15646 RVA: 0x0008FD84 File Offset: 0x0008DF84
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<o:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "new", this.@new);
			XmlHelper.WriteAttribute(sw, "old", this.old);
			sw.Write(">");
			sw.Write(string.Format("</o:{0}>", nodeName));
		}

		// Token: 0x0400268F RID: 9871
		private int? newField = null;

		// Token: 0x04002690 RID: 9872
		private int? oldField = null;
	}
}
