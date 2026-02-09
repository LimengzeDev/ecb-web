using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using NPOI.OpenXml4Net.OPC;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.OpenXmlFormats.Spreadsheet.Document;
using NPOI.SS.UserModel;

namespace NPOI.XSSF.Model
{
	// Token: 0x02000019 RID: 25
	public class ExternalLinksTable : POIXMLDocumentPart
	{
		// Token: 0x0600011A RID: 282 RVA: 0x00007B09 File Offset: 0x00005D09
		public ExternalLinksTable()
		{
			this.link = new CT_ExternalLink();
			this.link.AddNewExternalBook();
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00007B27 File Offset: 0x00005D27
		internal ExternalLinksTable(PackagePart part, PackageRelationship rel) : base(part, rel)
		{
			this.ReadFrom(part.GetInputStream());
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00007B40 File Offset: 0x00005D40
		public void ReadFrom(Stream is1)
		{
			try
			{
				XmlDocument xmldoc = POIXMLDocumentPart.ConvertStreamToXml(is1);
				ExternalLinkDocument externalLinkDocument = ExternalLinkDocument.Parse(xmldoc, POIXMLDocumentPart.NamespaceManager);
				this.link = externalLinkDocument.ExternalLink;
			}
			catch (XmlException ex)
			{
				throw new IOException(ex.Message);
			}
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00007B8C File Offset: 0x00005D8C
		public void WriteTo(Stream out1)
		{
			new ExternalLinkDocument
			{
				ExternalLink = this.link
			}.Save(out1);
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00007BB4 File Offset: 0x00005DB4
		protected internal override void Commit()
		{
			PackagePart packagePart = base.GetPackagePart();
			Stream outputStream = packagePart.GetOutputStream();
			this.WriteTo(outputStream);
			outputStream.Close();
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600011F RID: 287 RVA: 0x00007BDC File Offset: 0x00005DDC
		public CT_ExternalLink CTExternalLink
		{
			get
			{
				return this.link;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000120 RID: 288 RVA: 0x00007BE4 File Offset: 0x00005DE4
		// (set) Token: 0x06000121 RID: 289 RVA: 0x00007C3C File Offset: 0x00005E3C
		public virtual string LinkedFileName
		{
			get
			{
				string id = this.link.externalBook.id;
				PackageRelationship relationship = base.GetPackagePart().GetRelationship(id);
				if (relationship != null && relationship.TargetMode == TargetMode.External)
				{
					return relationship.TargetUri.ToString();
				}
				return null;
			}
			set
			{
				string id = this.link.externalBook.id;
				if (!string.IsNullOrEmpty(id))
				{
					base.GetPackagePart().RemoveRelationship(id);
				}
				PackageRelationship packageRelationship = base.GetPackagePart().AddExternalRelationship(value, "http://schemas.openxmlformats.org/officeDocument/2006/relationships/externalLinkPath");
				this.link.externalBook.id = packageRelationship.Id;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000122 RID: 290 RVA: 0x00007C98 File Offset: 0x00005E98
		public List<string> SheetNames
		{
			get
			{
				CT_ExternalSheetName[] sheetName = this.link.externalBook.sheetNames.sheetName;
				List<string> list = new List<string>(sheetName.Length);
				foreach (CT_ExternalSheetName ct_ExternalSheetName in sheetName)
				{
					list.Add(ct_ExternalSheetName.val);
				}
				return list;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000123 RID: 291 RVA: 0x00007CEC File Offset: 0x00005EEC
		public List<IName> DefinedNames
		{
			get
			{
				CT_ExternalDefinedName[] definedName = this.link.externalBook.definedNames.definedName;
				List<IName> list = new List<IName>(definedName.Length);
				foreach (CT_ExternalDefinedName name in definedName)
				{
					list.Add(new ExternalLinksTable.ExternalName(name, this));
				}
				return list;
			}
		}

		// Token: 0x04000078 RID: 120
		private CT_ExternalLink link;

		// Token: 0x0200001A RID: 26
		protected internal class ExternalName : IName
		{
			// Token: 0x06000124 RID: 292 RVA: 0x00007D3F File Offset: 0x00005F3F
			protected internal ExternalName(CT_ExternalDefinedName name, ExternalLinksTable externalLinkTable)
			{
				this.name = name;
				this.externalLinkTable = externalLinkTable;
			}

			// Token: 0x17000042 RID: 66
			// (get) Token: 0x06000125 RID: 293 RVA: 0x00007D55 File Offset: 0x00005F55
			// (set) Token: 0x06000126 RID: 294 RVA: 0x00007D62 File Offset: 0x00005F62
			public string NameName
			{
				get
				{
					return this.name.name;
				}
				set
				{
					this.name.name = value;
				}
			}

			// Token: 0x17000043 RID: 67
			// (get) Token: 0x06000127 RID: 295 RVA: 0x00007D70 File Offset: 0x00005F70
			public string SheetName
			{
				get
				{
					int sheetIndex = this.SheetIndex;
					if (sheetIndex >= 0)
					{
						return this.externalLinkTable.SheetNames[sheetIndex];
					}
					return null;
				}
			}

			// Token: 0x17000044 RID: 68
			// (get) Token: 0x06000128 RID: 296 RVA: 0x00007D9B File Offset: 0x00005F9B
			// (set) Token: 0x06000129 RID: 297 RVA: 0x00007DB7 File Offset: 0x00005FB7
			public int SheetIndex
			{
				get
				{
					if (this.name.IsSetSheetId())
					{
						return (int)this.name.sheetId;
					}
					return -1;
				}
				set
				{
					this.name.sheetId = (uint)value;
				}
			}

			// Token: 0x17000045 RID: 69
			// (get) Token: 0x0600012A RID: 298 RVA: 0x00007DC5 File Offset: 0x00005FC5
			// (set) Token: 0x0600012B RID: 299 RVA: 0x00007DD8 File Offset: 0x00005FD8
			public string RefersToFormula
			{
				get
				{
					return this.name.refersTo.Substring(1);
				}
				set
				{
					this.name.refersTo = '=' + value;
				}
			}

			// Token: 0x17000046 RID: 70
			// (get) Token: 0x0600012C RID: 300 RVA: 0x00007DF2 File Offset: 0x00005FF2
			public bool IsFunctionName
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000047 RID: 71
			// (get) Token: 0x0600012D RID: 301 RVA: 0x00007DF5 File Offset: 0x00005FF5
			public bool IsDeleted
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000048 RID: 72
			// (get) Token: 0x0600012E RID: 302 RVA: 0x00007DF8 File Offset: 0x00005FF8
			// (set) Token: 0x0600012F RID: 303 RVA: 0x00007DFB File Offset: 0x00005FFB
			public string Comment
			{
				get
				{
					return null;
				}
				set
				{
					throw new InvalidOperationException("Not Supported");
				}
			}

			// Token: 0x06000130 RID: 304 RVA: 0x00007E07 File Offset: 0x00006007
			public void SetFunction(bool value)
			{
				throw new InvalidOperationException("Not Supported");
			}

			// Token: 0x04000079 RID: 121
			private ExternalLinksTable externalLinkTable;

			// Token: 0x0400007A RID: 122
			private CT_ExternalDefinedName name;
		}
	}
}
