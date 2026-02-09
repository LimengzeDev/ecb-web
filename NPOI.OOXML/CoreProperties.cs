using System;
using NPOI.OpenXml4Net.OPC.Internal;

namespace NPOI
{
	// Token: 0x02000006 RID: 6
	public class CoreProperties
	{
		// Token: 0x06000035 RID: 53 RVA: 0x00002B7A File Offset: 0x00000D7A
		internal CoreProperties(PackagePropertiesPart part)
		{
			this.part = part;
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000036 RID: 54 RVA: 0x00002B89 File Offset: 0x00000D89
		// (set) Token: 0x06000037 RID: 55 RVA: 0x00002B96 File Offset: 0x00000D96
		public string Category
		{
			get
			{
				return this.part.GetCategoryProperty();
			}
			set
			{
				this.part.SetCategoryProperty(value);
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000038 RID: 56 RVA: 0x00002BA4 File Offset: 0x00000DA4
		// (set) Token: 0x06000039 RID: 57 RVA: 0x00002BB1 File Offset: 0x00000DB1
		public string ContentStatus
		{
			get
			{
				return this.part.GetContentStatusProperty();
			}
			set
			{
				this.part.SetContentStatusProperty(value);
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600003A RID: 58 RVA: 0x00002BBF File Offset: 0x00000DBF
		// (set) Token: 0x0600003B RID: 59 RVA: 0x00002BCC File Offset: 0x00000DCC
		public string ContentType
		{
			get
			{
				return this.part.GetContentTypeProperty();
			}
			set
			{
				this.part.SetContentTypeProperty(value);
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00002BDA File Offset: 0x00000DDA
		// (set) Token: 0x0600003D RID: 61 RVA: 0x00002BE7 File Offset: 0x00000DE7
		public DateTime? Created
		{
			get
			{
				return this.part.GetCreatedProperty();
			}
			set
			{
				this.part.SetCreatedProperty(value);
			}
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public void SetCreated(string date)
		{
			this.part.SetCreatedProperty(date);
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600003F RID: 63 RVA: 0x00002C03 File Offset: 0x00000E03
		// (set) Token: 0x06000040 RID: 64 RVA: 0x00002C10 File Offset: 0x00000E10
		public string Creator
		{
			get
			{
				return this.part.GetCreatorProperty();
			}
			set
			{
				this.part.SetCreatorProperty(value);
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000041 RID: 65 RVA: 0x00002C1E File Offset: 0x00000E1E
		// (set) Token: 0x06000042 RID: 66 RVA: 0x00002C2B File Offset: 0x00000E2B
		public string Description
		{
			get
			{
				return this.part.GetDescriptionProperty();
			}
			set
			{
				this.part.SetDescriptionProperty(value);
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000043 RID: 67 RVA: 0x00002C39 File Offset: 0x00000E39
		// (set) Token: 0x06000044 RID: 68 RVA: 0x00002C46 File Offset: 0x00000E46
		public string Identifier
		{
			get
			{
				return this.part.GetIdentifierProperty();
			}
			set
			{
				this.part.SetIdentifierProperty(value);
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00002C54 File Offset: 0x00000E54
		// (set) Token: 0x06000046 RID: 70 RVA: 0x00002C61 File Offset: 0x00000E61
		public string Keywords
		{
			get
			{
				return this.part.GetKeywordsProperty();
			}
			set
			{
				this.part.SetKeywordsProperty(value);
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00002C6F File Offset: 0x00000E6F
		// (set) Token: 0x06000048 RID: 72 RVA: 0x00002C7C File Offset: 0x00000E7C
		public DateTime? LastPrinted
		{
			get
			{
				return this.part.GetLastPrintedProperty();
			}
			set
			{
				this.part.SetLastPrintedProperty(value);
			}
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002C8A File Offset: 0x00000E8A
		public void SetLastPrinted(string date)
		{
			this.part.SetLastPrintedProperty(date);
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00002C98 File Offset: 0x00000E98
		// (set) Token: 0x0600004B RID: 75 RVA: 0x00002CA5 File Offset: 0x00000EA5
		public DateTime? Modified
		{
			get
			{
				return this.part.GetModifiedProperty();
			}
			set
			{
				this.part.SetModifiedProperty(value);
			}
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00002CB3 File Offset: 0x00000EB3
		public void SetModified(string date)
		{
			this.part.SetModifiedProperty(date);
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00002CC1 File Offset: 0x00000EC1
		// (set) Token: 0x0600004E RID: 78 RVA: 0x00002CCE File Offset: 0x00000ECE
		public string Subject
		{
			get
			{
				return this.part.GetSubjectProperty();
			}
			set
			{
				this.part.SetSubjectProperty(value);
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00002CDC File Offset: 0x00000EDC
		// (set) Token: 0x06000050 RID: 80 RVA: 0x00002CE9 File Offset: 0x00000EE9
		public string Title
		{
			get
			{
				return this.part.GetTitleProperty();
			}
			set
			{
				this.part.SetTitleProperty(value);
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00002CF7 File Offset: 0x00000EF7
		// (set) Token: 0x06000052 RID: 82 RVA: 0x00002D04 File Offset: 0x00000F04
		public string Revision
		{
			get
			{
				return this.part.GetRevisionProperty();
			}
			set
			{
				try
				{
					long.Parse(value);
					this.part.SetRevisionProperty(value);
				}
				catch (FormatException)
				{
				}
			}
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00002D3C File Offset: 0x00000F3C
		public PackagePropertiesPart GetUnderlyingProperties()
		{
			return this.part;
		}

		// Token: 0x0400000D RID: 13
		private PackagePropertiesPart part;
	}
}
