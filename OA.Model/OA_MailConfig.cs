using System;

namespace OA.Model
{
	// Token: 0x02000048 RID: 72
	[Serializable]
	public class OA_MailConfig
	{
		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000647 RID: 1607 RVA: 0x0000561B File Offset: 0x0000381B
		// (set) Token: 0x06000646 RID: 1606 RVA: 0x00005612 File Offset: 0x00003812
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

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000649 RID: 1609 RVA: 0x0000562C File Offset: 0x0000382C
		// (set) Token: 0x06000648 RID: 1608 RVA: 0x00005623 File Offset: 0x00003823
		public int? ColumnID
		{
			get
			{
				return this._columnid;
			}
			set
			{
				this._columnid = value;
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x0600064B RID: 1611 RVA: 0x0000563D File Offset: 0x0000383D
		// (set) Token: 0x0600064A RID: 1610 RVA: 0x00005634 File Offset: 0x00003834
		public string ColumnPath
		{
			get
			{
				return this._columnpath;
			}
			set
			{
				this._columnpath = value;
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x0600064D RID: 1613 RVA: 0x0000564E File Offset: 0x0000384E
		// (set) Token: 0x0600064C RID: 1612 RVA: 0x00005645 File Offset: 0x00003845
		public string FileType
		{
			get
			{
				return this._filetype;
			}
			set
			{
				this._filetype = value;
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x0600064F RID: 1615 RVA: 0x0000565F File Offset: 0x0000385F
		// (set) Token: 0x0600064E RID: 1614 RVA: 0x00005656 File Offset: 0x00003856
		public decimal? FileSize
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

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000651 RID: 1617 RVA: 0x00005670 File Offset: 0x00003870
		// (set) Token: 0x06000650 RID: 1616 RVA: 0x00005667 File Offset: 0x00003867
		public decimal? MailSize
		{
			get
			{
				return this._mailsize;
			}
			set
			{
				this._mailsize = value;
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000653 RID: 1619 RVA: 0x00005681 File Offset: 0x00003881
		// (set) Token: 0x06000652 RID: 1618 RVA: 0x00005678 File Offset: 0x00003878
		public DateTime? CreateTime
		{
			get
			{
				return this._createtime;
			}
			set
			{
				this._createtime = value;
			}
		}

		// Token: 0x04000300 RID: 768
		private Guid _id;

		// Token: 0x04000301 RID: 769
		private int? _columnid;

		// Token: 0x04000302 RID: 770
		private string _columnpath;

		// Token: 0x04000303 RID: 771
		private string _filetype;

		// Token: 0x04000304 RID: 772
		private decimal? _filesize;

		// Token: 0x04000305 RID: 773
		private decimal? _mailsize;

		// Token: 0x04000306 RID: 774
		private DateTime? _createtime;
	}
}
