using System;
using NPOI.HSSF.Record;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x0200036C RID: 876
	public class HSSFHyperlink : IHyperlink
	{
		// Token: 0x0600225C RID: 8796 RVA: 0x000722C8 File Offset: 0x000704C8
		public HSSFHyperlink(HyperlinkType type)
		{
			this.link_type = (int)type;
			this.record = new HyperlinkRecord();
			switch (type)
			{
			case HyperlinkType.Url:
			case HyperlinkType.Email:
				this.record.CreateUrlLink();
				return;
			case HyperlinkType.Document:
				this.record.CreateDocumentLink();
				return;
			case HyperlinkType.File:
				this.record.CreateFileLink();
				return;
			default:
				return;
			}
		}

		// Token: 0x0600225D RID: 8797 RVA: 0x0007232B File Offset: 0x0007052B
		public HSSFHyperlink(HyperlinkRecord record)
		{
			this.record = record;
		}

		// Token: 0x17000A51 RID: 2641
		// (get) Token: 0x0600225E RID: 8798 RVA: 0x0007233A File Offset: 0x0007053A
		// (set) Token: 0x0600225F RID: 8799 RVA: 0x00072347 File Offset: 0x00070547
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

		// Token: 0x17000A52 RID: 2642
		// (get) Token: 0x06002260 RID: 8800 RVA: 0x00072355 File Offset: 0x00070555
		// (set) Token: 0x06002261 RID: 8801 RVA: 0x00072362 File Offset: 0x00070562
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

		// Token: 0x17000A53 RID: 2643
		// (get) Token: 0x06002262 RID: 8802 RVA: 0x00072370 File Offset: 0x00070570
		// (set) Token: 0x06002263 RID: 8803 RVA: 0x0007237D File Offset: 0x0007057D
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

		// Token: 0x17000A54 RID: 2644
		// (get) Token: 0x06002264 RID: 8804 RVA: 0x0007238B File Offset: 0x0007058B
		// (set) Token: 0x06002265 RID: 8805 RVA: 0x00072398 File Offset: 0x00070598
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

		// Token: 0x17000A55 RID: 2645
		// (get) Token: 0x06002266 RID: 8806 RVA: 0x000723A6 File Offset: 0x000705A6
		// (set) Token: 0x06002267 RID: 8807 RVA: 0x000723B3 File Offset: 0x000705B3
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

		// Token: 0x17000A56 RID: 2646
		// (get) Token: 0x06002268 RID: 8808 RVA: 0x000723C1 File Offset: 0x000705C1
		// (set) Token: 0x06002269 RID: 8809 RVA: 0x000723CE File Offset: 0x000705CE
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

		// Token: 0x17000A57 RID: 2647
		// (get) Token: 0x0600226A RID: 8810 RVA: 0x000723DC File Offset: 0x000705DC
		// (set) Token: 0x0600226B RID: 8811 RVA: 0x000723E9 File Offset: 0x000705E9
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

		// Token: 0x17000A58 RID: 2648
		// (get) Token: 0x0600226C RID: 8812 RVA: 0x000723F7 File Offset: 0x000705F7
		// (set) Token: 0x0600226D RID: 8813 RVA: 0x00072404 File Offset: 0x00070604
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

		// Token: 0x17000A59 RID: 2649
		// (get) Token: 0x0600226E RID: 8814 RVA: 0x00072412 File Offset: 0x00070612
		public HyperlinkType Type
		{
			get
			{
				return (HyperlinkType)this.link_type;
			}
		}

		// Token: 0x040011B5 RID: 4533
		public HyperlinkRecord record;

		// Token: 0x040011B6 RID: 4534
		protected int link_type;
	}
}
