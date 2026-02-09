using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020005A1 RID: 1441
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_FileSharing
	{
		// Token: 0x060038E3 RID: 14563 RVA: 0x00089A3A File Offset: 0x00087C3A
		public CT_FileSharing()
		{
			this.readOnlyRecommendedField = false;
		}

		// Token: 0x060038E4 RID: 14564 RVA: 0x00089A4C File Offset: 0x00087C4C
		public static CT_FileSharing Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_FileSharing
			{
				readOnlyRecommended = XmlHelper.ReadBool(node.Attributes["readOnlyRecommended"]),
				userName = XmlHelper.ReadString(node.Attributes["userName"]),
				reservationPassword = XmlHelper.ReadBytes(node.Attributes["reservationPassword"])
			};
		}

		// Token: 0x060038E5 RID: 14565 RVA: 0x00089AB8 File Offset: 0x00087CB8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "readOnlyRecommended", this.readOnlyRecommended);
			XmlHelper.WriteAttribute(sw, "userName", this.userName);
			XmlHelper.WriteAttribute(sw, "reservationPassword", this.reservationPassword);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x17001513 RID: 5395
		// (get) Token: 0x060038E6 RID: 14566 RVA: 0x00089B25 File Offset: 0x00087D25
		// (set) Token: 0x060038E7 RID: 14567 RVA: 0x00089B2D File Offset: 0x00087D2D
		[DefaultValue(false)]
		[XmlAttribute]
		public bool readOnlyRecommended
		{
			get
			{
				return this.readOnlyRecommendedField;
			}
			set
			{
				this.readOnlyRecommendedField = value;
			}
		}

		// Token: 0x17001514 RID: 5396
		// (get) Token: 0x060038E8 RID: 14568 RVA: 0x00089B36 File Offset: 0x00087D36
		// (set) Token: 0x060038E9 RID: 14569 RVA: 0x00089B3E File Offset: 0x00087D3E
		[XmlAttribute]
		public string userName
		{
			get
			{
				return this.userNameField;
			}
			set
			{
				this.userNameField = value;
			}
		}

		// Token: 0x17001515 RID: 5397
		// (get) Token: 0x060038EA RID: 14570 RVA: 0x00089B47 File Offset: 0x00087D47
		// (set) Token: 0x060038EB RID: 14571 RVA: 0x00089B4F File Offset: 0x00087D4F
		[XmlAttribute]
		public byte[] reservationPassword
		{
			get
			{
				return this.reservationPasswordField;
			}
			set
			{
				this.reservationPasswordField = value;
			}
		}

		// Token: 0x040023DA RID: 9178
		private bool readOnlyRecommendedField;

		// Token: 0x040023DB RID: 9179
		private string userNameField;

		// Token: 0x040023DC RID: 9180
		private byte[] reservationPasswordField;
	}
}
