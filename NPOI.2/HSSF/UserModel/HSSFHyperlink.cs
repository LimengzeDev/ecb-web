using System;
using NPOI.HSSF.Record;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x0200031D RID: 797
	public class HSSFHyperlink : Hyperlink
	{
		// Token: 0x06001D68 RID: 7528 RVA: 0x00054080 File Offset: 0x00052280
		public HSSFHyperlink(HyperlinkType type)
		{
			this.link_type = (int)type;
			this.record = new HyperlinkRecord();
			switch (type)
			{
			case HyperlinkType.URL:
			case HyperlinkType.EMAIL:
				this.record.CreateUrlLink();
				return;
			case HyperlinkType.DOCUMENT:
				this.record.CreateDocumentLink();
				return;
			case HyperlinkType.FILE:
				this.record.CreateFileLink();
				return;
			default:
				return;
			}
		}

		// Token: 0x06001D69 RID: 7529 RVA: 0x000540E3 File Offset: 0x000522E3
		public HSSFHyperlink(HyperlinkRecord record)
		{
			this.record = record;
		}

		// Token: 0x17000868 RID: 2152
		// (get) Token: 0x06001D6A RID: 7530 RVA: 0x000540F2 File Offset: 0x000522F2
		// (set) Token: 0x06001D6B RID: 7531 RVA: 0x000540FF File Offset: 0x000522FF
		public int FirstRow
		{
			get
			{
				return this.record.FirstRow;
			}
			set
			{
				this.record.FirstRow = value;
			}
		}

		// Token: 0x17000869 RID: 2153
		// (get) Token: 0x06001D6C RID: 7532 RVA: 0x0005410D File Offset: 0x0005230D
		// (set) Token: 0x06001D6D RID: 7533 RVA: 0x0005411A File Offset: 0x0005231A
		public int LastRow
		{
			get
			{
				return this.record.LastRow;
			}
			set
			{
				this.record.LastRow = value;
			}
		}

		// Token: 0x1700086A RID: 2154
		// (get) Token: 0x06001D6E RID: 7534 RVA: 0x00054128 File Offset: 0x00052328
		// (set) Token: 0x06001D6F RID: 7535 RVA: 0x00054135 File Offset: 0x00052335
		public int FirstColumn
		{
			get
			{
				return this.record.FirstColumn;
			}
			set
			{
				this.record.FirstColumn = value;
			}
		}

		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x06001D70 RID: 7536 RVA: 0x00054143 File Offset: 0x00052343
		// (set) Token: 0x06001D71 RID: 7537 RVA: 0x00054150 File Offset: 0x00052350
		public int LastColumn
		{
			get
			{
				return this.record.LastColumn;
			}
			set
			{
				this.record.LastColumn = value;
			}
		}

		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x06001D72 RID: 7538 RVA: 0x0005415E File Offset: 0x0005235E
		// (set) Token: 0x06001D73 RID: 7539 RVA: 0x0005416B File Offset: 0x0005236B
		public string Address
		{
			get
			{
				return this.record.Address;
			}
			set
			{
				this.record.Address = value;
			}
		}

		// Token: 0x1700086D RID: 2157
		// (get) Token: 0x06001D74 RID: 7540 RVA: 0x00054179 File Offset: 0x00052379
		// (set) Token: 0x06001D75 RID: 7541 RVA: 0x00054186 File Offset: 0x00052386
		public string TextMark
		{
			get
			{
				return this.record.TextMark;
			}
			set
			{
				this.record.TextMark = value;
			}
		}

		// Token: 0x1700086E RID: 2158
		// (get) Token: 0x06001D76 RID: 7542 RVA: 0x00054194 File Offset: 0x00052394
		// (set) Token: 0x06001D77 RID: 7543 RVA: 0x000541A1 File Offset: 0x000523A1
		public string ShortFilename
		{
			get
			{
				return this.record.ShortFilename;
			}
			set
			{
				this.record.ShortFilename = value;
			}
		}

		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x06001D78 RID: 7544 RVA: 0x000541AF File Offset: 0x000523AF
		// (set) Token: 0x06001D79 RID: 7545 RVA: 0x000541BC File Offset: 0x000523BC
		public string Label
		{
			get
			{
				return this.record.Label;
			}
			set
			{
				this.record.Label = value;
			}
		}

		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x06001D7A RID: 7546 RVA: 0x000541CA File Offset: 0x000523CA
		public HyperlinkType Type
		{
			get
			{
				return (HyperlinkType)this.link_type;
			}
		}

		// Token: 0x04000DFC RID: 3580
		public HyperlinkRecord record;

		// Token: 0x04000DFD RID: 3581
		protected int link_type;
	}
}
