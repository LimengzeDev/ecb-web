using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000597 RID: 1431
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_FileVersion
	{
		// Token: 0x0600386A RID: 14442 RVA: 0x00088ACC File Offset: 0x00086CCC
		public static CT_FileVersion Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_FileVersion
			{
				appName = XmlHelper.ReadString(node.Attributes["appName"]),
				lastEdited = XmlHelper.ReadString(node.Attributes["lastEdited"]),
				lowestEdited = XmlHelper.ReadString(node.Attributes["lowestEdited"]),
				rupBuild = XmlHelper.ReadString(node.Attributes["rupBuild"]),
				codeName = XmlHelper.ReadString(node.Attributes["codeName"])
			};
		}

		// Token: 0x0600386B RID: 14443 RVA: 0x00088B6C File Offset: 0x00086D6C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "appName", this.appName);
			XmlHelper.WriteAttribute(sw, "lastEdited", this.lastEdited);
			XmlHelper.WriteAttribute(sw, "lowestEdited", this.lowestEdited);
			XmlHelper.WriteAttribute(sw, "rupBuild", this.rupBuild);
			XmlHelper.WriteAttribute(sw, "codeName", this.codeName);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x170014E0 RID: 5344
		// (get) Token: 0x0600386C RID: 14444 RVA: 0x00088BFB File Offset: 0x00086DFB
		// (set) Token: 0x0600386D RID: 14445 RVA: 0x00088C03 File Offset: 0x00086E03
		[XmlAttribute]
		public string appName
		{
			get
			{
				return this.appNameField;
			}
			set
			{
				this.appNameField = value;
			}
		}

		// Token: 0x170014E1 RID: 5345
		// (get) Token: 0x0600386E RID: 14446 RVA: 0x00088C0C File Offset: 0x00086E0C
		// (set) Token: 0x0600386F RID: 14447 RVA: 0x00088C14 File Offset: 0x00086E14
		[XmlAttribute]
		public string lastEdited
		{
			get
			{
				return this.lastEditedField;
			}
			set
			{
				this.lastEditedField = value;
			}
		}

		// Token: 0x170014E2 RID: 5346
		// (get) Token: 0x06003870 RID: 14448 RVA: 0x00088C1D File Offset: 0x00086E1D
		// (set) Token: 0x06003871 RID: 14449 RVA: 0x00088C25 File Offset: 0x00086E25
		[XmlAttribute]
		public string lowestEdited
		{
			get
			{
				return this.lowestEditedField;
			}
			set
			{
				this.lowestEditedField = value;
			}
		}

		// Token: 0x170014E3 RID: 5347
		// (get) Token: 0x06003872 RID: 14450 RVA: 0x00088C2E File Offset: 0x00086E2E
		// (set) Token: 0x06003873 RID: 14451 RVA: 0x00088C36 File Offset: 0x00086E36
		[XmlAttribute]
		public string rupBuild
		{
			get
			{
				return this.rupBuildField;
			}
			set
			{
				this.rupBuildField = value;
			}
		}

		// Token: 0x170014E4 RID: 5348
		// (get) Token: 0x06003874 RID: 14452 RVA: 0x00088C3F File Offset: 0x00086E3F
		// (set) Token: 0x06003875 RID: 14453 RVA: 0x00088C47 File Offset: 0x00086E47
		[XmlAttribute]
		public string codeName
		{
			get
			{
				return this.codeNameField;
			}
			set
			{
				this.codeNameField = value;
			}
		}

		// Token: 0x04002398 RID: 9112
		private string appNameField;

		// Token: 0x04002399 RID: 9113
		private string lastEditedField;

		// Token: 0x0400239A RID: 9114
		private string lowestEditedField;

		// Token: 0x0400239B RID: 9115
		private string rupBuildField;

		// Token: 0x0400239C RID: 9116
		private string codeNameField;
	}
}
