using System;
using System.Collections;
using NPOI.HPSF.Wellknown;

namespace NPOI.HPSF
{
	// Token: 0x020000E4 RID: 228
	[Serializable]
	public class DocumentSummaryInformation : SpecialPropertySet
	{
		// Token: 0x17000288 RID: 648
		// (get) Token: 0x0600078C RID: 1932 RVA: 0x00011A4E File Offset: 0x0000FC4E
		public override PropertyIDMap PropertySetIDMap
		{
			get
			{
				return PropertyIDMap.DocumentSummaryInformationProperties;
			}
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x00011A55 File Offset: 0x0000FC55
		public DocumentSummaryInformation(PropertySet ps) : base(ps)
		{
			if (!this.IsDocumentSummaryInformation)
			{
				throw new UnexpectedPropertySetTypeException("Not a " + base.GetType().Name);
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x0600078E RID: 1934 RVA: 0x00011A81 File Offset: 0x0000FC81
		// (set) Token: 0x0600078F RID: 1935 RVA: 0x00011A90 File Offset: 0x0000FC90
		public string Category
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

		// Token: 0x06000790 RID: 1936 RVA: 0x00011AB4 File Offset: 0x0000FCB4
		public void RemoveCategory()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(2L);
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000791 RID: 1937 RVA: 0x00011AD5 File Offset: 0x0000FCD5
		// (set) Token: 0x06000792 RID: 1938 RVA: 0x00011AE4 File Offset: 0x0000FCE4
		public string PresentationFormat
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

		// Token: 0x06000793 RID: 1939 RVA: 0x00011B08 File Offset: 0x0000FD08
		public void RemovePresentationFormat()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(3L);
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000794 RID: 1940 RVA: 0x00011B29 File Offset: 0x0000FD29
		// (set) Token: 0x06000795 RID: 1941 RVA: 0x00011B34 File Offset: 0x0000FD34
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

		// Token: 0x06000796 RID: 1942 RVA: 0x00011B58 File Offset: 0x0000FD58
		public void RemoveByteCount()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(4L);
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000797 RID: 1943 RVA: 0x00011B79 File Offset: 0x0000FD79
		// (set) Token: 0x06000798 RID: 1944 RVA: 0x00011B84 File Offset: 0x0000FD84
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

		// Token: 0x06000799 RID: 1945 RVA: 0x00011BA8 File Offset: 0x0000FDA8
		public void RemoveLineCount()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(5L);
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x0600079A RID: 1946 RVA: 0x00011BC9 File Offset: 0x0000FDC9
		// (set) Token: 0x0600079B RID: 1947 RVA: 0x00011BD4 File Offset: 0x0000FDD4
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

		// Token: 0x0600079C RID: 1948 RVA: 0x00011BF8 File Offset: 0x0000FDF8
		public void RemoveParCount()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(6L);
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x0600079D RID: 1949 RVA: 0x00011C19 File Offset: 0x0000FE19
		// (set) Token: 0x0600079E RID: 1950 RVA: 0x00011C24 File Offset: 0x0000FE24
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

		// Token: 0x0600079F RID: 1951 RVA: 0x00011C48 File Offset: 0x0000FE48
		public void RemoveSlideCount()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(7L);
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x060007A0 RID: 1952 RVA: 0x00011C69 File Offset: 0x0000FE69
		// (set) Token: 0x060007A1 RID: 1953 RVA: 0x00011C74 File Offset: 0x0000FE74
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

		// Token: 0x060007A2 RID: 1954 RVA: 0x00011C98 File Offset: 0x0000FE98
		public void RemoveNoteCount()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(8L);
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x060007A3 RID: 1955 RVA: 0x00011CB9 File Offset: 0x0000FEB9
		// (set) Token: 0x060007A4 RID: 1956 RVA: 0x00011CC4 File Offset: 0x0000FEC4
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

		// Token: 0x060007A5 RID: 1957 RVA: 0x00011CEC File Offset: 0x0000FEEC
		public void RemoveHiddenCount()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(9L);
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x060007A6 RID: 1958 RVA: 0x00011D0E File Offset: 0x0000FF0E
		// (set) Token: 0x060007A7 RID: 1959 RVA: 0x00011D18 File Offset: 0x0000FF18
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

		// Token: 0x060007A8 RID: 1960 RVA: 0x00011D3C File Offset: 0x0000FF3C
		public void RemoveMMClipCount()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(10L);
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x060007A9 RID: 1961 RVA: 0x00011D5E File Offset: 0x0000FF5E
		// (set) Token: 0x060007AA RID: 1962 RVA: 0x00011D68 File Offset: 0x0000FF68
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

		// Token: 0x060007AB RID: 1963 RVA: 0x00011D8C File Offset: 0x0000FF8C
		public void RemoveScale()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(11L);
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x060007AC RID: 1964 RVA: 0x00011DAE File Offset: 0x0000FFAE
		// (set) Token: 0x060007AD RID: 1965 RVA: 0x00011DBA File Offset: 0x0000FFBA
		public byte[] HeadingPair
		{
			get
			{
				throw new NotImplementedException("reading byte arrays ");
			}
			set
			{
				throw new NotImplementedException("Writing byte arrays ");
			}
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x00011DC8 File Offset: 0x0000FFC8
		public void RemoveHeadingPair()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(12L);
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x060007AF RID: 1967 RVA: 0x00011DEA File Offset: 0x0000FFEA
		// (set) Token: 0x060007B0 RID: 1968 RVA: 0x00011DF6 File Offset: 0x0000FFF6
		public byte[] Docparts
		{
			get
			{
				throw new NotImplementedException("reading byte arrays ");
			}
			set
			{
				throw new NotImplementedException("Writing byte arrays");
			}
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x00011E04 File Offset: 0x00010004
		public void RemoveDocparts()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(13L);
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x060007B2 RID: 1970 RVA: 0x00011E26 File Offset: 0x00010026
		// (set) Token: 0x060007B3 RID: 1971 RVA: 0x00011E38 File Offset: 0x00010038
		public string Manager
		{
			get
			{
				return (string)this.GetProperty(14);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(14, value);
			}
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x00011E5C File Offset: 0x0001005C
		public void RemoveManager()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(14L);
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x060007B5 RID: 1973 RVA: 0x00011E7E File Offset: 0x0001007E
		// (set) Token: 0x060007B6 RID: 1974 RVA: 0x00011E90 File Offset: 0x00010090
		public string Company
		{
			get
			{
				return (string)this.GetProperty(15);
			}
			set
			{
				MutableSection mutableSection = (MutableSection)this.FirstSection;
				mutableSection.SetProperty(15, value);
			}
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x00011EB4 File Offset: 0x000100B4
		public void RemoveCompany()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(15L);
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x060007B8 RID: 1976 RVA: 0x00011ED6 File Offset: 0x000100D6
		// (set) Token: 0x060007B9 RID: 1977 RVA: 0x00011EE0 File Offset: 0x000100E0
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

		// Token: 0x060007BA RID: 1978 RVA: 0x00011F04 File Offset: 0x00010104
		public void RemoveLinksDirty()
		{
			MutableSection mutableSection = (MutableSection)this.FirstSection;
			mutableSection.RemoveProperty(16L);
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x060007BB RID: 1979 RVA: 0x00011F28 File Offset: 0x00010128
		// (set) Token: 0x060007BC RID: 1980 RVA: 0x00011FDC File Offset: 0x000101DC
		public CustomProperties CustomProperties
		{
			get
			{
				CustomProperties customProperties = null;
				if (this.SectionCount >= 2)
				{
					customProperties = new CustomProperties();
					Section section = (Section)this.Sections[1];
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

		// Token: 0x060007BD RID: 1981 RVA: 0x0001206C File Offset: 0x0001026C
		private void EnsureSection2()
		{
			if (this.SectionCount < 2)
			{
				MutableSection mutableSection = new MutableSection();
				mutableSection.SetFormatID(SectionIDMap.DOCUMENT_SUMMARY_INFORMATION_ID2);
				this.AddSection(mutableSection);
			}
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x0001209A File Offset: 0x0001029A
		public void RemoveCustomProperties()
		{
			if (this.SectionCount >= 2)
			{
				this.Sections.RemoveAt(1);
				return;
			}
			throw new HPSFRuntimeException("Illegal internal format of Document SummaryInformation stream: second section is missing.");
		}

		// Token: 0x0400033F RID: 831
		public static string DEFAULT_STREAM_NAME = "\u0005DocumentSummaryInformation";
	}
}
