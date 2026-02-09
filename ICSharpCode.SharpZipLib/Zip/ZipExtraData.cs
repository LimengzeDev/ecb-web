using System;
using System.IO;

namespace ICSharpCode.SharpZipLib.Zip
{
	// Token: 0x0200005E RID: 94
	public sealed class ZipExtraData : IDisposable
	{
		// Token: 0x06000393 RID: 915 RVA: 0x00014118 File Offset: 0x00013118
		public ZipExtraData()
		{
			this.Clear();
		}

		// Token: 0x06000394 RID: 916 RVA: 0x00014134 File Offset: 0x00013134
		public ZipExtraData(byte[] data)
		{
			if (data == null)
			{
				this._data = new byte[0];
				return;
			}
			this._data = data;
		}

		// Token: 0x06000395 RID: 917 RVA: 0x00014160 File Offset: 0x00013160
		public byte[] GetEntryData()
		{
			if (this.Length > 65535)
			{
				throw new ZipException("Data exceeds maximum length");
			}
			return (byte[])this._data.Clone();
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00014198 File Offset: 0x00013198
		public void Clear()
		{
			if (this._data == null || this._data.Length != 0)
			{
				this._data = new byte[0];
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000397 RID: 919 RVA: 0x000141C4 File Offset: 0x000131C4
		public int Length
		{
			get
			{
				return this._data.Length;
			}
		}

		// Token: 0x06000398 RID: 920 RVA: 0x000141DC File Offset: 0x000131DC
		public Stream GetStreamForTag(int tag)
		{
			Stream result = null;
			if (this.Find(tag))
			{
				result = new MemoryStream(this._data, this._index, this._readValueLength, false);
			}
			return result;
		}

		// Token: 0x06000399 RID: 921 RVA: 0x00014210 File Offset: 0x00013210
		private ITaggedData GetData(short tag)
		{
			ITaggedData result = null;
			if (this.Find((int)tag))
			{
				result = ZipExtraData.Create(tag, this._data, this._readValueStart, this._readValueLength);
			}
			return result;
		}

		// Token: 0x0600039A RID: 922 RVA: 0x00014244 File Offset: 0x00013244
		private static ITaggedData Create(short tag, byte[] data, int offset, int count)
		{
			ITaggedData taggedData;
			if (tag != 10)
			{
				if (tag != 21589)
				{
					taggedData = new RawTaggedData(tag);
				}
				else
				{
					taggedData = new ExtendedUnixData();
				}
			}
			else
			{
				taggedData = new NTTaggedData();
			}
			taggedData.SetData(data, offset, count);
			return taggedData;
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x0600039B RID: 923 RVA: 0x00014288 File Offset: 0x00013288
		public int ValueLength
		{
			get
			{
				return this._readValueLength;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600039C RID: 924 RVA: 0x0001429C File Offset: 0x0001329C
		public int CurrentReadIndex
		{
			get
			{
				return this._index;
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600039D RID: 925 RVA: 0x000142B0 File Offset: 0x000132B0
		public int UnreadCount
		{
			get
			{
				if (this._readValueStart > this._data.Length || this._readValueStart < 4)
				{
					throw new ZipException("Find must be called before calling a Read method");
				}
				return this._readValueStart + this._readValueLength - this._index;
			}
		}

		// Token: 0x0600039E RID: 926 RVA: 0x000142F8 File Offset: 0x000132F8
		public bool Find(int headerID)
		{
			this._readValueStart = this._data.Length;
			this._readValueLength = 0;
			this._index = 0;
			int num = this._readValueStart;
			int num2 = headerID - 1;
			while (num2 != headerID && this._index < this._data.Length - 3)
			{
				num2 = this.ReadShortInternal();
				num = this.ReadShortInternal();
				if (num2 != headerID)
				{
					this._index += num;
				}
			}
			bool flag = num2 == headerID && this._index + num <= this._data.Length;
			if (flag)
			{
				this._readValueStart = this._index;
				this._readValueLength = num;
			}
			return flag;
		}

		// Token: 0x0600039F RID: 927 RVA: 0x00014398 File Offset: 0x00013398
		public void AddEntry(ITaggedData taggedData)
		{
			if (taggedData == null)
			{
				throw new ArgumentNullException("taggedData");
			}
			this.AddEntry((int)taggedData.TagID, taggedData.GetData());
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x000143C8 File Offset: 0x000133C8
		public void AddEntry(int headerID, byte[] fieldData)
		{
			if (headerID > 65535 || headerID < 0)
			{
				throw new ArgumentOutOfRangeException("headerID");
			}
			int num = (fieldData == null) ? 0 : fieldData.Length;
			if (num > 65535)
			{
				throw new ArgumentOutOfRangeException("fieldData", "exceeds maximum length");
			}
			int num2 = this._data.Length + num + 4;
			if (this.Find(headerID))
			{
				num2 -= this.ValueLength + 4;
			}
			if (num2 > 65535)
			{
				throw new ZipException("Data exceeds maximum length");
			}
			this.Delete(headerID);
			byte[] array = new byte[num2];
			this._data.CopyTo(array, 0);
			int index = this._data.Length;
			this._data = array;
			this.SetShort(ref index, headerID);
			this.SetShort(ref index, num);
			if (fieldData != null)
			{
				fieldData.CopyTo(array, index);
			}
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x0001448C File Offset: 0x0001348C
		public void StartNewEntry()
		{
			this._newEntry = new MemoryStream();
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x000144A4 File Offset: 0x000134A4
		public void AddNewEntry(int headerID)
		{
			byte[] fieldData = this._newEntry.ToArray();
			this._newEntry = null;
			this.AddEntry(headerID, fieldData);
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x000144CC File Offset: 0x000134CC
		public void AddData(byte data)
		{
			this._newEntry.WriteByte(data);
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x000144E8 File Offset: 0x000134E8
		public void AddData(byte[] data)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			this._newEntry.Write(data, 0, data.Length);
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00014514 File Offset: 0x00013514
		public void AddLeShort(int toAdd)
		{
			this._newEntry.WriteByte((byte)toAdd);
			this._newEntry.WriteByte((byte)(toAdd >> 8));
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00014540 File Offset: 0x00013540
		public void AddLeInt(int toAdd)
		{
			this.AddLeShort((int)((short)toAdd));
			this.AddLeShort((int)((short)(toAdd >> 16)));
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00014560 File Offset: 0x00013560
		public void AddLeLong(long toAdd)
		{
			this.AddLeInt((int)(toAdd & (long)((ulong)-1)));
			this.AddLeInt((int)(toAdd >> 32));
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00014584 File Offset: 0x00013584
		public bool Delete(int headerID)
		{
			bool result = false;
			if (this.Find(headerID))
			{
				result = true;
				int num = this._readValueStart - 4;
				byte[] array = new byte[this._data.Length - (this.ValueLength + 4)];
				Array.Copy(this._data, 0, array, 0, num);
				int num2 = num + this.ValueLength + 4;
				Array.Copy(this._data, num2, array, num, this._data.Length - num2);
				this._data = array;
			}
			return result;
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x000145F8 File Offset: 0x000135F8
		public long ReadLong()
		{
			this.ReadCheck(8);
			return ((long)this.ReadInt() & (long)((ulong)-1)) | (long)this.ReadInt() << 32;
		}

		// Token: 0x060003AA RID: 938 RVA: 0x00014624 File Offset: 0x00013624
		public int ReadInt()
		{
			this.ReadCheck(4);
			int result = (int)this._data[this._index] + ((int)this._data[this._index + 1] << 8) + ((int)this._data[this._index + 2] << 16) + ((int)this._data[this._index + 3] << 24);
			this._index += 4;
			return result;
		}

		// Token: 0x060003AB RID: 939 RVA: 0x00014690 File Offset: 0x00013690
		public int ReadShort()
		{
			this.ReadCheck(2);
			int result = (int)this._data[this._index] + ((int)this._data[this._index + 1] << 8);
			this._index += 2;
			return result;
		}

		// Token: 0x060003AC RID: 940 RVA: 0x000146D4 File Offset: 0x000136D4
		public int ReadByte()
		{
			int result = -1;
			if (this._index < this._data.Length && this._readValueStart + this._readValueLength > this._index)
			{
				result = (int)this._data[this._index];
				this._index++;
			}
			return result;
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00014728 File Offset: 0x00013728
		public void Skip(int amount)
		{
			this.ReadCheck(amount);
			this._index += amount;
		}

		// Token: 0x060003AE RID: 942 RVA: 0x0001474C File Offset: 0x0001374C
		private void ReadCheck(int length)
		{
			if (this._readValueStart > this._data.Length || this._readValueStart < 4)
			{
				throw new ZipException("Find must be called before calling a Read method");
			}
			if (this._index > this._readValueStart + this._readValueLength - length)
			{
				throw new ZipException("End of extra data");
			}
			if (this._index + length < 4)
			{
				throw new ZipException("Cannot read before start of tag");
			}
		}

		// Token: 0x060003AF RID: 943 RVA: 0x000147B8 File Offset: 0x000137B8
		private int ReadShortInternal()
		{
			if (this._index > this._data.Length - 2)
			{
				throw new ZipException("End of extra data");
			}
			int result = (int)this._data[this._index] + ((int)this._data[this._index + 1] << 8);
			this._index += 2;
			return result;
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00014814 File Offset: 0x00013814
		private void SetShort(ref int index, int source)
		{
			this._data[index] = (byte)source;
			this._data[index + 1] = (byte)(source >> 8);
			index += 2;
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00014844 File Offset: 0x00013844
		public void Dispose()
		{
			if (this._newEntry != null)
			{
				this._newEntry.Close();
			}
		}

		// Token: 0x040002A5 RID: 677
		private int _index;

		// Token: 0x040002A6 RID: 678
		private int _readValueStart;

		// Token: 0x040002A7 RID: 679
		private int _readValueLength;

		// Token: 0x040002A8 RID: 680
		private MemoryStream _newEntry;

		// Token: 0x040002A9 RID: 681
		private byte[] _data;
	}
}
