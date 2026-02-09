using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000593 RID: 1427
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_BooleanProperty
	{
		// Token: 0x06003856 RID: 14422 RVA: 0x000888BC File Offset: 0x00086ABC
		public static CT_BooleanProperty Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_BooleanProperty ct_BooleanProperty = new CT_BooleanProperty();
			if (node.Attributes["val"] != null)
			{
				ct_BooleanProperty.val = XmlHelper.ReadBool(node.Attributes["val"]);
			}
			return ct_BooleanProperty;
		}

		// Token: 0x06003857 RID: 14423 RVA: 0x00088902 File Offset: 0x00086B02
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			if (!this.val)
			{
				XmlHelper.WriteAttribute(sw, "val", this.val);
			}
			sw.Write("/>");
		}

		// Token: 0x170014DE RID: 5342
		// (get) Token: 0x06003858 RID: 14424 RVA: 0x00088939 File Offset: 0x00086B39
		// (set) Token: 0x06003859 RID: 14425 RVA: 0x00088941 File Offset: 0x00086B41
		[XmlAttribute]
		[DefaultValue(true)]
		public bool val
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

		// Token: 0x04002394 RID: 9108
		private bool valField = true;
	}
}
