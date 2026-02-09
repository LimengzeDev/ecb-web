using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200025F RID: 607
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_Borders
	{
		// Token: 0x060019A3 RID: 6563 RVA: 0x0003D794 File Offset: 0x0003B994
		public static CT_Borders Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Borders ct_Borders = new CT_Borders();
			ct_Borders.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			ct_Borders.border = new List<CT_Border>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "border")
				{
					ct_Borders.border.Add(CT_Border.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Borders;
		}

		// Token: 0x060019A4 RID: 6564 RVA: 0x0003D83C File Offset: 0x0003BA3C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count, true);
			sw.Write(">");
			if (this.border != null)
			{
				foreach (CT_Border ct_Border in this.border)
				{
					ct_Border.Write(sw, "border");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x060019A6 RID: 6566 RVA: 0x0003D8E8 File Offset: 0x0003BAE8
		public CT_Border AddNewBorder()
		{
			if (this.borderField == null)
			{
				this.borderField = new List<CT_Border>();
			}
			CT_Border ct_Border = new CT_Border();
			this.borderField.Add(ct_Border);
			return ct_Border;
		}

		// Token: 0x170009C9 RID: 2505
		// (get) Token: 0x060019A7 RID: 6567 RVA: 0x0003D91B File Offset: 0x0003BB1B
		// (set) Token: 0x060019A8 RID: 6568 RVA: 0x0003D923 File Offset: 0x0003BB23
		[XmlElement]
		public List<CT_Border> border
		{
			get
			{
				return this.borderField;
			}
			set
			{
				this.borderField = value;
			}
		}

		// Token: 0x060019A9 RID: 6569 RVA: 0x0003D92C File Offset: 0x0003BB2C
		public void SetBorderArray(List<CT_Border> array)
		{
			this.borderField = array;
		}

		// Token: 0x170009CA RID: 2506
		// (get) Token: 0x060019AA RID: 6570 RVA: 0x0003D935 File Offset: 0x0003BB35
		// (set) Token: 0x060019AB RID: 6571 RVA: 0x0003D93D File Offset: 0x0003BB3D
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

		// Token: 0x170009CB RID: 2507
		// (get) Token: 0x060019AC RID: 6572 RVA: 0x0003D946 File Offset: 0x0003BB46
		// (set) Token: 0x060019AD RID: 6573 RVA: 0x0003D94E File Offset: 0x0003BB4E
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

		// Token: 0x04000DE9 RID: 3561
		private List<CT_Border> borderField;

		// Token: 0x04000DEA RID: 3562
		private uint countField;

		// Token: 0x04000DEB RID: 3563
		private bool countFieldSpecified;
	}
}
