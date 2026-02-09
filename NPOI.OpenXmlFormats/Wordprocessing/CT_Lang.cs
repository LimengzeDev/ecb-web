using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002A9 RID: 681
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Lang
	{
		// Token: 0x06001EAB RID: 7851 RVA: 0x00048D1C File Offset: 0x00046F1C
		public static CT_Lang Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_Lang
			{
				val = XmlHelper.ReadString(node.Attributes["w:val"])
			};
		}

		// Token: 0x06001EAC RID: 7852 RVA: 0x00048D50 File Offset: 0x00046F50
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val);
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000B51 RID: 2897
		// (get) Token: 0x06001EAD RID: 7853 RVA: 0x00048D90 File Offset: 0x00046F90
		// (set) Token: 0x06001EAE RID: 7854 RVA: 0x00048D98 File Offset: 0x00046F98
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string val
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

		// Token: 0x04000F97 RID: 3991
		private string valField;
	}
}
