using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200058F RID: 1423
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_UnderlineProperty
	{
		// Token: 0x0600384A RID: 14410 RVA: 0x00088714 File Offset: 0x00086914
		public CT_UnderlineProperty()
		{
			this.valField = new ST_UnderlineValues?(ST_UnderlineValues.single);
		}

		// Token: 0x0600384B RID: 14411 RVA: 0x00088734 File Offset: 0x00086934
		public static CT_UnderlineProperty Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_UnderlineProperty ct_UnderlineProperty = new CT_UnderlineProperty();
			if (node.Attributes["val"] != null)
			{
				ct_UnderlineProperty.val = (ST_UnderlineValues)Enum.Parse(typeof(ST_UnderlineValues), node.Attributes["val"].Value);
			}
			return ct_UnderlineProperty;
		}

		// Token: 0x0600384C RID: 14412 RVA: 0x0008878E File Offset: 0x0008698E
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val.ToString());
			sw.Write("/>");
		}

		// Token: 0x170014DB RID: 5339
		// (get) Token: 0x0600384D RID: 14413 RVA: 0x000887C7 File Offset: 0x000869C7
		// (set) Token: 0x0600384E RID: 14414 RVA: 0x000887E3 File Offset: 0x000869E3
		[DefaultValue(ST_UnderlineValues.single)]
		[XmlAttribute]
		public ST_UnderlineValues val
		{
			get
			{
				if (this.valField != null)
				{
					return this.valField.Value;
				}
				return ST_UnderlineValues.single;
			}
			set
			{
				this.valField = new ST_UnderlineValues?(value);
			}
		}

		// Token: 0x170014DC RID: 5340
		// (get) Token: 0x0600384F RID: 14415 RVA: 0x000887F1 File Offset: 0x000869F1
		[XmlIgnore]
		public bool valbSpecified
		{
			get
			{
				return this.valField != null;
			}
		}

		// Token: 0x04002388 RID: 9096
		private ST_UnderlineValues? valField = null;
	}
}
