using System;
using System.IO;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Crypto
{
	// Token: 0x020003D1 RID: 977
	public class Biff8DecryptingStream : BiffHeaderInput, LittleEndianInput
	{
		// Token: 0x0600233E RID: 9022 RVA: 0x00067E64 File Offset: 0x00066064
		public Biff8DecryptingStream(Stream in1, int InitialOffSet, Biff8EncryptionKey key)
		{
			this._rc4 = new Biff8RC4(InitialOffSet, key);
			if (in1 is LittleEndianInput)
			{
				this._le = (LittleEndianInput)in1;
				return;
			}
			this._le = new LittleEndianInputStream(in1);
		}

		// Token: 0x0600233F RID: 9023 RVA: 0x00067E9A File Offset: 0x0006609A
		public int Available()
		{
			return this._le.Available();
		}

		// Token: 0x06002340 RID: 9024 RVA: 0x00067EA8 File Offset: 0x000660A8
		public int ReadRecordSID()
		{
			int num = this._le.ReadUShort();
			this._rc4.SkipTwoBytes();
			this._rc4.StartRecord(num);
			return num;
		}

		// Token: 0x06002341 RID: 9025 RVA: 0x00067EDC File Offset: 0x000660DC
		public int ReadDataSize()
		{
			int result = this._le.ReadUShort();
			this._rc4.SkipTwoBytes();
			return result;
		}

		// Token: 0x06002342 RID: 9026 RVA: 0x00067F04 File Offset: 0x00066104
		public double ReadDouble()
		{
			long value = this.ReadLong();
			double num = BitConverter.Int64BitsToDouble(value);
			if (double.IsNaN(num))
			{
				throw new Exception("Did not expect to read NaN");
			}
			return num;
		}

		// Token: 0x06002343 RID: 9027 RVA: 0x00067F33 File Offset: 0x00066133
		public void ReadFully(byte[] buf)
		{
			this.ReadFully(buf, 0, buf.Length);
		}

		// Token: 0x06002344 RID: 9028 RVA: 0x00067F40 File Offset: 0x00066140
		public void ReadFully(byte[] buf, int off, int len)
		{
			this._le.ReadFully(buf, off, len);
			this._rc4.Xor(buf, off, len);
		}

		// Token: 0x06002345 RID: 9029 RVA: 0x00067F5E File Offset: 0x0006615E
		public int ReadUByte()
		{
			return this._rc4.XorByte(this._le.ReadUByte());
		}

		// Token: 0x06002346 RID: 9030 RVA: 0x00067F76 File Offset: 0x00066176
		public int ReadByte()
		{
			return this._rc4.XorByte(this._le.ReadUByte());
		}

		// Token: 0x06002347 RID: 9031 RVA: 0x00067F8E File Offset: 0x0006618E
		public int ReadUShort()
		{
			return this._rc4.Xorshort(this._le.ReadUShort());
		}

		// Token: 0x06002348 RID: 9032 RVA: 0x00067FA6 File Offset: 0x000661A6
		public short ReadShort()
		{
			return (short)this._rc4.Xorshort(this._le.ReadUShort());
		}

		// Token: 0x06002349 RID: 9033 RVA: 0x00067FBF File Offset: 0x000661BF
		public int ReadInt()
		{
			return this._rc4.XorInt(this._le.ReadInt());
		}

		// Token: 0x0600234A RID: 9034 RVA: 0x00067FD7 File Offset: 0x000661D7
		public long ReadLong()
		{
			return this._rc4.XorLong(this._le.ReadLong());
		}

		// Token: 0x04001095 RID: 4245
		private LittleEndianInput _le;

		// Token: 0x04001096 RID: 4246
		private Biff8RC4 _rc4;
	}
}
