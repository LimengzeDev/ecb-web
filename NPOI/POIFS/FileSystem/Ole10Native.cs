using System;
using System.IO;
using System.Text;
using NPOI.Util;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x02000310 RID: 784
	public class Ole10Native
	{
		// Token: 0x06001DA7 RID: 7591 RVA: 0x00067787 File Offset: 0x00065987
		public static Ole10Native CreateFromEmbeddedOleObject(POIFSFileSystem poifs)
		{
			return Ole10Native.CreateFromEmbeddedOleObject(poifs.Root);
		}

		// Token: 0x06001DA8 RID: 7592 RVA: 0x00067794 File Offset: 0x00065994
		public static Ole10Native CreateFromEmbeddedOleObject(DirectoryNode directory)
		{
			try
			{
				directory.GetEntry("\u0001Ole10ItemName");
			}
			catch (FileNotFoundException)
			{
			}
			DocumentEntry documentEntry = (DocumentEntry)directory.GetEntry(Ole10Native.OLE10_NATIVE);
			byte[] array = new byte[documentEntry.Size];
			directory.CreateDocumentInputStream(documentEntry).Read(array);
			return new Ole10Native(array, 0);
		}

		// Token: 0x06001DA9 RID: 7593 RVA: 0x000677F4 File Offset: 0x000659F4
		public Ole10Native(string label, string filename, string command, byte[] data)
		{
			this.Label = label;
			this.FileName = filename;
			this.Command = command;
			this.DataBuffer = data;
			this.mode = Ole10Native.EncodingMode.parsed;
		}

		// Token: 0x06001DAA RID: 7594 RVA: 0x0006782E File Offset: 0x00065A2E
		[Obsolete("parameter plain is ignored, use {@link #Ole10Native(byte[],int)}")]
		public Ole10Native(byte[] data, int offset, bool plain) : this(data, offset)
		{
		}

		// Token: 0x06001DAB RID: 7595 RVA: 0x00067838 File Offset: 0x00065A38
		public Ole10Native(byte[] data, int offset)
		{
			if (data.Length < offset + 2)
			{
				throw new Ole10NativeException("data is too small");
			}
			this.totalSize = LittleEndian.GetInt(data, offset);
			int num = offset + 4;
			this.mode = Ole10Native.EncodingMode.unparsed;
			if (LittleEndian.GetShort(data, num) == 2)
			{
				if (char.IsControl((char)data[num + 2]))
				{
					this.mode = Ole10Native.EncodingMode.compact;
				}
				else
				{
					this.mode = Ole10Native.EncodingMode.parsed;
				}
			}
			int num2 = 0;
			switch (this.mode)
			{
			case Ole10Native.EncodingMode.parsed:
			{
				this.flags1 = LittleEndian.GetShort(data, num);
				num += 2;
				int num3 = Ole10Native.GetStringLength(data, num);
				this.label = StringUtil.GetFromCompressedUnicode(data, num, num3 - 1);
				num += num3;
				num3 = Ole10Native.GetStringLength(data, num);
				this.fileName = StringUtil.GetFromCompressedUnicode(data, num, num3 - 1);
				num += num3;
				this.flags2 = LittleEndian.GetShort(data, num);
				num += 2;
				this.unknown1 = LittleEndian.GetShort(data, num);
				num += 2;
				num3 = LittleEndian.GetInt(data, num);
				num += 4;
				this.command = StringUtil.GetFromCompressedUnicode(data, num, num3 - 1);
				num += num3;
				if (this.totalSize < num)
				{
					throw new Ole10NativeException("Invalid Ole10Native");
				}
				num2 = LittleEndian.GetInt(data, num);
				num += 4;
				if (num2 < 0 || this.totalSize - (num - 4) < num2)
				{
					throw new Ole10NativeException("Invalid Ole10Native");
				}
				break;
			}
			case Ole10Native.EncodingMode.unparsed:
				num2 = this.totalSize;
				break;
			case Ole10Native.EncodingMode.compact:
				this.flags1 = LittleEndian.GetShort(data, num);
				num += 2;
				num2 = this.totalSize - 2;
				break;
			}
			this.dataBuffer = new byte[num2];
			Array.Copy(data, num, this.dataBuffer, 0, num2);
			num += num2;
		}

		// Token: 0x06001DAC RID: 7596 RVA: 0x000679D8 File Offset: 0x00065BD8
		private static int GetStringLength(byte[] data, int ofs)
		{
			int num = 0;
			while (num + ofs < data.Length && data[ofs + num] != 0)
			{
				num++;
			}
			return num + 1;
		}

		// Token: 0x170008A9 RID: 2217
		// (get) Token: 0x06001DAD RID: 7597 RVA: 0x00067A01 File Offset: 0x00065C01
		public int TotalSize
		{
			get
			{
				return this.totalSize;
			}
		}

		// Token: 0x170008AA RID: 2218
		// (get) Token: 0x06001DAE RID: 7598 RVA: 0x00067A09 File Offset: 0x00065C09
		// (set) Token: 0x06001DAF RID: 7599 RVA: 0x00067A11 File Offset: 0x00065C11
		public short Flags1
		{
			get
			{
				return this.flags1;
			}
			set
			{
				this.flags1 = value;
			}
		}

		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x06001DB0 RID: 7600 RVA: 0x00067A1A File Offset: 0x00065C1A
		// (set) Token: 0x06001DB1 RID: 7601 RVA: 0x00067A22 File Offset: 0x00065C22
		public string Label
		{
			get
			{
				return this.label;
			}
			set
			{
				this.label = value;
			}
		}

		// Token: 0x170008AC RID: 2220
		// (get) Token: 0x06001DB2 RID: 7602 RVA: 0x00067A2B File Offset: 0x00065C2B
		// (set) Token: 0x06001DB3 RID: 7603 RVA: 0x00067A33 File Offset: 0x00065C33
		public string FileName
		{
			get
			{
				return this.fileName;
			}
			set
			{
				this.fileName = value;
			}
		}

		// Token: 0x170008AD RID: 2221
		// (get) Token: 0x06001DB4 RID: 7604 RVA: 0x00067A3C File Offset: 0x00065C3C
		// (set) Token: 0x06001DB5 RID: 7605 RVA: 0x00067A44 File Offset: 0x00065C44
		public short Flags2
		{
			get
			{
				return this.flags2;
			}
			set
			{
				this.flags2 = value;
			}
		}

		// Token: 0x170008AE RID: 2222
		// (get) Token: 0x06001DB6 RID: 7606 RVA: 0x00067A4D File Offset: 0x00065C4D
		// (set) Token: 0x06001DB7 RID: 7607 RVA: 0x00067A55 File Offset: 0x00065C55
		public short Unknown1
		{
			get
			{
				return this.unknown1;
			}
			set
			{
				this.unknown1 = value;
			}
		}

		// Token: 0x170008AF RID: 2223
		// (get) Token: 0x06001DB8 RID: 7608 RVA: 0x00067A5E File Offset: 0x00065C5E
		// (set) Token: 0x06001DB9 RID: 7609 RVA: 0x00067A66 File Offset: 0x00065C66
		public string Command
		{
			get
			{
				return this.command;
			}
			set
			{
				this.command = value;
			}
		}

		// Token: 0x170008B0 RID: 2224
		// (get) Token: 0x06001DBA RID: 7610 RVA: 0x00067A6F File Offset: 0x00065C6F
		public int DataSize
		{
			get
			{
				return this.dataBuffer.Length;
			}
		}

		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x06001DBB RID: 7611 RVA: 0x00067A79 File Offset: 0x00065C79
		// (set) Token: 0x06001DBC RID: 7612 RVA: 0x00067A81 File Offset: 0x00065C81
		public byte[] DataBuffer
		{
			get
			{
				return this.dataBuffer;
			}
			set
			{
				this.dataBuffer = value;
			}
		}

		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x06001DBD RID: 7613 RVA: 0x00067A8A File Offset: 0x00065C8A
		// (set) Token: 0x06001DBE RID: 7614 RVA: 0x00067A92 File Offset: 0x00065C92
		public short Flags3
		{
			get
			{
				return this.flags3;
			}
			set
			{
				this.flags3 = value;
			}
		}

		// Token: 0x06001DBF RID: 7615 RVA: 0x00067A9C File Offset: 0x00065C9C
		public void WriteOut(Stream out1)
		{
			LittleEndianOutputStream littleEndianOutputStream = new LittleEndianOutputStream(out1);
			switch (this.mode)
			{
			case Ole10Native.EncodingMode.parsed:
			{
				MemoryStream memoryStream = new MemoryStream();
				LittleEndianOutputStream littleEndianOutputStream2 = new LittleEndianOutputStream(memoryStream);
				littleEndianOutputStream2.WriteShort((int)this.Flags1);
				littleEndianOutputStream2.Write(Encoding.GetEncoding(Ole10Native.ISO1).GetBytes(this.Label));
				littleEndianOutputStream2.WriteByte(0);
				littleEndianOutputStream2.Write(Encoding.GetEncoding(Ole10Native.ISO1).GetBytes(this.FileName));
				littleEndianOutputStream2.WriteByte(0);
				littleEndianOutputStream2.WriteShort((int)this.Flags2);
				littleEndianOutputStream2.WriteShort((int)this.Unknown1);
				littleEndianOutputStream2.WriteInt(this.Command.Length + 1);
				littleEndianOutputStream2.Write(Encoding.GetEncoding(Ole10Native.ISO1).GetBytes(this.Command));
				littleEndianOutputStream2.WriteByte(0);
				littleEndianOutputStream2.WriteInt(this.DataSize);
				littleEndianOutputStream2.Write(this.DataBuffer);
				littleEndianOutputStream2.WriteShort((int)this.Flags3);
				littleEndianOutputStream.WriteInt((int)memoryStream.Length);
				memoryStream.WriteTo(out1);
				return;
			}
			case Ole10Native.EncodingMode.compact:
				littleEndianOutputStream.WriteInt(this.DataSize + 2);
				littleEndianOutputStream.WriteShort((int)this.Flags1);
				out1.Write(this.DataBuffer, 0, this.DataBuffer.Length);
				return;
			}
			littleEndianOutputStream.WriteInt(this.DataSize);
			out1.Write(this.DataBuffer, 0, this.DataBuffer.Length);
		}

		// Token: 0x040010AA RID: 4266
		public static string OLE10_NATIVE = "\u0001Ole10Native";

		// Token: 0x040010AB RID: 4267
		protected static string ISO1 = "ISO-8859-1";

		// Token: 0x040010AC RID: 4268
		private int totalSize;

		// Token: 0x040010AD RID: 4269
		private short flags1 = 2;

		// Token: 0x040010AE RID: 4270
		private string label;

		// Token: 0x040010AF RID: 4271
		private string fileName;

		// Token: 0x040010B0 RID: 4272
		private short flags2;

		// Token: 0x040010B1 RID: 4273
		private short unknown1 = 3;

		// Token: 0x040010B2 RID: 4274
		private string command;

		// Token: 0x040010B3 RID: 4275
		private byte[] dataBuffer;

		// Token: 0x040010B4 RID: 4276
		private short flags3;

		// Token: 0x040010B5 RID: 4277
		private Ole10Native.EncodingMode mode;

		// Token: 0x02000311 RID: 785
		private enum EncodingMode
		{
			// Token: 0x040010B7 RID: 4279
			parsed,
			// Token: 0x040010B8 RID: 4280
			unparsed,
			// Token: 0x040010B9 RID: 4281
			compact
		}
	}
}
