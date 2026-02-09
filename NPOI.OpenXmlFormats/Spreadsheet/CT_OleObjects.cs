using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000534 RID: 1332
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_OleObjects
	{
		// Token: 0x06003503 RID: 13571 RVA: 0x00084F1C File Offset: 0x0008311C
		public static CT_OleObjects Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_OleObjects ct_OleObjects = new CT_OleObjects();
			ct_OleObjects.oleObject = new List<CT_OleObject>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "oleObject")
				{
					ct_OleObjects.oleObject.Add(CT_OleObject.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_OleObjects;
		}

		// Token: 0x06003504 RID: 13572 RVA: 0x00084FAC File Offset: 0x000831AC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			sw.Write(">");
			if (this.oleObject != null)
			{
				foreach (CT_OleObject ct_OleObject in this.oleObject)
				{
					ct_OleObject.Write(sw, "oleObject");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x17001378 RID: 4984
		// (get) Token: 0x06003506 RID: 13574 RVA: 0x00085044 File Offset: 0x00083244
		// (set) Token: 0x06003507 RID: 13575 RVA: 0x0008504C File Offset: 0x0008324C
		public List<CT_OleObject> oleObject
		{
			get
			{
				return this.oleObjectField;
			}
			set
			{
				this.oleObjectField = value;
			}
		}

		// Token: 0x0400219F RID: 8607
		private List<CT_OleObject> oleObjectField;
	}
}
