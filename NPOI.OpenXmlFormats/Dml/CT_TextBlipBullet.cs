using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000149 RID: 329
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_TextBlipBullet
	{
		// Token: 0x06000CD2 RID: 3282 RVA: 0x0001C134 File Offset: 0x0001A334
		public static CT_TextBlipBullet Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TextBlipBullet ct_TextBlipBullet = new CT_TextBlipBullet();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "blip")
				{
					ct_TextBlipBullet.blip = CT_Blip.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_TextBlipBullet;
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x0001C1B4 File Offset: 0x0001A3B4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			sw.Write(">");
			if (this.blip != null)
			{
				this.blip.Write(sw, "blip");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x06000CD4 RID: 3284 RVA: 0x0001C207 File Offset: 0x0001A407
		public CT_TextBlipBullet()
		{
			this.blipField = new CT_Blip();
		}

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06000CD5 RID: 3285 RVA: 0x0001C21A File Offset: 0x0001A41A
		// (set) Token: 0x06000CD6 RID: 3286 RVA: 0x0001C222 File Offset: 0x0001A422
		[XmlElement(Order = 0)]
		public CT_Blip blip
		{
			get
			{
				return this.blipField;
			}
			set
			{
				this.blipField = value;
			}
		}

		// Token: 0x04000695 RID: 1685
		private CT_Blip blipField;
	}
}
