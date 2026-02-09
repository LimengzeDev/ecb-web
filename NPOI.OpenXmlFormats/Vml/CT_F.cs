using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005AB RID: 1451
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_F
	{
		// Token: 0x17001553 RID: 5459
		// (get) Token: 0x0600397D RID: 14717 RVA: 0x0008AEA4 File Offset: 0x000890A4
		// (set) Token: 0x0600397E RID: 14718 RVA: 0x0008AEAC File Offset: 0x000890AC
		[XmlAttribute]
		public string eqn
		{
			get
			{
				return this.eqnField;
			}
			set
			{
				this.eqnField = value;
			}
		}

		// Token: 0x17001554 RID: 5460
		// (get) Token: 0x0600397F RID: 14719 RVA: 0x0008AEB5 File Offset: 0x000890B5
		[XmlIgnore]
		public bool eqnSpecified
		{
			get
			{
				return null != this.eqnField;
			}
		}

		// Token: 0x06003980 RID: 14720 RVA: 0x0008AEC4 File Offset: 0x000890C4
		public static CT_F Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_F
			{
				eqn = XmlHelper.ReadString(node.Attributes["eqn"])
			};
		}

		// Token: 0x06003981 RID: 14721 RVA: 0x0008AEF8 File Offset: 0x000890F8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<v:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "eqn", this.eqn);
			sw.Write("/>");
		}

		// Token: 0x0400242F RID: 9263
		private string eqnField;
	}
}
