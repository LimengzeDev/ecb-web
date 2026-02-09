using System;

namespace YunEdu.Model
{
	// Token: 0x02000015 RID: 21
	[Serializable]
	public class JC_AwardsAttachment
	{
		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000250 RID: 592 RVA: 0x000033F6 File Offset: 0x000023F6
		// (set) Token: 0x0600024F RID: 591 RVA: 0x000033ED File Offset: 0x000023ED
		public Guid ID
		{
			get
			{
				return this._id;
			}
			set
			{
				this._id = value;
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000252 RID: 594 RVA: 0x00003407 File Offset: 0x00002407
		// (set) Token: 0x06000251 RID: 593 RVA: 0x000033FE File Offset: 0x000023FE
		public Guid HonorCode
		{
			get
			{
				return this._honorcode;
			}
			set
			{
				this._honorcode = value;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000254 RID: 596 RVA: 0x00003418 File Offset: 0x00002418
		// (set) Token: 0x06000253 RID: 595 RVA: 0x0000340F File Offset: 0x0000240F
		public string FilePath
		{
			get
			{
				return this._filepath;
			}
			set
			{
				this._filepath = value;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000256 RID: 598 RVA: 0x00003429 File Offset: 0x00002429
		// (set) Token: 0x06000255 RID: 597 RVA: 0x00003420 File Offset: 0x00002420
		public int? FileSize
		{
			get
			{
				return this._filesize;
			}
			set
			{
				this._filesize = value;
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000258 RID: 600 RVA: 0x0000343A File Offset: 0x0000243A
		// (set) Token: 0x06000257 RID: 599 RVA: 0x00003431 File Offset: 0x00002431
		public string FileFormatCode
		{
			get
			{
				return this._fileformatcode;
			}
			set
			{
				this._fileformatcode = value;
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x0600025A RID: 602 RVA: 0x0000344B File Offset: 0x0000244B
		// (set) Token: 0x06000259 RID: 601 RVA: 0x00003442 File Offset: 0x00002442
		public DateTime? UploadDate
		{
			get
			{
				return this._uploaddate;
			}
			set
			{
				this._uploaddate = value;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x0600025C RID: 604 RVA: 0x0000345C File Offset: 0x0000245C
		// (set) Token: 0x0600025B RID: 603 RVA: 0x00003453 File Offset: 0x00002453
		public int? AttachmentType
		{
			get
			{
				return this._attachmenttype;
			}
			set
			{
				this._attachmenttype = value;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600025D RID: 605 RVA: 0x00003464 File Offset: 0x00002464
		// (set) Token: 0x0600025E RID: 606 RVA: 0x0000346C File Offset: 0x0000246C
		public int? SchoolColumnID
		{
			get
			{
				return this._schoolColumnID;
			}
			set
			{
				this._schoolColumnID = value;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x0600025F RID: 607 RVA: 0x00003475 File Offset: 0x00002475
		// (set) Token: 0x06000260 RID: 608 RVA: 0x0000347D File Offset: 0x0000247D
		public string SchoolColumnPath
		{
			get
			{
				return this._schoolColumnPath;
			}
			set
			{
				this._schoolColumnPath = value;
			}
		}

		// Token: 0x0400011E RID: 286
		private Guid _id;

		// Token: 0x0400011F RID: 287
		private Guid _honorcode;

		// Token: 0x04000120 RID: 288
		private string _filepath;

		// Token: 0x04000121 RID: 289
		private int? _filesize;

		// Token: 0x04000122 RID: 290
		private string _fileformatcode;

		// Token: 0x04000123 RID: 291
		private DateTime? _uploaddate;

		// Token: 0x04000124 RID: 292
		private int? _attachmenttype;

		// Token: 0x04000125 RID: 293
		private int? _schoolColumnID;

		// Token: 0x04000126 RID: 294
		private string _schoolColumnPath;
	}
}
