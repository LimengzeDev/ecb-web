using System;
using System.IO;
using System.Xml;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002AF RID: 687
	public class SettingsDocument
	{
		// Token: 0x06001EC9 RID: 7881 RVA: 0x00048FF4 File Offset: 0x000471F4
		public SettingsDocument()
		{
			this.settings = new CT_Settings();
		}

		// Token: 0x06001ECA RID: 7882 RVA: 0x00049008 File Offset: 0x00047208
		public static SettingsDocument Parse(XmlDocument doc, XmlNamespaceManager NameSpaceManager)
		{
			CT_Settings ct_Settings = CT_Settings.Parse(doc.DocumentElement, NameSpaceManager);
			return new SettingsDocument(ct_Settings);
		}

		// Token: 0x06001ECB RID: 7883 RVA: 0x00049028 File Offset: 0x00047228
		public void Save(Stream stream)
		{
			using (StreamWriter streamWriter = new StreamWriter(stream))
			{
				this.settings.Write(streamWriter);
			}
		}

		// Token: 0x06001ECC RID: 7884 RVA: 0x00049064 File Offset: 0x00047264
		public SettingsDocument(CT_Settings settings)
		{
			this.settings = settings;
		}

		// Token: 0x17000B57 RID: 2903
		// (get) Token: 0x06001ECD RID: 7885 RVA: 0x00049073 File Offset: 0x00047273
		public CT_Settings Settings
		{
			get
			{
				return this.settings;
			}
		}

		// Token: 0x04000F9D RID: 3997
		private CT_Settings settings;
	}
}
