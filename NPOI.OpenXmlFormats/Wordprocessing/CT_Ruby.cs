using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000393 RID: 915
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_Ruby
	{
		// Token: 0x060024CA RID: 9418 RVA: 0x00062860 File Offset: 0x00060A60
		public static CT_Ruby Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Ruby ct_Ruby = new CT_Ruby();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "rubyPr")
				{
					ct_Ruby.rubyPr = CT_RubyPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "rt")
				{
					ct_Ruby.rt = CT_RubyContent.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "rubyBase")
				{
					ct_Ruby.rubyBase = CT_RubyContent.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Ruby;
		}

		// Token: 0x060024CB RID: 9419 RVA: 0x00062920 File Offset: 0x00060B20
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (this.rubyPr != null)
			{
				this.rubyPr.Write(sw, "rubyPr");
			}
			if (this.rt != null)
			{
				this.rt.Write(sw, "rt");
			}
			if (this.rubyBase != null)
			{
				this.rubyBase.Write(sw, "rubyBase");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000D44 RID: 3396
		// (get) Token: 0x060024CC RID: 9420 RVA: 0x000629A5 File Offset: 0x00060BA5
		// (set) Token: 0x060024CD RID: 9421 RVA: 0x000629AD File Offset: 0x00060BAD
		[XmlElement(Order = 0)]
		public CT_RubyPr rubyPr
		{
			get
			{
				return this.rubyPrField;
			}
			set
			{
				this.rubyPrField = value;
			}
		}

		// Token: 0x17000D45 RID: 3397
		// (get) Token: 0x060024CE RID: 9422 RVA: 0x000629B6 File Offset: 0x00060BB6
		// (set) Token: 0x060024CF RID: 9423 RVA: 0x000629BE File Offset: 0x00060BBE
		[XmlElement(Order = 1)]
		public CT_RubyContent rt
		{
			get
			{
				return this.rtField;
			}
			set
			{
				this.rtField = value;
			}
		}

		// Token: 0x17000D46 RID: 3398
		// (get) Token: 0x060024D0 RID: 9424 RVA: 0x000629C7 File Offset: 0x00060BC7
		// (set) Token: 0x060024D1 RID: 9425 RVA: 0x000629CF File Offset: 0x00060BCF
		[XmlElement(Order = 2)]
		public CT_RubyContent rubyBase
		{
			get
			{
				return this.rubyBaseField;
			}
			set
			{
				this.rubyBaseField = value;
			}
		}

		// Token: 0x04001585 RID: 5509
		private CT_RubyPr rubyPrField;

		// Token: 0x04001586 RID: 5510
		private CT_RubyContent rtField;

		// Token: 0x04001587 RID: 5511
		private CT_RubyContent rubyBaseField;
	}
}
