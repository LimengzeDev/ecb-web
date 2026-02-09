using System;
using NPOI.OpenXml4Net.OPC;

namespace NPOI
{
	// Token: 0x0200000A RID: 10
	public abstract class POIXMLTextExtractor : POITextExtractor
	{
		// Token: 0x06000079 RID: 121 RVA: 0x000034A8 File Offset: 0x000016A8
		public POIXMLTextExtractor(POIXMLDocument document) : base(null)
		{
			this._document = document;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x000034B8 File Offset: 0x000016B8
		public CoreProperties GetCoreProperties()
		{
			return this._document.GetProperties().CoreProperties;
		}

		// Token: 0x0600007B RID: 123 RVA: 0x000034CA File Offset: 0x000016CA
		public ExtendedProperties GetExtendedProperties()
		{
			return this._document.GetProperties().ExtendedProperties;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x000034DC File Offset: 0x000016DC
		public CustomProperties GetCustomProperties()
		{
			return this._document.GetProperties().CustomProperties;
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600007D RID: 125 RVA: 0x000034EE File Offset: 0x000016EE
		public POIXMLDocument Document
		{
			get
			{
				return this._document;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600007E RID: 126 RVA: 0x000034F6 File Offset: 0x000016F6
		public OPCPackage Package
		{
			get
			{
				return this._document.Package;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600007F RID: 127 RVA: 0x00003503 File Offset: 0x00001703
		public override POITextExtractor MetadataTextExtractor
		{
			get
			{
				return new POIXMLPropertiesTextExtractor(this._document);
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00003510 File Offset: 0x00001710
		public virtual void Close()
		{
			if (this._document != null)
			{
				OPCPackage package = this._document.Package;
				if (package != null)
				{
					package.Revert();
				}
			}
			base.Close();
		}

		// Token: 0x04000019 RID: 25
		private POIXMLDocument _document;
	}
}
