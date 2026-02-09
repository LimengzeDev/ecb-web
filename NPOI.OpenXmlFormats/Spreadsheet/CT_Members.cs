using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000248 RID: 584
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_Members
	{
		// Token: 0x06001820 RID: 6176 RVA: 0x0003A274 File Offset: 0x00038474
		public static CT_Members Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Members ct_Members = new CT_Members();
			if (node.Attributes["count"] != null)
			{
				ct_Members.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			if (node.Attributes["level"] != null)
			{
				ct_Members.level = XmlHelper.ReadUInt(node.Attributes["level"]);
			}
			ct_Members.member = new List<CT_Member>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "member")
				{
					ct_Members.member.Add(CT_Member.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Members;
		}

		// Token: 0x06001821 RID: 6177 RVA: 0x0003A35C File Offset: 0x0003855C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			XmlHelper.WriteAttribute(sw, "level", this.level);
			sw.Write(">");
			if (this.member != null)
			{
				foreach (CT_Member ct_Member in this.member)
				{
					ct_Member.Write(sw, "member");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001822 RID: 6178 RVA: 0x0003A40C File Offset: 0x0003860C
		public CT_Members()
		{
			this.memberField = new List<CT_Member>();
		}

		// Token: 0x17000934 RID: 2356
		// (get) Token: 0x06001823 RID: 6179 RVA: 0x0003A41F File Offset: 0x0003861F
		// (set) Token: 0x06001824 RID: 6180 RVA: 0x0003A427 File Offset: 0x00038627
		[XmlElement("member", Order = 0)]
		public List<CT_Member> member
		{
			get
			{
				return this.memberField;
			}
			set
			{
				this.memberField = value;
			}
		}

		// Token: 0x17000935 RID: 2357
		// (get) Token: 0x06001825 RID: 6181 RVA: 0x0003A430 File Offset: 0x00038630
		// (set) Token: 0x06001826 RID: 6182 RVA: 0x0003A438 File Offset: 0x00038638
		[XmlAttribute]
		public uint count
		{
			get
			{
				return this.countField;
			}
			set
			{
				this.countField = value;
			}
		}

		// Token: 0x17000936 RID: 2358
		// (get) Token: 0x06001827 RID: 6183 RVA: 0x0003A441 File Offset: 0x00038641
		// (set) Token: 0x06001828 RID: 6184 RVA: 0x0003A449 File Offset: 0x00038649
		[XmlIgnore]
		public bool countSpecified
		{
			get
			{
				return this.countFieldSpecified;
			}
			set
			{
				this.countFieldSpecified = value;
			}
		}

		// Token: 0x17000937 RID: 2359
		// (get) Token: 0x06001829 RID: 6185 RVA: 0x0003A452 File Offset: 0x00038652
		// (set) Token: 0x0600182A RID: 6186 RVA: 0x0003A45A File Offset: 0x0003865A
		[XmlAttribute]
		public uint level
		{
			get
			{
				return this.levelField;
			}
			set
			{
				this.levelField = value;
			}
		}

		// Token: 0x17000938 RID: 2360
		// (get) Token: 0x0600182B RID: 6187 RVA: 0x0003A463 File Offset: 0x00038663
		// (set) Token: 0x0600182C RID: 6188 RVA: 0x0003A46B File Offset: 0x0003866B
		[XmlIgnore]
		public bool levelSpecified
		{
			get
			{
				return this.levelFieldSpecified;
			}
			set
			{
				this.levelFieldSpecified = value;
			}
		}

		// Token: 0x04000CE5 RID: 3301
		private List<CT_Member> memberField;

		// Token: 0x04000CE6 RID: 3302
		private uint countField;

		// Token: 0x04000CE7 RID: 3303
		private bool countFieldSpecified;

		// Token: 0x04000CE8 RID: 3304
		private uint levelField;

		// Token: 0x04000CE9 RID: 3305
		private bool levelFieldSpecified;
	}
}
