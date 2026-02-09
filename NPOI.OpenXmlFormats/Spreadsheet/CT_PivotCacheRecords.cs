using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000002 RID: 2
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot("pivotCacheRecords", Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = false)]
	public class CT_PivotCacheRecords
	{
		// Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000002D0
		public static CT_PivotCacheRecords Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PivotCacheRecords ct_PivotCacheRecords = new CT_PivotCacheRecords();
			if (node.Attributes["count"] != null)
			{
				ct_PivotCacheRecords.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_PivotCacheRecords.r = new List<object>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "extLst")
				{
					ct_PivotCacheRecords.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "n")
				{
					ct_PivotCacheRecords.r.Add(CT_Number.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "b")
				{
					ct_PivotCacheRecords.r.Add(CT_Boolean.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "d")
				{
					ct_PivotCacheRecords.r.Add(CT_DateTime.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "e")
				{
					ct_PivotCacheRecords.r.Add(CT_Error.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "m")
				{
					ct_PivotCacheRecords.r.Add(CT_Missing.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "s")
				{
					ct_PivotCacheRecords.r.Add(CT_String.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "x")
				{
					ct_PivotCacheRecords.r.Add(CT_Index.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_PivotCacheRecords;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000022B0 File Offset: 0x000004B0
		internal void Write(StreamWriter sw)
		{
			sw.Write("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
			sw.Write("<pivotCacheRecords xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" ");
			sw.Write("xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\" ");
			sw.Write("xmlns:s=\"http://schemas.openxmlformats.org/officeDocument/2006/sharedTypes\" ");
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			foreach (object obj in this.r)
			{
				if (obj is CT_Number)
				{
					((CT_Number)obj).Write(sw, "n");
				}
				else if (obj is CT_Boolean)
				{
					((CT_Boolean)obj).Write(sw, "b");
				}
				else if (obj is CT_DateTime)
				{
					((CT_DateTime)obj).Write(sw, "d");
				}
				else if (obj is CT_Error)
				{
					((CT_Error)obj).Write(sw, "e");
				}
				else if (obj is CT_Missing)
				{
					((CT_Missing)obj).Write(sw, "m");
				}
				else if (obj is CT_String)
				{
					((CT_String)obj).Write(sw, "s");
				}
				else if (obj is CT_Index)
				{
					((CT_Index)obj).Write(sw, "x");
				}
			}
			sw.Write(string.Format("</pivotCacheRecords>", new object[0]));
		}

		// Token: 0x06000003 RID: 3 RVA: 0x0000243C File Offset: 0x0000063C
		public void Save(Stream stream)
		{
			using (StreamWriter streamWriter = new StreamWriter(stream))
			{
				this.Write(streamWriter);
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002474 File Offset: 0x00000674
		public CT_PivotCacheRecords()
		{
			this.extLstField = new CT_ExtensionList();
			this.rField = new List<object>();
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000005 RID: 5 RVA: 0x00002492 File Offset: 0x00000692
		// (set) Token: 0x06000006 RID: 6 RVA: 0x0000249A File Offset: 0x0000069A
		[XmlArrayItem("x", typeof(CT_Index), IsNullable = false)]
		[XmlArray(Order = 0)]
		[XmlArrayItem("b", typeof(CT_Boolean), IsNullable = false)]
		[XmlArrayItem("d", typeof(CT_DateTime), IsNullable = false)]
		[XmlArrayItem("e", typeof(CT_Error), IsNullable = false)]
		[XmlArrayItem("m", typeof(CT_Missing), IsNullable = false)]
		[XmlArrayItem("n", typeof(CT_Number), IsNullable = false)]
		[XmlArrayItem("s", typeof(CT_String), IsNullable = false)]
		public List<object> r
		{
			get
			{
				return this.rField;
			}
			set
			{
				this.rField = value;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000007 RID: 7 RVA: 0x000024A3 File Offset: 0x000006A3
		// (set) Token: 0x06000008 RID: 8 RVA: 0x000024AB File Offset: 0x000006AB
		[XmlElement(Order = 1)]
		public CT_ExtensionList extLst
		{
			get
			{
				return this.extLstField;
			}
			set
			{
				this.extLstField = value;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000009 RID: 9 RVA: 0x000024B4 File Offset: 0x000006B4
		// (set) Token: 0x0600000A RID: 10 RVA: 0x000024BC File Offset: 0x000006BC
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

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000B RID: 11 RVA: 0x000024C5 File Offset: 0x000006C5
		// (set) Token: 0x0600000C RID: 12 RVA: 0x000024CD File Offset: 0x000006CD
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

		// Token: 0x04000001 RID: 1
		private List<object> rField;

		// Token: 0x04000002 RID: 2
		private CT_ExtensionList extLstField;

		// Token: 0x04000003 RID: 3
		private uint countField;

		// Token: 0x04000004 RID: 4
		private bool countFieldSpecified;
	}
}
