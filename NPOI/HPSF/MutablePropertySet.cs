using System;
using System.Collections.Generic;
using System.IO;
using NPOI.POIFS.FileSystem;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x02000144 RID: 324
	[Serializable]
	public class MutablePropertySet : PropertySet
	{
		// Token: 0x0600091B RID: 2331 RVA: 0x000250F0 File Offset: 0x000232F0
		public MutablePropertySet()
		{
			this.byteOrder = LittleEndian.GetUShort(PropertySet.BYTE_ORDER_ASSERTION);
			this.format = LittleEndian.GetUShort(PropertySet.FORMAT_ASSERTION);
			this.osVersion = 133636;
			this.classID = new ClassID();
			this.sections = new List<Section>();
			this.sections.Add(new MutableSection());
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x00025170 File Offset: 0x00023370
		public MutablePropertySet(PropertySet ps)
		{
			this.byteOrder = ps.ByteOrder;
			this.format = ps.Format;
			this.osVersion = ps.OSVersion;
			this.ClassID = ps.ClassID;
			this.ClearSections();
			if (this.sections == null)
			{
				this.sections = new List<Section>();
			}
			foreach (Section s in ps.Sections)
			{
				MutableSection section = new MutableSection(s);
				this.AddSection(section);
			}
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x0600091D RID: 2333 RVA: 0x00025238 File Offset: 0x00023438
		// (set) Token: 0x0600091E RID: 2334 RVA: 0x00025240 File Offset: 0x00023440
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

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000920 RID: 2336 RVA: 0x00025252 File Offset: 0x00023452
		// (set) Token: 0x0600091F RID: 2335 RVA: 0x00025249 File Offset: 0x00023449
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

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000922 RID: 2338 RVA: 0x00025263 File Offset: 0x00023463
		// (set) Token: 0x06000921 RID: 2337 RVA: 0x0002525A File Offset: 0x0002345A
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

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000924 RID: 2340 RVA: 0x00025274 File Offset: 0x00023474
		// (set) Token: 0x06000923 RID: 2339 RVA: 0x0002526B File Offset: 0x0002346B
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

		// Token: 0x06000925 RID: 2341 RVA: 0x0002527C File Offset: 0x0002347C
		public virtual void ClearSections()
		{
			this.sections = null;
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x00025285 File Offset: 0x00023485
		public virtual void AddSection(Section section)
		{
			if (this.sections == null)
			{
				this.sections = new List<Section>();
			}
			this.sections.Add(section);
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x000252A8 File Offset: 0x000234A8
		public virtual void Write(Stream out1)
		{
			int count = this.sections.Count;
			int num = 0;
			num += TypeWriter.WriteToStream(out1, (short)this.ByteOrder);
			num += TypeWriter.WriteToStream(out1, (short)this.Format);
			num += TypeWriter.WriteToStream(out1, this.OSVersion);
			num += TypeWriter.WriteToStream(out1, this.ClassID);
			num += TypeWriter.WriteToStream(out1, count);
			int num2 = this.OFFSET_HEADER;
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
			out1.Close();
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x000253C8 File Offset: 0x000235C8
		public virtual Stream ToInputStream()
		{
			Stream result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				try
				{
					this.Write(memoryStream);
					memoryStream.Flush();
				}
				finally
				{
					memoryStream.Close();
				}
				byte[] buffer = memoryStream.ToArray();
				result = new MemoryStream(buffer);
			}
			return result;
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x00025428 File Offset: 0x00023628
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
			dir.CreateDocument(name, this.ToInputStream());
		}

		// Token: 0x040006EC RID: 1772
		private int OFFSET_HEADER = PropertySet.BYTE_ORDER_ASSERTION.Length + PropertySet.FORMAT_ASSERTION.Length + 4 + 16 + 4;
	}
}
