using System;
using System.Collections;
using System.IO;
using System.Text;
using NPOI.HPSF.Wellknown;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x020000E1 RID: 225
	[Serializable]
	public class PropertySet
	{
		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000740 RID: 1856 RVA: 0x00010FF3 File Offset: 0x0000F1F3
		// (set) Token: 0x06000741 RID: 1857 RVA: 0x00010FFB File Offset: 0x0000F1FB
		public virtual int ByteOrder
		{
			get
			{
				return this.byteOrder;
			}
			set
			{
				this.byteOrder = value;
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000742 RID: 1858 RVA: 0x00011004 File Offset: 0x0000F204
		// (set) Token: 0x06000743 RID: 1859 RVA: 0x0001100C File Offset: 0x0000F20C
		public virtual int Format
		{
			get
			{
				return this.format;
			}
			set
			{
				this.format = value;
			}
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000744 RID: 1860 RVA: 0x00011015 File Offset: 0x0000F215
		// (set) Token: 0x06000745 RID: 1861 RVA: 0x0001101D File Offset: 0x0000F21D
		public virtual int OSVersion
		{
			get
			{
				return this.osVersion;
			}
			set
			{
				this.osVersion = value;
			}
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000746 RID: 1862 RVA: 0x00011026 File Offset: 0x0000F226
		// (set) Token: 0x06000747 RID: 1863 RVA: 0x0001102E File Offset: 0x0000F22E
		public virtual ClassID ClassID
		{
			get
			{
				return this.classID;
			}
			set
			{
				this.classID = value;
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000748 RID: 1864 RVA: 0x00011037 File Offset: 0x0000F237
		public virtual int SectionCount
		{
			get
			{
				return this.sections.Count;
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000749 RID: 1865 RVA: 0x00011044 File Offset: 0x0000F244
		public virtual IList Sections
		{
			get
			{
				return this.sections;
			}
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x0001104C File Offset: 0x0000F24C
		protected PropertySet()
		{
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x00011054 File Offset: 0x0000F254
		public PropertySet(Stream stream)
		{
			if (PropertySet.IsPropertySetStream(stream))
			{
				int num = (int)(stream.Length - stream.Position);
				byte[] array = new byte[num];
				stream.Read(array, 0, array.Length);
				this.init(array, 0, array.Length);
				return;
			}
			throw new NoPropertySetStreamException("this stream may not be a valid property set stream");
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x000110A7 File Offset: 0x0000F2A7
		public PropertySet(byte[] stream, int offset, int Length)
		{
			if (PropertySet.IsPropertySetStream(stream, offset, Length))
			{
				this.init(stream, offset, Length);
				return;
			}
			throw new NoPropertySetStreamException();
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x000110C8 File Offset: 0x0000F2C8
		public PropertySet(byte[] stream) : this(stream, 0, stream.Length)
		{
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x000110D8 File Offset: 0x0000F2D8
		public static bool IsPropertySetStream(Stream stream)
		{
			int num = 50;
			byte[] array = new byte[num];
			int length = stream.Read(array, 0, (int)Math.Min((long)array.Length, stream.Length - stream.Position));
			bool result = PropertySet.IsPropertySetStream(array, 0, length);
			stream.Seek(0L, SeekOrigin.Begin);
			return result;
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x00011124 File Offset: 0x0000F324
		public static bool IsPropertySetStream(byte[] src, int offset, int Length)
		{
			int @ushort = (int)LittleEndian.GetUShort(src, offset);
			int num = offset + 2;
			byte[] array = new byte[2];
			LittleEndian.PutShort(array, (short)@ushort);
			if (!Arrays.Equals(array, PropertySet.BYTE_ORDER_ASSERTION))
			{
				return false;
			}
			int ushort2 = (int)LittleEndian.GetUShort(src, num);
			num += 2;
			array = new byte[2];
			LittleEndian.PutShort(array, (short)ushort2);
			if (!Arrays.Equals(array, PropertySet.FORMAT_ASSERTION))
			{
				return false;
			}
			LittleEndian.GetUInt(src, offset);
			num += 4;
			new ClassID(src, offset);
			num += ClassID.LENGTH;
			long num2 = (long)((ulong)LittleEndian.GetUInt(src, num));
			num += 4;
			return num2 >= 0L;
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x000111BC File Offset: 0x0000F3BC
		private void init(byte[] src, int offset, int Length)
		{
			this.byteOrder = (int)LittleEndian.GetUShort(src, offset);
			int num = offset + 2;
			this.format = (int)LittleEndian.GetUShort(src, num);
			num += 2;
			this.osVersion = (int)LittleEndian.GetUInt(src, num);
			num += 4;
			this.classID = new ClassID(src, num);
			num += ClassID.LENGTH;
			int @int = LittleEndian.GetInt(src, num);
			num += 4;
			if (@int < 0)
			{
				throw new HPSFRuntimeException("Section count " + @int + " is negative.");
			}
			this.sections = new ArrayList(@int);
			for (int i = 0; i < @int; i++)
			{
				Section value = new Section(src, num);
				num += this.ClassID.Length + 4;
				this.sections.Add(value);
			}
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000751 RID: 1873 RVA: 0x0001127B File Offset: 0x0000F47B
		public virtual bool IsSummaryInformation
		{
			get
			{
				return this.sections.Count > 0 && Arrays.Equals(((Section)this.sections[0]).FormatID.Bytes, SectionIDMap.SUMMARY_INFORMATION_ID);
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000752 RID: 1874 RVA: 0x000112B2 File Offset: 0x0000F4B2
		public virtual bool IsDocumentSummaryInformation
		{
			get
			{
				return this.sections.Count > 0 && Arrays.Equals(((Section)this.sections[0]).FormatID.Bytes, SectionIDMap.DOCUMENT_SUMMARY_INFORMATION_ID1);
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000753 RID: 1875 RVA: 0x000112E9 File Offset: 0x0000F4E9
		public virtual Property[] Properties
		{
			get
			{
				return this.FirstSection.Properties;
			}
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x000112F6 File Offset: 0x0000F4F6
		public virtual object GetProperty(int id)
		{
			return this.FirstSection.GetProperty((long)id);
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x00011305 File Offset: 0x0000F505
		public virtual bool GetPropertyBooleanValue(int id)
		{
			return this.FirstSection.GetPropertyBooleanValue(id);
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x00011313 File Offset: 0x0000F513
		public virtual int GetPropertyIntValue(int id)
		{
			return this.FirstSection.GetPropertyIntValue((long)id);
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000757 RID: 1879 RVA: 0x00011322 File Offset: 0x0000F522
		public virtual bool WasNull
		{
			get
			{
				return this.FirstSection.WasNull;
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000758 RID: 1880 RVA: 0x0001132F File Offset: 0x0000F52F
		public virtual Section FirstSection
		{
			get
			{
				if (this.SectionCount < 1)
				{
					throw new MissingSectionException("Property Set does not contain any sections.");
				}
				return (Section)this.sections[0];
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000759 RID: 1881 RVA: 0x00011358 File Offset: 0x0000F558
		public Section SingleSection
		{
			get
			{
				int sectionCount = this.SectionCount;
				if (sectionCount != 1)
				{
					throw new NoSingleSectionException("Property Set Contains " + sectionCount + " sections.");
				}
				return (Section)this.sections[0];
			}
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x0001139C File Offset: 0x0000F59C
		public override bool Equals(object o)
		{
			if (o == null || !(o is PropertySet))
			{
				return false;
			}
			PropertySet propertySet = (PropertySet)o;
			int num = propertySet.ByteOrder;
			int num2 = this.ByteOrder;
			ClassID classID = propertySet.ClassID;
			ClassID obj = this.ClassID;
			int num3 = propertySet.Format;
			int num4 = this.Format;
			int osversion = propertySet.OSVersion;
			int osversion2 = this.OSVersion;
			int sectionCount = propertySet.SectionCount;
			int sectionCount2 = this.SectionCount;
			return num == num2 && classID.Equals(obj) && num3 == num4 && osversion == osversion2 && sectionCount == sectionCount2 && Util.AreEqual(this.Sections, propertySet.Sections);
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x0001143D File Offset: 0x0000F63D
		public override int GetHashCode()
		{
			throw new InvalidOperationException("FIXME: Not yet implemented.");
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x0001144C File Offset: 0x0000F64C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			int sectionCount = this.SectionCount;
			stringBuilder.Append(base.GetType().Name);
			stringBuilder.Append('[');
			stringBuilder.Append("byteOrder: ");
			stringBuilder.Append(this.ByteOrder);
			stringBuilder.Append(", classID: ");
			stringBuilder.Append(this.ClassID);
			stringBuilder.Append(", format: ");
			stringBuilder.Append(this.Format);
			stringBuilder.Append(", OSVersion: ");
			stringBuilder.Append(this.OSVersion);
			stringBuilder.Append(", sectionCount: ");
			stringBuilder.Append(sectionCount);
			stringBuilder.Append(", sections: [\n");
			IList list = this.Sections;
			for (int i = 0; i < sectionCount; i++)
			{
				stringBuilder.Append(((Section)list[i]).ToString());
			}
			stringBuilder.Append(']');
			stringBuilder.Append(']');
			return stringBuilder.ToString();
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x00011548 File Offset: 0x0000F748
		// Note: this type is marked as 'beforefieldinit'.
		static PropertySet()
		{
			byte[] format_ASSERTION = new byte[2];
			PropertySet.FORMAT_ASSERTION = format_ASSERTION;
		}

		// Token: 0x04000333 RID: 819
		public const int OS_WIN16 = 0;

		// Token: 0x04000334 RID: 820
		public const int OS_MACINTOSH = 1;

		// Token: 0x04000335 RID: 821
		public const int OS_WIN32 = 2;

		// Token: 0x04000336 RID: 822
		protected static byte[] BYTE_ORDER_ASSERTION = new byte[]
		{
			254,
			byte.MaxValue
		};

		// Token: 0x04000337 RID: 823
		protected int byteOrder;

		// Token: 0x04000338 RID: 824
		protected static byte[] FORMAT_ASSERTION;

		// Token: 0x04000339 RID: 825
		protected int format;

		// Token: 0x0400033A RID: 826
		protected int osVersion;

		// Token: 0x0400033B RID: 827
		protected ClassID classID;

		// Token: 0x0400033C RID: 828
		protected IList sections;
	}
}
