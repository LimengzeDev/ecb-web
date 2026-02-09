using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003F5 RID: 1013
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_GeomGuide
	{
		// Token: 0x06002757 RID: 10071 RVA: 0x0006AAF4 File Offset: 0x00068CF4
		public static CT_GeomGuide Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_GeomGuide
			{
				name = XmlHelper.ReadString(node.Attributes["name"]),
				fmla = XmlHelper.ReadString(node.Attributes["fmla"])
			};
		}

		// Token: 0x06002758 RID: 10072 RVA: 0x0006AB43 File Offset: 0x00068D43
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "name", this.name);
			XmlHelper.WriteAttribute(sw, "fmla", this.fmla);
			sw.Write("/>");
		}

		// Token: 0x17000E21 RID: 3617
		// (get) Token: 0x06002759 RID: 10073 RVA: 0x0006AB83 File Offset: 0x00068D83
		// (set) Token: 0x0600275A RID: 10074 RVA: 0x0006AB8B File Offset: 0x00068D8B
		[XmlAttribute(DataType = "token")]
		public string name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x17000E22 RID: 3618
		// (get) Token: 0x0600275B RID: 10075 RVA: 0x0006AB94 File Offset: 0x00068D94
		// (set) Token: 0x0600275C RID: 10076 RVA: 0x0006AB9C File Offset: 0x00068D9C
		[XmlAttribute]
		public string fmla
		{
			get
			{
				return this.fmlaField;
			}
			set
			{
				this.fmlaField = value;
			}
		}

		// Token: 0x04001A10 RID: 6672
		private string nameField;

		// Token: 0x04001A11 RID: 6673
		private string fmlaField;
	}
}
