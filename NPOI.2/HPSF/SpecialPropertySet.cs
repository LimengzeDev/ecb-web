using System;
using System.Collections;
using System.IO;
using NPOI.HPSF.Wellknown;
using NPOI.POIFS.FileSystem;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x020000E3 RID: 227
	[Serializable]
	public abstract class SpecialPropertySet : MutablePropertySet
	{
		// Token: 0x1700027C RID: 636
		// (get) Token: 0x0600076E RID: 1902
		public abstract PropertyIDMap PropertySetIDMap { get; }

		// Token: 0x0600076F RID: 1903 RVA: 0x000118C0 File Offset: 0x0000FAC0
		public SpecialPropertySet(PropertySet ps)
		{
			this.delegate1 = new MutablePropertySet(ps);
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x000118D4 File Offset: 0x0000FAD4
		public SpecialPropertySet(MutablePropertySet ps)
		{
			this.delegate1 = ps;
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000771 RID: 1905 RVA: 0x000118E3 File Offset: 0x0000FAE3
		// (set) Token: 0x06000772 RID: 1906 RVA: 0x000118F0 File Offset: 0x0000FAF0
		public override int ByteOrder
		{
			get
			{
				return this.delegate1.ByteOrder;
			}
			set
			{
				this.delegate1.ByteOrder = value;
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000773 RID: 1907 RVA: 0x000118FE File Offset: 0x0000FAFE
		// (set) Token: 0x06000774 RID: 1908 RVA: 0x0001190B File Offset: 0x0000FB0B
		public override int Format
		{
			get
			{
				return this.delegate1.Format;
			}
			set
			{
				this.delegate1.Format = value;
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000775 RID: 1909 RVA: 0x00011919 File Offset: 0x0000FB19
		// (set) Token: 0x06000776 RID: 1910 RVA: 0x00011926 File Offset: 0x0000FB26
		public override ClassID ClassID
		{
			get
			{
				return this.delegate1.ClassID;
			}
			set
			{
				this.delegate1.ClassID = value;
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000777 RID: 1911 RVA: 0x00011934 File Offset: 0x0000FB34
		public override int SectionCount
		{
			get
			{
				return this.delegate1.SectionCount;
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000778 RID: 1912 RVA: 0x00011941 File Offset: 0x0000FB41
		public override IList Sections
		{
			get
			{
				return this.delegate1.Sections;
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000779 RID: 1913 RVA: 0x0001194E File Offset: 0x0000FB4E
		public override bool IsSummaryInformation
		{
			get
			{
				return this.delegate1.IsSummaryInformation;
			}
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x0001195B File Offset: 0x0000FB5B
		public override Stream ToStream()
		{
			return this.delegate1.ToStream();
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x0600077B RID: 1915 RVA: 0x00011968 File Offset: 0x0000FB68
		public override bool IsDocumentSummaryInformation
		{
			get
			{
				return this.delegate1.IsDocumentSummaryInformation;
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x0600077C RID: 1916 RVA: 0x00011975 File Offset: 0x0000FB75
		public override Section FirstSection
		{
			get
			{
				return this.delegate1.FirstSection;
			}
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x00011982 File Offset: 0x0000FB82
		public override void AddSection(Section section)
		{
			this.delegate1.AddSection(section);
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x00011990 File Offset: 0x0000FB90
		public override void ClearSections()
		{
			this.delegate1.ClearSections();
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000780 RID: 1920 RVA: 0x000119AB File Offset: 0x0000FBAB
		// (set) Token: 0x0600077F RID: 1919 RVA: 0x0001199D File Offset: 0x0000FB9D
		public override int OSVersion
		{
			get
			{
				return this.delegate1.OSVersion;
			}
			set
			{
				this.delegate1.OSVersion = value;
			}
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x000119B8 File Offset: 0x0000FBB8
		public override Stream GetStream()
		{
			return this.delegate1.GetStream();
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x000119C5 File Offset: 0x0000FBC5
		public override void Write(DirectoryEntry dir, string name)
		{
			this.delegate1.Write(dir, name);
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x000119D4 File Offset: 0x0000FBD4
		public override void Write(Stream out1)
		{
			this.delegate1.Write(out1);
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x000119E2 File Offset: 0x0000FBE2
		public override bool Equals(object o)
		{
			return this.delegate1.Equals(o);
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000785 RID: 1925 RVA: 0x000119F0 File Offset: 0x0000FBF0
		public override Property[] Properties
		{
			get
			{
				return this.delegate1.Properties;
			}
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x000119FD File Offset: 0x0000FBFD
		public override object GetProperty(int id)
		{
			return this.delegate1.GetProperty(id);
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x00011A0B File Offset: 0x0000FC0B
		public override bool GetPropertyBooleanValue(int id)
		{
			return this.delegate1.GetPropertyBooleanValue(id);
		}

		// Token: 0x06000788 RID: 1928 RVA: 0x00011A19 File Offset: 0x0000FC19
		public override int GetPropertyIntValue(int id)
		{
			return this.delegate1.GetPropertyIntValue(id);
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x00011A27 File Offset: 0x0000FC27
		public override int GetHashCode()
		{
			return this.delegate1.GetHashCode();
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x00011A34 File Offset: 0x0000FC34
		public override string ToString()
		{
			return this.delegate1.ToString();
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x0600078B RID: 1931 RVA: 0x00011A41 File Offset: 0x0000FC41
		public override bool WasNull
		{
			get
			{
				return this.delegate1.WasNull;
			}
		}

		// Token: 0x0400033E RID: 830
		private MutablePropertySet delegate1;
	}
}
