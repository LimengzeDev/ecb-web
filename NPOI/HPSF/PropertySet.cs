using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using NPOI.HPSF.Wellknown;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x02000143 RID: 323
	[Serializable]
	public class PropertySet
	{
		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x060008FD RID: 2301 RVA: 0x00024B3D File Offset: 0x00022D3D
		// (set) Token: 0x060008FE RID: 2302 RVA: 0x00024B45 File Offset: 0x00022D45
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

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x060008FF RID: 2303 RVA: 0x00024B4E File Offset: 0x00022D4E
		// (set) Token: 0x06000900 RID: 2304 RVA: 0x00024B56 File Offset: 0x00022D56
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

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000901 RID: 2305 RVA: 0x00024B5F File Offset: 0x00022D5F
		// (set) Token: 0x06000902 RID: 2306 RVA: 0x00024B67 File Offset: 0x00022D67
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

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000903 RID: 2307 RVA: 0x00024B70 File Offset: 0x00022D70
		// (set) Token: 0x06000904 RID: 2308 RVA: 0x00024B78 File Offset: 0x00022D78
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

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000905 RID: 2309 RVA: 0x00024B81 File Offset: 0x00022D81
		public virtual int SectionCount
		{
			get
			{
				return this.sections.Count;
			}
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000906 RID: 2310 RVA: 0x00024B8E File Offset: 0x00022D8E
		public virtual List<Section> Sections
		{
			get
			{
				return this.sections;
			}
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x00024B96 File Offset: 0x00022D96
		protected PropertySet()
		{
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x00024BA0 File Offset: 0x00022DA0
		public PropertySet(Stream stream)
		{
			if (PropertySet.IsPropertySetStream(stream))
			{
				int num = (stream as ByteArrayInputStream).Available();
				byte[] array = new byte[num];
				stream.Read(array, 0, array.Length);
				this.init(array, 0, array.Length);
				return;
			}
			throw new NoPropertySetStreamException("this stream may not be a valid property set stream");
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x00024BF0 File Offset: 0x00022DF0
		public PropertySet(byte[] stream, int offset, int Length)
		{
			if (PropertySet.IsPropertySetStream(stream, offset, Length))
			{
				this.init(stream, offset, Length);
				return;
			}
			throw new NoPropertySetStreamException();
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x00024C11 File Offset: 0x00022E11
		public PropertySet(byte[] stream) : this(stream, 0, stream.Length)
		{
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x00024C20 File Offset: 0x00022E20
		public static bool IsPropertySetStream(Stream stream)
		{
			ByteArrayInputStream byteArrayInputStream = stream as ByteArrayInputStream;
			int num = 50;
			if (byteArrayInputStream == null || !byteArrayInputStream.MarkSupported())
			{
				throw new MarkUnsupportedException(stream.GetType().Name);
			}
			byteArrayInputStream.Mark(num);
			byte[] array = new byte[num];
			int length = stream.Read(array, 0, Math.Min(array.Length, byteArrayInputStream.Available()));
			bool result = PropertySet.IsPropertySetStream(array, 0, length);
			byteArrayInputStream.Reset();
			return result;
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x00024C8C File Offset: 0x00022E8C
		public static bool IsPropertySetStream(byte[] src, int offset, int Length)
		{
			int @ushort = LittleEndian.GetUShort(src, offset);
			int num = offset + 2;
			byte[] array = new byte[2];
			LittleEndian.PutShort(array, 0, (short)@ushort);
			if (!Arrays.Equals(array, PropertySet.BYTE_ORDER_ASSERTION))
			{
				return false;
			}
			int ushort2 = LittleEndian.GetUShort(src, num);
			num += 2;
			array = new byte[2];
			LittleEndian.PutShort(array, 0, (short)ushort2);
			if (!Arrays.Equals(array, PropertySet.FORMAT_ASSERTION))
			{
				return false;
			}
			LittleEndian.GetUInt(src, offset);
			num += 4;
			new ClassID(src, offset);
			num += 16;
			long @uint = LittleEndian.GetUInt(src, num);
			num += 4;
			return @uint >= 0L;
		}

		// Token: 0x0600090D RID: 2317 RVA: 0x00024D20 File Offset: 0x00022F20
		private void init(byte[] src, int offset, int Length)
		{
			this.byteOrder = LittleEndian.GetUShort(src, offset);
			int num = offset + 2;
			this.format = LittleEndian.GetUShort(src, num);
			num += 2;
			this.osVersion = (int)LittleEndian.GetUInt(src, num);
			num += 4;
			this.classID = new ClassID(src, num);
			num += 16;
			int @int = LittleEndian.GetInt(src, num);
			num += 4;
			if (@int < 0)
			{
				throw new HPSFRuntimeException("Section count " + @int + " is negative.");
			}
			this.sections = new List<Section>(@int);
			for (int i = 0; i < @int; i++)
			{
				Section item = new Section(src, num);
				num += this.ClassID.Length + 4;
				this.sections.Add(item);
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x0600090E RID: 2318 RVA: 0x00024DDC File Offset: 0x00022FDC
		public virtual bool IsSummaryInformation
		{
			get
			{
				return this.sections.Count > 0 && Arrays.Equals(this.sections[0].FormatID.Bytes, SectionIDMap.SUMMARY_INFORMATION_ID);
			}
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x0600090F RID: 2319 RVA: 0x00024E0E File Offset: 0x0002300E
		public virtual bool IsDocumentSummaryInformation
		{
			get
			{
				return this.sections.Count > 0 && Arrays.Equals(this.sections[0].FormatID.Bytes, SectionIDMap.DOCUMENT_SUMMARY_INFORMATION_ID1);
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000910 RID: 2320 RVA: 0x00024E40 File Offset: 0x00023040
		public virtual Property[] Properties
		{
			get
			{
				return this.FirstSection.Properties;
			}
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x00024E4D File Offset: 0x0002304D
		public virtual object GetProperty(int id)
		{
			return this.FirstSection.GetProperty((long)id);
		}

		// Token: 0x06000912 RID: 2322 RVA: 0x00024E5C File Offset: 0x0002305C
		public virtual bool GetPropertyBooleanValue(int id)
		{
			return this.FirstSection.GetPropertyBooleanValue(id);
		}

		// Token: 0x06000913 RID: 2323 RVA: 0x00024E6A File Offset: 0x0002306A
		public virtual int GetPropertyIntValue(int id)
		{
			return this.FirstSection.GetPropertyIntValue((long)id);
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000914 RID: 2324 RVA: 0x00024E79 File Offset: 0x00023079
		public virtual bool WasNull
		{
			get
			{
				return this.FirstSection.WasNull;
			}
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000915 RID: 2325 RVA: 0x00024E86 File Offset: 0x00023086
		public virtual Section FirstSection
		{
			get
			{
				if (this.SectionCount < 1)
				{
					throw new MissingSectionException("Property Set does not contain any sections.");
				}
				return this.sections[0];
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000916 RID: 2326 RVA: 0x00024EA8 File Offset: 0x000230A8
		public Section SingleSection
		{
			get
			{
				int sectionCount = this.SectionCount;
				if (sectionCount != 1)
				{
					throw new NoSingleSectionException("Property Set Contains " + sectionCount + " sections.");
				}
				return this.sections[0];
			}
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x00024EE8 File Offset: 0x000230E8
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

		// Token: 0x06000918 RID: 2328 RVA: 0x00024F89 File Offset: 0x00023189
		public override int GetHashCode()
		{
			throw new InvalidOperationException("FIXME: Not yet implemented.");
		}

		// Token: 0x06000919 RID: 2329 RVA: 0x00024F98 File Offset: 0x00023198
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
			foreach (Section section in this.Sections)
			{
				stringBuilder.Append(section.ToString());
			}
			stringBuilder.Append(']');
			stringBuilder.Append(']');
			return stringBuilder.ToString();
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x000250B8 File Offset: 0x000232B8
		// Note: this type is marked as 'beforefieldinit'.
		static PropertySet()
		{
			byte[] format_ASSERTION = new byte[2];
			PropertySet.FORMAT_ASSERTION = format_ASSERTION;
		}

		// Token: 0x040006E2 RID: 1762
		public const int OS_WIN16 = 0;

		// Token: 0x040006E3 RID: 1763
		public const int OS_MACINTOSH = 1;

		// Token: 0x040006E4 RID: 1764
		public const int OS_WIN32 = 2;

		// Token: 0x040006E5 RID: 1765
		protected static byte[] BYTE_ORDER_ASSERTION = new byte[]
		{
			254,
			byte.MaxValue
		};

		// Token: 0x040006E6 RID: 1766
		protected int byteOrder;

		// Token: 0x040006E7 RID: 1767
		protected static byte[] FORMAT_ASSERTION;

		// Token: 0x040006E8 RID: 1768
		protected int format;

		// Token: 0x040006E9 RID: 1769
		protected int osVersion;

		// Token: 0x040006EA RID: 1770
		[NonSerialized]
		protected ClassID classID;

		// Token: 0x040006EB RID: 1771
		protected List<Section> sections;
	}
}
