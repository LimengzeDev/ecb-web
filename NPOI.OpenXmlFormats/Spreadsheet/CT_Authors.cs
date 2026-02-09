using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000261 RID: 609
	[Serializable]
	public class CT_Authors
	{
		// Token: 0x060019B8 RID: 6584 RVA: 0x0003D9D1 File Offset: 0x0003BBD1
		public int SizeOfAuthorArray()
		{
			if (this.authorField != null)
			{
				return this.authorField.Count;
			}
			return 0;
		}

		// Token: 0x060019B9 RID: 6585 RVA: 0x0003D9E8 File Offset: 0x0003BBE8
		public string GetAuthorArray(int index)
		{
			if (this.authorField != null)
			{
				return this.authorField[index];
			}
			return null;
		}

		// Token: 0x060019BA RID: 6586 RVA: 0x0003DA00 File Offset: 0x0003BC00
		public void Insert(int index, string author)
		{
			if (this.authorField == null)
			{
				this.authorField = new List<string>();
			}
			this.authorField.Insert(index, author);
		}

		// Token: 0x060019BB RID: 6587 RVA: 0x0003DA22 File Offset: 0x0003BC22
		public void AddAuthor(string name)
		{
			if (this.authorField == null)
			{
				this.authorField = new List<string>();
			}
			this.authorField.Add(name);
		}

		// Token: 0x170009CF RID: 2511
		// (get) Token: 0x060019BC RID: 6588 RVA: 0x0003DA43 File Offset: 0x0003BC43
		// (set) Token: 0x060019BD RID: 6589 RVA: 0x0003DA4B File Offset: 0x0003BC4B
		[XmlElement("author")]
		public List<string> author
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

		// Token: 0x060019BE RID: 6590 RVA: 0x0003DA54 File Offset: 0x0003BC54
		public static CT_Authors Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Authors ct_Authors = new CT_Authors();
			ct_Authors.author = new List<string>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "author")
				{
					ct_Authors.author.Add(xmlNode.InnerText);
				}
			}
			return ct_Authors;
		}

		// Token: 0x060019BF RID: 6591 RVA: 0x0003DAE0 File Offset: 0x0003BCE0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}>", nodeName));
			if (this.author != null)
			{
				foreach (string xml in this.author)
				{
					sw.Write(string.Format("<author>{0}</author>", XmlHelper.EncodeXml(xml)));
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04000DEE RID: 3566
		private List<string> authorField;
	}
}
