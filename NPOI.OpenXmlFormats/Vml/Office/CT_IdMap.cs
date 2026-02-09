using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005DE RID: 1502
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_IdMap
	{
		// Token: 0x170016F9 RID: 5881
		// (get) Token: 0x06003D06 RID: 15622 RVA: 0x0008F9F8 File Offset: 0x0008DBF8
		// (set) Token: 0x06003D07 RID: 15623 RVA: 0x0008FA00 File Offset: 0x0008DC00
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "urn:schemas-microsoft-com:vml")]
		public ST_Ext ext
		{
			get
			{
				return this.extField;
			}
			set
			{
				this.extField = value;
			}
		}

		// Token: 0x170016FA RID: 5882
		// (get) Token: 0x06003D08 RID: 15624 RVA: 0x0008FA09 File Offset: 0x0008DC09
		[XmlIgnore]
		public bool extSpecified
		{
			get
			{
				return ST_Ext.NONE != this.extField;
			}
		}

		// Token: 0x170016FB RID: 5883
		// (get) Token: 0x06003D09 RID: 15625 RVA: 0x0008FA17 File Offset: 0x0008DC17
		// (set) Token: 0x06003D0A RID: 15626 RVA: 0x0008FA1F File Offset: 0x0008DC1F
		[XmlAttribute]
		public string data
		{
			get
			{
				return this.dataField;
			}
			set
			{
				this.dataField = value;
			}
		}

		// Token: 0x170016FC RID: 5884
		// (get) Token: 0x06003D0B RID: 15627 RVA: 0x0008FA28 File Offset: 0x0008DC28
		[XmlIgnore]
		public bool dataSpecified
		{
			get
			{
				return null != this.dataField;
			}
		}

		// Token: 0x06003D0C RID: 15628 RVA: 0x0008FA38 File Offset: 0x0008DC38
		public static CT_IdMap Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_IdMap ct_IdMap = new CT_IdMap();
			if (node.Attributes["v:ext"] != null)
			{
				ct_IdMap.ext = (ST_Ext)Enum.Parse(typeof(ST_Ext), node.Attributes["v:ext"].Value);
			}
			ct_IdMap.data = XmlHelper.ReadString(node.Attributes["data"]);
			return ct_IdMap;
		}

		// Token: 0x06003D0D RID: 15629 RVA: 0x0008FAB0 File Offset: 0x0008DCB0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<o:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "v:ext", this.ext.ToString());
			XmlHelper.WriteAttribute(sw, "data", this.data);
			sw.Write("/>");
		}

		// Token: 0x0400268B RID: 9867
		private ST_Ext extField;

		// Token: 0x0400268C RID: 9868
		private string dataField;
	}
}
