using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200030A RID: 778
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_NumPicBullet
	{
		// Token: 0x17000C1C RID: 3100
		// (get) Token: 0x0600210C RID: 8460 RVA: 0x0005267E File Offset: 0x0005087E
		// (set) Token: 0x0600210D RID: 8461 RVA: 0x00052686 File Offset: 0x00050886
		[XmlElement(Order = 0)]
		public CT_Picture pict
		{
			get
			{
				return this.pictField;
			}
			set
			{
				this.pictField = value;
			}
		}

		// Token: 0x17000C1D RID: 3101
		// (get) Token: 0x0600210E RID: 8462 RVA: 0x0005268F File Offset: 0x0005088F
		// (set) Token: 0x0600210F RID: 8463 RVA: 0x00052697 File Offset: 0x00050897
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string numPicBulletId
		{
			get
			{
				return this.numPicBulletIdField;
			}
			set
			{
				this.numPicBulletIdField = value;
			}
		}

		// Token: 0x06002110 RID: 8464 RVA: 0x000526A0 File Offset: 0x000508A0
		public static CT_NumPicBullet Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_NumPicBullet ct_NumPicBullet = new CT_NumPicBullet();
			ct_NumPicBullet.numPicBulletId = XmlHelper.ReadString(node.Attributes["w:numPicBulletId"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "pict")
				{
					ct_NumPicBullet.pict = CT_Picture.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_NumPicBullet;
		}

		// Token: 0x06002111 RID: 8465 RVA: 0x00052738 File Offset: 0x00050938
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:numPicBulletId", this.numPicBulletId);
			sw.Write(">");
			if (this.pict != null)
			{
				this.pict.Write(sw, "pict");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x04001211 RID: 4625
		private CT_Picture pictField;

		// Token: 0x04001212 RID: 4626
		private string numPicBulletIdField;
	}
}
