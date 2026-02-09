using System;
using System.Collections;
using NPOI.HPSF.Wellknown;

namespace NPOI.HPSF
{
	// Token: 0x02000146 RID: 326
	[Serializable]
	public class DocumentSummaryInformation : SpecialPropertySet
	{
		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000949 RID: 2377 RVA: 0x00025691 File Offset: 0x00023891
		public override PropertyIDMap PropertySetIDMap
		{
			get
			{
				return PropertyIDMap.DocumentSummaryInformationProperties;
			}
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x00025698 File Offset: 0x00023898
		public DocumentSummaryInformation(PropertySet ps) : base(ps)
		{
			if (!this.IsDocumentSummaryInformation)
			{
				throw new UnexpectedPropertySetTypeException("Not a " + base.GetType().Name);
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x0600094B RID: 2379 RVA: 0x000256C4 File Offset: 0x000238C4
		// (set) Token: 0x0600094C RID: 2380 RVA: 0x000256D0 File Offset: 0x000238D0
		public string Category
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

		// Token: 0x0600094D RID: 2381 RVA: 0x000256F4 File Offset: 0x000238F4
		public void RemoveCategory()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(2L);
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x0600094E RID: 2382 RVA: 0x00025715 File Offset: 0x00023915
		// (set) Token: 0x0600094F RID: 2383 RVA: 0x00025720 File Offset: 0x00023920
		public string PresentationFormat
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

		// Token: 0x06000950 RID: 2384 RVA: 0x00025744 File Offset: 0x00023944
		public void RemovePresentationFormat()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(3L);
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000951 RID: 2385 RVA: 0x00025765 File Offset: 0x00023965
		// (set) Token: 0x06000952 RID: 2386 RVA: 0x00025770 File Offset: 0x00023970
		public int ByteCount
		{
			get
			{
				return this.GetPropertyIntValue(4);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(4, value);
			}
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x00025794 File Offset: 0x00023994
		public void RemoveByteCount()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(4L);
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06000954 RID: 2388 RVA: 0x000257B5 File Offset: 0x000239B5
		// (set) Token: 0x06000955 RID: 2389 RVA: 0x000257C0 File Offset: 0x000239C0
		public int LineCount
		{
			get
			{
				return this.GetPropertyIntValue(5);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(5, value);
			}
		}

		// Token: 0x06000956 RID: 2390 RVA: 0x000257E4 File Offset: 0x000239E4
		public void RemoveLineCount()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(5L);
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000957 RID: 2391 RVA: 0x00025805 File Offset: 0x00023A05
		// (set) Token: 0x06000958 RID: 2392 RVA: 0x00025810 File Offset: 0x00023A10
		public int ParCount
		{
			get
			{
				return this.GetPropertyIntValue(6);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(6, value);
			}
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x00025834 File Offset: 0x00023A34
		public void RemoveParCount()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(6L);
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x0600095A RID: 2394 RVA: 0x00025855 File Offset: 0x00023A55
		// (set) Token: 0x0600095B RID: 2395 RVA: 0x00025860 File Offset: 0x00023A60
		public int SlideCount
		{
			get
			{
				return this.GetPropertyIntValue(7);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(7, value);
			}
		}

		// Token: 0x0600095C RID: 2396 RVA: 0x00025884 File Offset: 0x00023A84
		public void RemoveSlideCount()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(7L);
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x0600095D RID: 2397 RVA: 0x000258A5 File Offset: 0x00023AA5
		// (set) Token: 0x0600095E RID: 2398 RVA: 0x000258B0 File Offset: 0x00023AB0
		public int NoteCount
		{
			get
			{
				return this.GetPropertyIntValue(8);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(8, value);
			}
		}

		// Token: 0x0600095F RID: 2399 RVA: 0x000258D4 File Offset: 0x00023AD4
		public void RemoveNoteCount()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(8L);
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000960 RID: 2400 RVA: 0x000258F5 File Offset: 0x00023AF5
		// (set) Token: 0x06000961 RID: 2401 RVA: 0x00025900 File Offset: 0x00023B00
		public int HiddenCount
		{
			get
			{
				return this.GetPropertyIntValue(9);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.Sections[0];
				mutableSection.SetProperty(9, value);
			}
		}

		// Token: 0x06000962 RID: 2402 RVA: 0x00025928 File Offset: 0x00023B28
		public void RemoveHiddenCount()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(9L);
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000963 RID: 2403 RVA: 0x0002594A File Offset: 0x00023B4A
		// (set) Token: 0x06000964 RID: 2404 RVA: 0x00025954 File Offset: 0x00023B54
		public int MMClipCount
		{
			get
			{
				return this.GetPropertyIntValue(10);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(10, value);
			}
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x00025978 File Offset: 0x00023B78
		public void RemoveMMClipCount()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(10L);
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000966 RID: 2406 RVA: 0x0002599A File Offset: 0x00023B9A
		// (set) Token: 0x06000967 RID: 2407 RVA: 0x000259A4 File Offset: 0x00023BA4
		public bool Scale
		{
			get
			{
				return this.GetPropertyBooleanValue(11);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(11, value);
			}
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x000259C8 File Offset: 0x00023BC8
		public void RemoveScale()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(11L);
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000969 RID: 2409 RVA: 0x000259EA File Offset: 0x00023BEA
		// (set) Token: 0x0600096A RID: 2410 RVA: 0x000259F9 File Offset: 0x00023BF9
		public byte[] HeadingPair
		{
			get
			{
				return (byte[])this.GetProperty(12);
			}
			set
			{
				throw new NotImplementedException("Writing byte arrays ");
			}
		}

		// Token: 0x0600096B RID: 2411 RVA: 0x00025A08 File Offset: 0x00023C08
		public void RemoveHeadingPair()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(12L);
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x0600096C RID: 2412 RVA: 0x00025A2A File Offset: 0x00023C2A
		// (set) Token: 0x0600096D RID: 2413 RVA: 0x00025A39 File Offset: 0x00023C39
		public byte[] Docparts
		{
			get
			{
				return (byte[])this.GetProperty(13);
			}
			set
			{
				throw new NotImplementedException("Writing byte arrays");
			}
		}

		// Token: 0x0600096E RID: 2414 RVA: 0x00025A48 File Offset: 0x00023C48
		public void RemoveDocparts()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(13L);
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x0600096F RID: 2415 RVA: 0x00025A6A File Offset: 0x00023C6A
		// (set) Token: 0x06000970 RID: 2416 RVA: 0x00025A74 File Offset: 0x00023C74
		public string Manager
		{
			get
			{
				return base.GetPropertyStringValue(14);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(14, value);
			}
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x00025A98 File Offset: 0x00023C98
		public void RemoveManager()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(14L);
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000972 RID: 2418 RVA: 0x00025ABA File Offset: 0x00023CBA
		// (set) Token: 0x06000973 RID: 2419 RVA: 0x00025AC4 File Offset: 0x00023CC4
		public string Company
		{
			get
			{
				return base.GetPropertyStringValue(15);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(15, value);
			}
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x00025AE8 File Offset: 0x00023CE8
		public void RemoveCompany()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(15L);
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000975 RID: 2421 RVA: 0x00025B0A File Offset: 0x00023D0A
		// (set) Token: 0x06000976 RID: 2422 RVA: 0x00025B14 File Offset: 0x00023D14
		public bool LinksDirty
		{
			get
			{
				return this.GetPropertyBooleanValue(16);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(16, value);
			}
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x00025B38 File Offset: 0x00023D38
		public void RemoveLinksDirty()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(16L);
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000978 RID: 2424 RVA: 0x00025B5C File Offset: 0x00023D5C
		// (set) Token: 0x06000979 RID: 2425 RVA: 0x00025C0C File Offset: 0x00023E0C
		public CustomProperties CustomProperties
		{
			get
			{
				CustomProperties customProperties = null;
				if (this.SectionCount >= 2)
				{
					customProperties = new CustomProperties();
					Section section = this.Sections[1];
					IDictionary dictionary = section.Dictionary;
					Property[] properties = section.Properties;
					int num = 0;
					foreach (Property property in properties)
					{
						long id = property.ID;
						if (id != 0L && id != 1L)
						{
							num++;
							CustomProperty customProperty = new CustomProperty(property, (string)dictionary[id]);
							customProperties.Put(customProperty.Name, customProperty);
						}
					}
					if (customProperties.Count != num)
					{
						customProperties.IsPure = false;
					}
				}
				return customProperties;
			}
			set
			{
				this.EnsureSection2();
				MutableSection mutableSection = (MutableSection)this.Sections[1];
				IDictionary dictionary = value.Dictionary;
				mutableSection.Clear();
				int num = value.Codepage;
				if (num < 0)
				{
					num = mutableSection.Codepage;
				}
				if (num < 0)
				{
					num = 1200;
				}
				value.Codepage = num;
				mutableSection.Codepage = num;
				mutableSection.Dictionary = dictionary;
				foreach (object obj in value.Values)
				{
					Property property = (Property)obj;
					mutableSection.SetProperty(property);
				}
			}
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x00025C9C File Offset: 0x00023E9C
		private void EnsureSection2()
		{
			if (this.SectionCount < 2)
			{
				MutableSection mutableSection = new MutableSection();
				mutableSection.SetFormatID(SectionIDMap.DOCUMENT_SUMMARY_INFORMATION_ID2);
				this.AddSection(mutableSection);
			}
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x00025CCA File Offset: 0x00023ECA
		public void RemoveCustomProperties()
		{
			if (this.SectionCount >= 2)
			{
				this.Sections.RemoveAt(1);
				return;
			}
			throw new HPSFRuntimeException("Illegal internal format of Document SummaryInformation stream: second section is missing.");
		}

		// Token: 0x040006EE RID: 1774
		public const string DEFAULT_STREAM_NAME = "\u0005DocumentSummaryInformation";
	}
}
