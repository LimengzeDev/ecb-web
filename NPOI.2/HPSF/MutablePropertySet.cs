using System;
using System.Collections;
using System.IO;
using NPOI.POIFS.FileSystem;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x020000E2 RID: 226
	[Serializable]
	public class MutablePropertySet : PropertySet
	{
		// Token: 0x0600075E RID: 1886 RVA: 0x00011580 File Offset: 0x0000F780
		public MutablePropertySet()
		{
			this.byteOrder = (int)LittleEndian.GetUShort(PropertySet.BYTE_ORDER_ASSERTION);
			this.format = (int)LittleEndian.GetUShort(PropertySet.FORMAT_ASSERTION);
			this.osVersion = 133636;
			this.classID = new ClassID();
			this.sections = new ArrayList();
			this.sections.Add(new MutableSection());
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x00011604 File Offset: 0x0000F804
		public MutablePropertySet(PropertySet ps)
		{
			this.byteOrder = ps.ByteOrder;
			this.format = ps.Format;
			this.osVersion = ps.OSVersion;
			this.ClassID = ps.ClassID;
			this.ClearSections();
			if (this.sections == null)
			{
				this.sections = new ArrayList();
			}
			foreach (object obj in ps.Sections)
			{
				MutableSection section = new MutableSection((Section)obj);
				this.AddSection(section);
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000760 RID: 1888 RVA: 0x000116AD File Offset: 0x0000F8AD
		// (set) Token: 0x06000761 RID: 1889 RVA: 0x000116B5 File Offset: 0x0000F8B5
		public override int ByteOrder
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

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000763 RID: 1891 RVA: 0x000116C7 File Offset: 0x0000F8C7
		// (set) Token: 0x06000762 RID: 1890 RVA: 0x000116BE File Offset: 0x0000F8BE
		public override int Format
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

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000765 RID: 1893 RVA: 0x000116D8 File Offset: 0x0000F8D8
		// (set) Token: 0x06000764 RID: 1892 RVA: 0x000116CF File Offset: 0x0000F8CF
		public override int OSVersion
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

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000767 RID: 1895 RVA: 0x000116E9 File Offset: 0x0000F8E9
		// (set) Token: 0x06000766 RID: 1894 RVA: 0x000116E0 File Offset: 0x0000F8E0
		public override ClassID ClassID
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

		// Token: 0x06000768 RID: 1896 RVA: 0x000116F1 File Offset: 0x0000F8F1
		public virtual void ClearSections()
		{
			this.sections = null;
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x000116FA File Offset: 0x0000F8FA
		public virtual void AddSection(Section section)
		{
			if (this.sections == null)
			{
				this.sections = new ArrayList();
			}
			this.sections.Add(section);
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x0001171C File Offset: 0x0000F91C
		public virtual void Write(Stream out1)
		{
			int count = this.sections.Count;
			int num = 0;
			num += TypeWriter.WriteToStream(out1, (short)this.ByteOrder);
			num += TypeWriter.WriteToStream(out1, (short)this.Format);
			num += TypeWriter.WriteToStream(out1, this.OSVersion);
			num += TypeWriter.WriteToStream(out1, this.ClassID);
			num += TypeWriter.WriteToStream(out1, count);
			int num2 = this.OFFSet_HEADER;
			num2 += count * (this.ClassID.Length + 4);
			int num3 = num2;
			foreach (object obj in this.sections)
			{
				MutableSection mutableSection = (MutableSection)obj;
				if (mutableSection.FormatID == null)
				{
					throw new NoFormatIDException();
				}
				num += TypeWriter.WriteToStream(out1, mutableSection.FormatID);
				num += TypeWriter.WriteUIntToStream(out1, (uint)num2);
				num2 += mutableSection.Size;
			}
			num2 = num3;
			foreach (object obj2 in this.sections)
			{
				MutableSection mutableSection2 = (MutableSection)obj2;
				num2 += mutableSection2.Write(out1);
			}
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x0001182C File Offset: 0x0000FA2C
		public virtual Stream GetStream()
		{
			MemoryStream memoryStream = new MemoryStream();
			this.Write(memoryStream);
			memoryStream.Position = 0L;
			return memoryStream;
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x00011850 File Offset: 0x0000FA50
		public virtual Stream ToStream()
		{
			MemoryStream memoryStream = new MemoryStream();
			this.Write(memoryStream);
			memoryStream.Close();
			byte[] buffer = memoryStream.ToArray();
			return new MemoryStream(buffer);
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x00011880 File Offset: 0x0000FA80
		public virtual void Write(DirectoryEntry dir, string name)
		{
			try
			{
				Entry entry = dir.GetEntry(name);
				entry.Delete();
			}
			catch (FileNotFoundException)
			{
			}
			dir.CreateDocument(name, this.GetStream());
		}

		// Token: 0x0400033D RID: 829
		private int OFFSet_HEADER = PropertySet.BYTE_ORDER_ASSERTION.Length + PropertySet.FORMAT_ASSERTION.Length + 4 + ClassID.LENGTH + 4;
	}
}
