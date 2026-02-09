using System;

namespace OA.Model
{
	// Token: 0x0200004A RID: 74
	[Serializable]
	public class OA_MailReceiptFiles
	{
		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000675 RID: 1653 RVA: 0x000057A1 File Offset: 0x000039A1
		// (set) Token: 0x06000674 RID: 1652 RVA: 0x00005798 File Offset: 0x00003998
		public int ReceiptID
		{
			get
			{
				return this._receiptid;
			}
			set
			{
				this._receiptid = value;
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000677 RID: 1655 RVA: 0x000057B2 File Offset: 0x000039B2
		// (set) Token: 0x06000676 RID: 1654 RVA: 0x000057A9 File Offset: 0x000039A9
		public int? ReceiveID
		{
			get
			{
				return this._receiveid;
			}
			set
			{
				this._receiveid = value;
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000679 RID: 1657 RVA: 0x000057C3 File Offset: 0x000039C3
		// (set) Token: 0x06000678 RID: 1656 RVA: 0x000057BA File Offset: 0x000039BA
		public string FileName
		{
			get
			{
				return this._filename;
			}
			set
			{
				this._filename = value;
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x0600067B RID: 1659 RVA: 0x000057D4 File Offset: 0x000039D4
		// (set) Token: 0x0600067A RID: 1658 RVA: 0x000057CB File Offset: 0x000039CB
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

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x0600067D RID: 1661 RVA: 0x000057E5 File Offset: 0x000039E5
		// (set) Token: 0x0600067C RID: 1660 RVA: 0x000057DC File Offset: 0x000039DC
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

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x0600067F RID: 1663 RVA: 0x000057F6 File Offset: 0x000039F6
		// (set) Token: 0x0600067E RID: 1662 RVA: 0x000057ED File Offset: 0x000039ED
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

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000681 RID: 1665 RVA: 0x00005807 File Offset: 0x00003A07
		// (set) Token: 0x06000680 RID: 1664 RVA: 0x000057FE File Offset: 0x000039FE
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

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000683 RID: 1667 RVA: 0x00005818 File Offset: 0x00003A18
		// (set) Token: 0x06000682 RID: 1666 RVA: 0x0000580F File Offset: 0x00003A0F
		public bool IsDelete
		{
			get
			{
				return this._isdelete;
			}
			set
			{
				this._isdelete = value;
			}
		}

		// Token: 0x04000316 RID: 790
		private int _receiptid;

		// Token: 0x04000317 RID: 791
		private int? _receiveid;

		// Token: 0x04000318 RID: 792
		private string _filename;

		// Token: 0x04000319 RID: 793
		private string _filetype;

		// Token: 0x0400031A RID: 794
		private int? _filesize;

		// Token: 0x0400031B RID: 795
		private string _filepath;

		// Token: 0x0400031C RID: 796
		private DateTime? _createtime;

		// Token: 0x0400031D RID: 797
		private bool _isdelete;
	}
}
