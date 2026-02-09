using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002F1 RID: 753
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_FFDDList
	{
		// Token: 0x0600205C RID: 8284 RVA: 0x000510D4 File Offset: 0x0004F2D4
		public CT_FFDDList()
		{
			this.listEntryField = new List<CT_String>();
			this.defaultField = new CT_DecimalNumber();
			this.resultField = new CT_DecimalNumber();
		}

		// Token: 0x17000BD8 RID: 3032
		// (get) Token: 0x0600205D RID: 8285 RVA: 0x000510FD File Offset: 0x0004F2FD
		// (set) Token: 0x0600205E RID: 8286 RVA: 0x00051105 File Offset: 0x0004F305
		[XmlElement(Order = 0)]
		public CT_DecimalNumber result
		{
			get
			{
				return this.resultField;
			}
			set
			{
				this.resultField = value;
			}
		}

		// Token: 0x17000BD9 RID: 3033
		// (get) Token: 0x0600205F RID: 8287 RVA: 0x0005110E File Offset: 0x0004F30E
		// (set) Token: 0x06002060 RID: 8288 RVA: 0x00051116 File Offset: 0x0004F316
		[XmlElement(Order = 1)]
		public CT_DecimalNumber @default
		{
			get
			{
				return this.defaultField;
			}
			set
			{
				this.defaultField = value;
			}
		}

		// Token: 0x17000BDA RID: 3034
		// (get) Token: 0x06002061 RID: 8289 RVA: 0x0005111F File Offset: 0x0004F31F
		// (set) Token: 0x06002062 RID: 8290 RVA: 0x00051127 File Offset: 0x0004F327
		[XmlElement("listEntry", Order = 2)]
		public List<CT_String> listEntry
		{
			get
			{
				return this.listEntryField;
			}
			set
			{
				this.listEntryField = value;
			}
		}

		// Token: 0x06002063 RID: 8291 RVA: 0x00051130 File Offset: 0x0004F330
		public static CT_FFDDList Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_FFDDList ct_FFDDList = new CT_FFDDList();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "result")
				{
					ct_FFDDList.resultField = CT_DecimalNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "default")
				{
					ct_FFDDList.defaultField = CT_DecimalNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "listEntry")
				{
					ct_FFDDList.listEntryField.Add(CT_String.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_FFDDList;
		}

		// Token: 0x06002064 RID: 8292 RVA: 0x000511F4 File Offset: 0x0004F3F4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}>", nodeName));
			if (this.defaultField != null)
			{
				this.defaultField.Write(sw, "w:default");
			}
			if (this.resultField != null)
			{
				this.resultField.Write(sw, "w:result");
			}
			foreach (CT_String ct_String in this.listEntry)
			{
				ct_String.Write(sw, "w:listEntry");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x0400118F RID: 4495
		private CT_DecimalNumber resultField;

		// Token: 0x04001190 RID: 4496
		private CT_DecimalNumber defaultField;

		// Token: 0x04001191 RID: 4497
		private List<CT_String> listEntryField;
	}
}
