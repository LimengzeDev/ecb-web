using System;
using System.Globalization;
using System.IO;
using NPOI.OpenXml4Net.Exceptions;
using NPOI.SS.Util;

namespace NPOI.OpenXml4Net.OPC.Internal
{
	// Token: 0x02000017 RID: 23
	public class PackagePropertiesPart : PackagePart, PackageProperties
	{
		// Token: 0x060000BA RID: 186 RVA: 0x000043C0 File Offset: 0x000025C0
		public PackagePropertiesPart(OPCPackage pack, PackagePartName partName) : base(pack, partName, ContentTypes.CORE_PROPERTIES_PART)
		{
		}

		// Token: 0x060000BB RID: 187 RVA: 0x000043F3 File Offset: 0x000025F3
		public string GetCategoryProperty()
		{
			return this.category;
		}

		// Token: 0x060000BC RID: 188 RVA: 0x000043FB File Offset: 0x000025FB
		public string GetContentStatusProperty()
		{
			return this.contentStatus;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00004403 File Offset: 0x00002603
		public string GetContentTypeProperty()
		{
			return this.contentType;
		}

		// Token: 0x060000BE RID: 190 RVA: 0x0000440B File Offset: 0x0000260B
		public DateTime? GetCreatedProperty()
		{
			return this.created;
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00004413 File Offset: 0x00002613
		public string GetCreatedPropertyString()
		{
			return this.GetDateValue(this.created);
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00004421 File Offset: 0x00002621
		public string GetCreatorProperty()
		{
			return this.creator;
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00004429 File Offset: 0x00002629
		public string GetDescriptionProperty()
		{
			return this.description;
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00004431 File Offset: 0x00002631
		public string GetIdentifierProperty()
		{
			return this.identifier;
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00004439 File Offset: 0x00002639
		public string GetKeywordsProperty()
		{
			return this.keywords;
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00004441 File Offset: 0x00002641
		public string GetLanguageProperty()
		{
			return this.language;
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00004449 File Offset: 0x00002649
		public string GetLastModifiedByProperty()
		{
			return this.lastModifiedBy;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00004451 File Offset: 0x00002651
		public DateTime? GetLastPrintedProperty()
		{
			return this.lastPrinted;
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00004459 File Offset: 0x00002659
		public string GetLastPrintedPropertyString()
		{
			return this.GetDateValue(this.lastPrinted);
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00004467 File Offset: 0x00002667
		public DateTime? GetModifiedProperty()
		{
			return this.modified;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00004470 File Offset: 0x00002670
		public string GetModifiedPropertyString()
		{
			DateTime value = this.modified.Value;
			return this.GetDateValue(this.modified);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00004495 File Offset: 0x00002695
		public string GetRevisionProperty()
		{
			return this.revision;
		}

		// Token: 0x060000CB RID: 203 RVA: 0x0000449D File Offset: 0x0000269D
		public string GetSubjectProperty()
		{
			return this.subject;
		}

		// Token: 0x060000CC RID: 204 RVA: 0x000044A5 File Offset: 0x000026A5
		public string GetTitleProperty()
		{
			return this.title;
		}

		// Token: 0x060000CD RID: 205 RVA: 0x000044AD File Offset: 0x000026AD
		public string GetVersionProperty()
		{
			return this.version;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x000044B5 File Offset: 0x000026B5
		public void SetCategoryProperty(string category)
		{
			this.category = this.SetStringValue(category);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x000044C4 File Offset: 0x000026C4
		public void SetContentStatusProperty(string contentStatus)
		{
			this.contentStatus = this.SetStringValue(contentStatus);
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x000044D3 File Offset: 0x000026D3
		public void SetContentTypeProperty(string contentType)
		{
			this.contentType = this.SetStringValue(contentType);
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x000044E4 File Offset: 0x000026E4
		public void SetCreatedProperty(string created)
		{
			try
			{
				this.created = this.SetDateValue(created);
			}
			catch (InvalidFormatException ex)
			{
				new ArgumentException("created  : " + ex.Message);
			}
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x0000452C File Offset: 0x0000272C
		public void SetCreatedProperty(DateTime? created)
		{
			if (created != null)
			{
				this.created = created;
			}
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x0000453E File Offset: 0x0000273E
		public void SetCreatorProperty(string creator)
		{
			this.creator = this.SetStringValue(creator);
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x0000454D File Offset: 0x0000274D
		public void SetDescriptionProperty(string description)
		{
			this.description = this.SetStringValue(description);
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x0000455C File Offset: 0x0000275C
		public void SetIdentifierProperty(string identifier)
		{
			this.identifier = this.SetStringValue(identifier);
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x0000456B File Offset: 0x0000276B
		public void SetKeywordsProperty(string keywords)
		{
			this.keywords = this.SetStringValue(keywords);
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x0000457A File Offset: 0x0000277A
		public void SetLanguageProperty(string language)
		{
			this.language = this.SetStringValue(language);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00004589 File Offset: 0x00002789
		public void SetLastModifiedByProperty(string lastModifiedBy)
		{
			this.lastModifiedBy = this.SetStringValue(lastModifiedBy);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00004598 File Offset: 0x00002798
		public void SetLastPrintedProperty(string lastPrinted)
		{
			try
			{
				this.lastPrinted = this.SetDateValue(lastPrinted);
			}
			catch (InvalidFormatException ex)
			{
				new ArgumentException("lastPrinted  : " + ex.Message);
			}
		}

		// Token: 0x060000DA RID: 218 RVA: 0x000045E0 File Offset: 0x000027E0
		public void SetLastPrintedProperty(DateTime? lastPrinted)
		{
			if (lastPrinted != null)
			{
				this.lastPrinted = lastPrinted;
			}
		}

		// Token: 0x060000DB RID: 219 RVA: 0x000045F4 File Offset: 0x000027F4
		public void SetModifiedProperty(string modified)
		{
			try
			{
				this.modified = this.SetDateValue(modified);
			}
			catch (InvalidFormatException ex)
			{
				new ArgumentException("modified  : " + ex.Message);
			}
		}

		// Token: 0x060000DC RID: 220 RVA: 0x0000463C File Offset: 0x0000283C
		public void SetModifiedProperty(DateTime? modified)
		{
			if (modified != null)
			{
				this.modified = modified;
			}
		}

		// Token: 0x060000DD RID: 221 RVA: 0x0000464E File Offset: 0x0000284E
		public void SetRevisionProperty(string revision)
		{
			this.revision = this.SetStringValue(revision);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x0000465D File Offset: 0x0000285D
		public void SetSubjectProperty(string subject)
		{
			this.subject = this.SetStringValue(subject);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x0000466C File Offset: 0x0000286C
		public void SetTitleProperty(string title)
		{
			this.title = this.SetStringValue(title);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x0000467B File Offset: 0x0000287B
		public void SetVersionProperty(string version)
		{
			this.version = this.SetStringValue(version);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x0000468A File Offset: 0x0000288A
		private string SetStringValue(string s)
		{
			if (s == null || s.Equals(""))
			{
				return null;
			}
			return s;
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x000046A0 File Offset: 0x000028A0
		private DateTime? SetDateValue(string s)
		{
			if (s == null || s.Equals(""))
			{
				return null;
			}
			SimpleDateFormat simpleDateFormat = new SimpleDateFormat("yyyy-MM-dd'T'HH:mm:ss'Z'");
			DateTime value = (DateTime)simpleDateFormat.ParseObject(s, 0);
			return new DateTime?(value);
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x000046E8 File Offset: 0x000028E8
		private string GetDateValue(DateTime? d)
		{
			if (d == null || d.Equals(""))
			{
				return "";
			}
			SimpleDateFormat simpleDateFormat = new SimpleDateFormat("yyyy-MM-dd'T'HH:mm:ss'Z'");
			return simpleDateFormat.Format(d.Value, CultureInfo.CurrentCulture);
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x0000473A File Offset: 0x0000293A
		protected override Stream GetInputStreamImpl()
		{
			throw new InvalidOperationException("Operation not authorized");
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00004746 File Offset: 0x00002946
		protected override Stream GetOutputStreamImpl()
		{
			throw new InvalidOperationException("Operation not authorized");
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00004752 File Offset: 0x00002952
		public override bool Save(Stream zos)
		{
			throw new InvalidOperationException("Operation not authorized");
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0000475E File Offset: 0x0000295E
		public override bool Load(Stream ios)
		{
			throw new InvalidOperationException("Operation not authorized");
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x0000476A File Offset: 0x0000296A
		public override void Close()
		{
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x0000476C File Offset: 0x0000296C
		public override void Flush()
		{
		}

		// Token: 0x04000057 RID: 87
		private static string NAMESPACE_DC = "http://purl.org/dc/elements/1.1/";

		// Token: 0x04000058 RID: 88
		public static string NAMESPACE_DC_URI = "http://purl.org/dc/elements/1.1/";

		// Token: 0x04000059 RID: 89
		public static string NAMESPACE_CP_URI = "http://schemas.openxmlformats.org/package/2006/metadata/core-properties";

		// Token: 0x0400005A RID: 90
		public static string NAMESPACE_DCTERMS_URI = "http://purl.org/dc/terms/";

		// Token: 0x0400005B RID: 91
		public static string NAMESPACE_XSI_URI = "http://www.w3.org/2001/XMLSchema-instance";

		// Token: 0x0400005C RID: 92
		protected string category;

		// Token: 0x0400005D RID: 93
		protected string contentStatus;

		// Token: 0x0400005E RID: 94
		protected string contentType;

		// Token: 0x0400005F RID: 95
		protected DateTime? created = null;

		// Token: 0x04000060 RID: 96
		protected string creator;

		// Token: 0x04000061 RID: 97
		protected string description;

		// Token: 0x04000062 RID: 98
		protected string identifier;

		// Token: 0x04000063 RID: 99
		protected string keywords;

		// Token: 0x04000064 RID: 100
		protected string language;

		// Token: 0x04000065 RID: 101
		protected string lastModifiedBy;

		// Token: 0x04000066 RID: 102
		protected DateTime? lastPrinted = null;

		// Token: 0x04000067 RID: 103
		protected DateTime? modified = null;

		// Token: 0x04000068 RID: 104
		protected string revision;

		// Token: 0x04000069 RID: 105
		protected string subject;

		// Token: 0x0400006A RID: 106
		protected string title;

		// Token: 0x0400006B RID: 107
		protected string version;
	}
}
