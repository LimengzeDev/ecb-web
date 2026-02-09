using System;
using NPOI.HPSF.Wellknown;

namespace NPOI.HPSF
{
	// Token: 0x020002AC RID: 684
	[Serializable]
	public class SummaryInformation : SpecialPropertySet
	{
		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x060018B9 RID: 6329 RVA: 0x00045614 File Offset: 0x00043814
		public override PropertyIDMap PropertySetIDMap
		{
			get
			{
				return PropertyIDMap.SummaryInformationProperties;
			}
		}

		// Token: 0x060018BA RID: 6330 RVA: 0x0004561B File Offset: 0x0004381B
		public SummaryInformation(PropertySet ps) : base(ps)
		{
			if (!this.IsSummaryInformation)
			{
				throw new UnexpectedPropertySetTypeException("Not a " + base.GetType().Name);
			}
		}

		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x060018BB RID: 6331 RVA: 0x00045647 File Offset: 0x00043847
		// (set) Token: 0x060018BC RID: 6332 RVA: 0x00045658 File Offset: 0x00043858
		public string Title
		{
			get
			{
				return (string)this.GetProperty(2);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(2, value);
			}
		}

		// Token: 0x060018BD RID: 6333 RVA: 0x0004567C File Offset: 0x0004387C
		public void RemoveTitle()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(2L);
		}

		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x060018BE RID: 6334 RVA: 0x0004569D File Offset: 0x0004389D
		// (set) Token: 0x060018BF RID: 6335 RVA: 0x000456AC File Offset: 0x000438AC
		public string Subject
		{
			get
			{
				return (string)this.GetProperty(3);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(3, value);
			}
		}

		// Token: 0x060018C0 RID: 6336 RVA: 0x000456D0 File Offset: 0x000438D0
		public void RemoveSubject()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(3L);
		}

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x060018C1 RID: 6337 RVA: 0x000456F1 File Offset: 0x000438F1
		// (set) Token: 0x060018C2 RID: 6338 RVA: 0x00045700 File Offset: 0x00043900
		public string Author
		{
			get
			{
				return (string)this.GetProperty(4);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(4, value);
			}
		}

		// Token: 0x060018C3 RID: 6339 RVA: 0x00045724 File Offset: 0x00043924
		public void RemoveAuthor()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(4L);
		}

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x060018C4 RID: 6340 RVA: 0x00045745 File Offset: 0x00043945
		// (set) Token: 0x060018C5 RID: 6341 RVA: 0x00045754 File Offset: 0x00043954
		public string Keywords
		{
			get
			{
				return (string)this.GetProperty(5);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(5, value);
			}
		}

		// Token: 0x060018C6 RID: 6342 RVA: 0x00045778 File Offset: 0x00043978
		public void RemoveKeywords()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(5L);
		}

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x060018C7 RID: 6343 RVA: 0x00045799 File Offset: 0x00043999
		// (set) Token: 0x060018C8 RID: 6344 RVA: 0x000457A8 File Offset: 0x000439A8
		public string Comments
		{
			get
			{
				return (string)this.GetProperty(6);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(6, value);
			}
		}

		// Token: 0x060018C9 RID: 6345 RVA: 0x000457CC File Offset: 0x000439CC
		public void RemoveComments()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(6L);
		}

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x060018CA RID: 6346 RVA: 0x000457ED File Offset: 0x000439ED
		// (set) Token: 0x060018CB RID: 6347 RVA: 0x000457FC File Offset: 0x000439FC
		public string Template
		{
			get
			{
				return (string)this.GetProperty(7);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(7, value);
			}
		}

		// Token: 0x060018CC RID: 6348 RVA: 0x00045820 File Offset: 0x00043A20
		public void RemoveTemplate()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(7L);
		}

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x060018CD RID: 6349 RVA: 0x00045841 File Offset: 0x00043A41
		// (set) Token: 0x060018CE RID: 6350 RVA: 0x00045850 File Offset: 0x00043A50
		public string LastAuthor
		{
			get
			{
				return (string)this.GetProperty(8);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(8, value);
			}
		}

		// Token: 0x060018CF RID: 6351 RVA: 0x00045874 File Offset: 0x00043A74
		public void RemoveLastAuthor()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(8L);
		}

		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x060018D0 RID: 6352 RVA: 0x00045895 File Offset: 0x00043A95
		// (set) Token: 0x060018D1 RID: 6353 RVA: 0x000458A4 File Offset: 0x00043AA4
		public string RevNumber
		{
			get
			{
				return (string)this.GetProperty(9);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(9, value);
			}
		}

		// Token: 0x060018D2 RID: 6354 RVA: 0x000458C8 File Offset: 0x00043AC8
		public void RemoveRevNumber()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(9L);
		}

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x060018D3 RID: 6355 RVA: 0x000458EC File Offset: 0x00043AEC
		// (set) Token: 0x060018D4 RID: 6356 RVA: 0x0004591C File Offset: 0x00043B1C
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

		// Token: 0x060018D5 RID: 6357 RVA: 0x00045950 File Offset: 0x00043B50
		public void RemoveEditTime()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(10L);
		}

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x060018D6 RID: 6358 RVA: 0x00045972 File Offset: 0x00043B72
		// (set) Token: 0x060018D7 RID: 6359 RVA: 0x00045984 File Offset: 0x00043B84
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

		// Token: 0x060018D8 RID: 6360 RVA: 0x000459B0 File Offset: 0x00043BB0
		public void RemoveLastPrinted()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(11L);
		}

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x060018D9 RID: 6361 RVA: 0x000459D2 File Offset: 0x00043BD2
		// (set) Token: 0x060018DA RID: 6362 RVA: 0x000459E4 File Offset: 0x00043BE4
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

		// Token: 0x060018DB RID: 6363 RVA: 0x00045A10 File Offset: 0x00043C10
		public void RemoveCreateDateTime()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(12L);
		}

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x060018DC RID: 6364 RVA: 0x00045A32 File Offset: 0x00043C32
		// (set) Token: 0x060018DD RID: 6365 RVA: 0x00045A44 File Offset: 0x00043C44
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

		// Token: 0x060018DE RID: 6366 RVA: 0x00045A70 File Offset: 0x00043C70
		public void RemoveLastSaveDateTime()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(13L);
		}

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x060018DF RID: 6367 RVA: 0x00045A92 File Offset: 0x00043C92
		// (set) Token: 0x060018E0 RID: 6368 RVA: 0x00045A9C File Offset: 0x00043C9C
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

		// Token: 0x060018E1 RID: 6369 RVA: 0x00045AC0 File Offset: 0x00043CC0
		public void RemovePageCount()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(14L);
		}

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x060018E2 RID: 6370 RVA: 0x00045AE2 File Offset: 0x00043CE2
		// (set) Token: 0x060018E3 RID: 6371 RVA: 0x00045AEC File Offset: 0x00043CEC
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

		// Token: 0x060018E4 RID: 6372 RVA: 0x00045B10 File Offset: 0x00043D10
		public void RemoveWordCount()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(15L);
		}

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x060018E5 RID: 6373 RVA: 0x00045B32 File Offset: 0x00043D32
		// (set) Token: 0x060018E6 RID: 6374 RVA: 0x00045B3C File Offset: 0x00043D3C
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

		// Token: 0x060018E7 RID: 6375 RVA: 0x00045B60 File Offset: 0x00043D60
		public void RemoveCharCount()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(16L);
		}

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x060018E8 RID: 6376 RVA: 0x00045B82 File Offset: 0x00043D82
		// (set) Token: 0x060018E9 RID: 6377 RVA: 0x00045B94 File Offset: 0x00043D94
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

		// Token: 0x060018EA RID: 6378 RVA: 0x00045BBC File Offset: 0x00043DBC
		public void RemoveThumbnail()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(17L);
		}

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x060018EB RID: 6379 RVA: 0x00045BDE File Offset: 0x00043DDE
		// (set) Token: 0x060018EC RID: 6380 RVA: 0x00045BF0 File Offset: 0x00043DF0
		public string ApplicationName
		{
			get
			{
				return (string)this.GetProperty(18);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(18, value);
			}
		}

		// Token: 0x060018ED RID: 6381 RVA: 0x00045C14 File Offset: 0x00043E14
		public void RemoveApplicationName()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(18L);
		}

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x060018EE RID: 6382 RVA: 0x00045C36 File Offset: 0x00043E36
		// (set) Token: 0x060018EF RID: 6383 RVA: 0x00045C40 File Offset: 0x00043E40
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

		// Token: 0x060018F0 RID: 6384 RVA: 0x00045C64 File Offset: 0x00043E64
		public void RemoveSecurity()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(19L);
		}

		// Token: 0x04000BD7 RID: 3031
		public const string DEFAULT_STREAM_NAME = "\u0005SummaryInformation";
	}
}
