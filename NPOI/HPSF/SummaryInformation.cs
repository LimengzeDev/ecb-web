using System;
using NPOI.HPSF.Wellknown;

namespace NPOI.HPSF
{
	// Token: 0x0200015C RID: 348
	[Serializable]
	public class SummaryInformation : SpecialPropertySet
	{
		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x060009F0 RID: 2544 RVA: 0x0002729F File Offset: 0x0002549F
		public override PropertyIDMap PropertySetIDMap
		{
			get
			{
				return PropertyIDMap.SummaryInformationProperties;
			}
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x000272A6 File Offset: 0x000254A6
		public SummaryInformation(PropertySet ps) : base(ps)
		{
			if (!this.IsSummaryInformation)
			{
				throw new UnexpectedPropertySetTypeException("Not a " + base.GetType().Name);
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x060009F2 RID: 2546 RVA: 0x000272D2 File Offset: 0x000254D2
		// (set) Token: 0x060009F3 RID: 2547 RVA: 0x000272DC File Offset: 0x000254DC
		public string Title
		{
			get
			{
				return base.GetPropertyStringValue(2);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(2, value);
			}
		}

		// Token: 0x060009F4 RID: 2548 RVA: 0x00027300 File Offset: 0x00025500
		public void RemoveTitle()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(2L);
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x060009F5 RID: 2549 RVA: 0x00027321 File Offset: 0x00025521
		// (set) Token: 0x060009F6 RID: 2550 RVA: 0x0002732C File Offset: 0x0002552C
		public string Subject
		{
			get
			{
				return base.GetPropertyStringValue(3);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(3, value);
			}
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x00027350 File Offset: 0x00025550
		public void RemoveSubject()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(3L);
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x060009F8 RID: 2552 RVA: 0x00027371 File Offset: 0x00025571
		// (set) Token: 0x060009F9 RID: 2553 RVA: 0x0002737C File Offset: 0x0002557C
		public string Author
		{
			get
			{
				return base.GetPropertyStringValue(4);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(4, value);
			}
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x000273A0 File Offset: 0x000255A0
		public void RemoveAuthor()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(4L);
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x060009FB RID: 2555 RVA: 0x000273C1 File Offset: 0x000255C1
		// (set) Token: 0x060009FC RID: 2556 RVA: 0x000273CC File Offset: 0x000255CC
		public string Keywords
		{
			get
			{
				return base.GetPropertyStringValue(5);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(5, value);
			}
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x000273F0 File Offset: 0x000255F0
		public void RemoveKeywords()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(5L);
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x060009FE RID: 2558 RVA: 0x00027411 File Offset: 0x00025611
		// (set) Token: 0x060009FF RID: 2559 RVA: 0x0002741C File Offset: 0x0002561C
		public string Comments
		{
			get
			{
				return base.GetPropertyStringValue(6);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(6, value);
			}
		}

		// Token: 0x06000A00 RID: 2560 RVA: 0x00027440 File Offset: 0x00025640
		public void RemoveComments()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(6L);
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000A01 RID: 2561 RVA: 0x00027461 File Offset: 0x00025661
		// (set) Token: 0x06000A02 RID: 2562 RVA: 0x0002746C File Offset: 0x0002566C
		public string Template
		{
			get
			{
				return base.GetPropertyStringValue(7);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(7, value);
			}
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x00027490 File Offset: 0x00025690
		public void RemoveTemplate()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(7L);
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000A04 RID: 2564 RVA: 0x000274B1 File Offset: 0x000256B1
		// (set) Token: 0x06000A05 RID: 2565 RVA: 0x000274BC File Offset: 0x000256BC
		public string LastAuthor
		{
			get
			{
				return base.GetPropertyStringValue(8);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(8, value);
			}
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x000274E0 File Offset: 0x000256E0
		public void RemoveLastAuthor()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(8L);
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000A07 RID: 2567 RVA: 0x00027501 File Offset: 0x00025701
		// (set) Token: 0x06000A08 RID: 2568 RVA: 0x0002750C File Offset: 0x0002570C
		public string RevNumber
		{
			get
			{
				return base.GetPropertyStringValue(9);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(9, value);
			}
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x00027530 File Offset: 0x00025730
		public void RemoveRevNumber()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(9L);
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000A0A RID: 2570 RVA: 0x00027554 File Offset: 0x00025754
		// (set) Token: 0x06000A0B RID: 2571 RVA: 0x00027584 File Offset: 0x00025784
		public long EditTime
		{
			get
			{
				if (this.GetProperty(10) == null)
				{
					return 0L;
				}
				DateTime dateTime = (DateTime)this.GetProperty(10);
				return Util.DateToFileTime(dateTime);
			}
			set
			{
				DateTime dateTime = Util.FiletimeToDate(value);
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(10, 64L, dateTime);
			}
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x000275B8 File Offset: 0x000257B8
		public void RemoveEditTime()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(10L);
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000A0D RID: 2573 RVA: 0x000275DA File Offset: 0x000257DA
		// (set) Token: 0x06000A0E RID: 2574 RVA: 0x000275EC File Offset: 0x000257EC
		public DateTime? LastPrinted
		{
			get
			{
				return (DateTime?)this.GetProperty(11);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(11, 64L, value);
			}
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x00027618 File Offset: 0x00025818
		public void RemoveLastPrinted()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(11L);
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000A10 RID: 2576 RVA: 0x0002763A File Offset: 0x0002583A
		// (set) Token: 0x06000A11 RID: 2577 RVA: 0x0002764C File Offset: 0x0002584C
		public DateTime? CreateDateTime
		{
			get
			{
				return (DateTime?)this.GetProperty(12);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(12, 64L, value);
			}
		}

		// Token: 0x06000A12 RID: 2578 RVA: 0x00027678 File Offset: 0x00025878
		public void RemoveCreateDateTime()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(12L);
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000A13 RID: 2579 RVA: 0x0002769A File Offset: 0x0002589A
		// (set) Token: 0x06000A14 RID: 2580 RVA: 0x000276AC File Offset: 0x000258AC
		public DateTime? LastSaveDateTime
		{
			get
			{
				return (DateTime?)this.GetProperty(13);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(13, 64L, value);
			}
		}

		// Token: 0x06000A15 RID: 2581 RVA: 0x000276D8 File Offset: 0x000258D8
		public void RemoveLastSaveDateTime()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(13L);
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000A16 RID: 2582 RVA: 0x000276FA File Offset: 0x000258FA
		// (set) Token: 0x06000A17 RID: 2583 RVA: 0x00027704 File Offset: 0x00025904
		public int PageCount
		{
			get
			{
				return this.GetPropertyIntValue(14);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(14, value);
			}
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x00027728 File Offset: 0x00025928
		public void RemovePageCount()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(14L);
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000A19 RID: 2585 RVA: 0x0002774A File Offset: 0x0002594A
		// (set) Token: 0x06000A1A RID: 2586 RVA: 0x00027754 File Offset: 0x00025954
		public int WordCount
		{
			get
			{
				return this.GetPropertyIntValue(15);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(15, value);
			}
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x00027778 File Offset: 0x00025978
		public void RemoveWordCount()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(15L);
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000A1C RID: 2588 RVA: 0x0002779A File Offset: 0x0002599A
		// (set) Token: 0x06000A1D RID: 2589 RVA: 0x000277A4 File Offset: 0x000259A4
		public int CharCount
		{
			get
			{
				return this.GetPropertyIntValue(16);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(16, value);
			}
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x000277C8 File Offset: 0x000259C8
		public void RemoveCharCount()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(16L);
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000A1F RID: 2591 RVA: 0x000277EA File Offset: 0x000259EA
		// (set) Token: 0x06000A20 RID: 2592 RVA: 0x000277FC File Offset: 0x000259FC
		public byte[] Thumbnail
		{
			get
			{
				return (byte[])this.GetProperty(17);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(17, 30L, value);
			}
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x00027824 File Offset: 0x00025A24
		public void RemoveThumbnail()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(17L);
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000A22 RID: 2594 RVA: 0x00027846 File Offset: 0x00025A46
		// (set) Token: 0x06000A23 RID: 2595 RVA: 0x00027850 File Offset: 0x00025A50
		public string ApplicationName
		{
			get
			{
				return base.GetPropertyStringValue(18);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(18, value);
			}
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x00027874 File Offset: 0x00025A74
		public void RemoveApplicationName()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(18L);
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000A25 RID: 2597 RVA: 0x00027896 File Offset: 0x00025A96
		// (set) Token: 0x06000A26 RID: 2598 RVA: 0x000278A0 File Offset: 0x00025AA0
		public int Security
		{
			get
			{
				return this.GetPropertyIntValue(19);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(19, value);
			}
		}

		// Token: 0x06000A27 RID: 2599 RVA: 0x000278C4 File Offset: 0x00025AC4
		public void RemoveSecurity()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(19L);
		}

		// Token: 0x040006FE RID: 1790
		public const string DEFAULT_STREAM_NAME = "\u0005SummaryInformation";
	}
}
