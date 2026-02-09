using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200027A RID: 634
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", ElementName = "comment")]
	[Serializable]
	public class CT_Comment
	{
		// Token: 0x06001BD2 RID: 7122 RVA: 0x000429D0 File Offset: 0x00040BD0
		public static CT_Comment Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Comment ct_Comment = new CT_Comment();
			ct_Comment.@ref = XmlHelper.ReadString(node.Attributes["ref"]);
			if (node.Attributes["authorId"] != null)
			{
				ct_Comment.authorId = XmlHelper.ReadUInt(node.Attributes["authorId"]);
			}
			ct_Comment.guid = XmlHelper.ReadString(node.Attributes["guid"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "text")
				{
					ct_Comment.text = CT_Rst.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Comment;
		}

		// Token: 0x06001BD3 RID: 7123 RVA: 0x00042AB0 File Offset: 0x00040CB0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "ref", this.@ref);
			XmlHelper.WriteAttribute(sw, "authorId", this.authorId, true);
			XmlHelper.WriteAttribute(sw, "guid", this.guid);
			sw.Write(">");
			if (this.text != null)
			{
				this.text.Write(sw, "text");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x17000A63 RID: 2659
		// (get) Token: 0x06001BD4 RID: 7124 RVA: 0x00042B39 File Offset: 0x00040D39
		// (set) Token: 0x06001BD5 RID: 7125 RVA: 0x00042B41 File Offset: 0x00040D41
		[XmlElement("text")]
		public CT_Rst text
		{
			get
			{
				return this.textField;
			}
			set
			{
				this.textField = value;
			}
		}

		// Token: 0x17000A64 RID: 2660
		// (get) Token: 0x06001BD6 RID: 7126 RVA: 0x00042B4A File Offset: 0x00040D4A
		// (set) Token: 0x06001BD7 RID: 7127 RVA: 0x00042B52 File Offset: 0x00040D52
		[XmlAttribute("ref")]
		public string @ref
		{
			get
			{
				return this.refField;
			}
			set
			{
				this.refField = value;
			}
		}

		// Token: 0x17000A65 RID: 2661
		// (get) Token: 0x06001BD8 RID: 7128 RVA: 0x00042B5B File Offset: 0x00040D5B
		// (set) Token: 0x06001BD9 RID: 7129 RVA: 0x00042B63 File Offset: 0x00040D63
		[XmlAttribute("authorId")]
		public uint authorId
		{
			get
			{
				return this.authorIdField;
			}
			set
			{
				this.authorIdField = value;
			}
		}

		// Token: 0x17000A66 RID: 2662
		// (get) Token: 0x06001BDA RID: 7130 RVA: 0x00042B6C File Offset: 0x00040D6C
		// (set) Token: 0x06001BDB RID: 7131 RVA: 0x00042B74 File Offset: 0x00040D74
		[XmlAttribute("guid")]
		public string guid
		{
			get
			{
				return this.guidField;
			}
			set
			{
				this.guidField = value;
			}
		}

		// Token: 0x04000E82 RID: 3714
		private CT_Rst textField = new CT_Rst();

		// Token: 0x04000E83 RID: 3715
		private string refField = string.Empty;

		// Token: 0x04000E84 RID: 3716
		private uint authorIdField;

		// Token: 0x04000E85 RID: 3717
		private string guidField;
	}
}
