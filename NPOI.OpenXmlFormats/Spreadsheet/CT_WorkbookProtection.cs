using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200059E RID: 1438
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_WorkbookProtection
	{
		// Token: 0x060038AA RID: 14506 RVA: 0x000892B4 File Offset: 0x000874B4
		public static CT_WorkbookProtection Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_WorkbookProtection
			{
				workbookPassword = XmlHelper.ReadBytes(node.Attributes["workbookPassword"]),
				revisionsPassword = XmlHelper.ReadBytes(node.Attributes["revisionsPassword"]),
				lockStructure = XmlHelper.ReadBool(node.Attributes["lockStructure"]),
				lockWindows = XmlHelper.ReadBool(node.Attributes["lockWindows"]),
				lockRevision = XmlHelper.ReadBool(node.Attributes["lockRevision"])
			};
		}

		// Token: 0x060038AB RID: 14507 RVA: 0x00089354 File Offset: 0x00087554
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "workbookPassword", this.workbookPassword);
			XmlHelper.WriteAttribute(sw, "revisionsPassword", this.revisionsPassword);
			XmlHelper.WriteAttribute(sw, "lockStructure", this.lockStructure);
			XmlHelper.WriteAttribute(sw, "lockWindows", this.lockWindows);
			XmlHelper.WriteAttribute(sw, "lockRevision", this.lockRevision);
			sw.Write("/>");
		}

		// Token: 0x060038AC RID: 14508 RVA: 0x000893D2 File Offset: 0x000875D2
		public CT_WorkbookProtection()
		{
			this.lockStructureField = false;
			this.lockWindowsField = false;
			this.lockRevisionField = false;
		}

		// Token: 0x170014FA RID: 5370
		// (get) Token: 0x060038AD RID: 14509 RVA: 0x000893EF File Offset: 0x000875EF
		// (set) Token: 0x060038AE RID: 14510 RVA: 0x000893F7 File Offset: 0x000875F7
		[XmlAttribute]
		public byte[] workbookPassword
		{
			get
			{
				return this.workbookPasswordField;
			}
			set
			{
				this.workbookPasswordField = value;
			}
		}

		// Token: 0x170014FB RID: 5371
		// (get) Token: 0x060038AF RID: 14511 RVA: 0x00089400 File Offset: 0x00087600
		// (set) Token: 0x060038B0 RID: 14512 RVA: 0x00089408 File Offset: 0x00087608
		[XmlAttribute]
		public byte[] revisionsPassword
		{
			get
			{
				return this.revisionsPasswordField;
			}
			set
			{
				this.revisionsPasswordField = value;
			}
		}

		// Token: 0x170014FC RID: 5372
		// (get) Token: 0x060038B1 RID: 14513 RVA: 0x00089411 File Offset: 0x00087611
		// (set) Token: 0x060038B2 RID: 14514 RVA: 0x00089419 File Offset: 0x00087619
		[DefaultValue(false)]
		[XmlAttribute]
		public bool lockStructure
		{
			get
			{
				return this.lockStructureField;
			}
			set
			{
				this.lockStructureField = value;
			}
		}

		// Token: 0x170014FD RID: 5373
		// (get) Token: 0x060038B3 RID: 14515 RVA: 0x00089422 File Offset: 0x00087622
		// (set) Token: 0x060038B4 RID: 14516 RVA: 0x0008942A File Offset: 0x0008762A
		[DefaultValue(false)]
		[XmlAttribute]
		public bool lockWindows
		{
			get
			{
				return this.lockWindowsField;
			}
			set
			{
				this.lockWindowsField = value;
			}
		}

		// Token: 0x170014FE RID: 5374
		// (get) Token: 0x060038B5 RID: 14517 RVA: 0x00089433 File Offset: 0x00087633
		// (set) Token: 0x060038B6 RID: 14518 RVA: 0x0008943B File Offset: 0x0008763B
		[XmlAttribute]
		[DefaultValue(false)]
		public bool lockRevision
		{
			get
			{
				return this.lockRevisionField;
			}
			set
			{
				this.lockRevisionField = value;
			}
		}

		// Token: 0x040023BD RID: 9149
		private byte[] workbookPasswordField;

		// Token: 0x040023BE RID: 9150
		private byte[] revisionsPasswordField;

		// Token: 0x040023BF RID: 9151
		private bool lockStructureField;

		// Token: 0x040023C0 RID: 9152
		private bool lockWindowsField;

		// Token: 0x040023C1 RID: 9153
		private bool lockRevisionField;
	}
}
