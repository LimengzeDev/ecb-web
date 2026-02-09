using System;
using System.IO;
using NPOI.Util;

namespace NPOI.HSSF.Record.Crypto
{
	// Token: 0x02000241 RID: 577
	public class Biff8DecryptingStream : BiffHeaderInput, ILittleEndianInput
	{
		// Token: 0x060014BA RID: 5306 RVA: 0x0004BEDF File Offset: 0x0004A0DF
		public Biff8DecryptingStream(Stream in1, int InitialOffSet, Biff8EncryptionKey key)
		{
			this._rc4 = new Biff8RC4(InitialOffSet, key);
			if (in1 is ILittleEndianInput)
			{
				this._le = (ILittleEndianInput)in1;
				return;
			}
			this._le = new LittleEndianInputStream(in1);
		}

		// Token: 0x060014BB RID: 5307 RVA: 0x0004BF15 File Offset: 0x0004A115
		public int Available()
		{
			return this._le.Available();
		}

		// Token: 0x060014BC RID: 5308 RVA: 0x0004BF24 File Offset: 0x0004A124
		public int ReadRecordSID()
		{
			int num = this._le.ReadUShort();
			this._rc4.SkipTwoBytes();
			this._rc4.StartRecord(num);
			return num;
		}

		// Token: 0x060014BD RID: 5309 RVA: 0x0004BF58 File Offset: 0x0004A158
		public int ReadDataSize()
		{
			int result = this._le.ReadUShort();
			this._rc4.SkipTwoBytes();
			return result;
		}

		// Token: 0x060014BE RID: 5310 RVA: 0x0004BF80 File Offset: 0x0004A180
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

		// Token: 0x060014BF RID: 5311 RVA: 0x0004BFAF File Offset: 0x0004A1AF
		public void ReadFully(byte[] buf)
		{
			this.ReadFully(buf, 0, buf.Length);
		}

		// Token: 0x060014C0 RID: 5312 RVA: 0x0004BFBC File Offset: 0x0004A1BC
		public void ReadFully(byte[] buf, int off, int len)
		{
			this._le.ReadFully(buf, off, len);
			this._rc4.Xor(buf, off, len);
		}

		// Token: 0x060014C1 RID: 5313 RVA: 0x0004BFDA File Offset: 0x0004A1DA
		public int ReadUByte()
		{
			return this._rc4.XorByte(this._le.ReadUByte());
		}

		// Token: 0x060014C2 RID: 5314 RVA: 0x0004BFF2 File Offset: 0x0004A1F2
		public int ReadByte()
		{
			return this._rc4.XorByte(this._le.ReadUByte());
		}

		// Token: 0x060014C3 RID: 5315 RVA: 0x0004C00A File Offset: 0x0004A20A
		public int ReadUShort()
		{
			return this._rc4.Xorshort(this._le.ReadUShort());
		}

		// Token: 0x060014C4 RID: 5316 RVA: 0x0004C022 File Offset: 0x0004A222
		public short ReadShort()
		{
			return (short)this._rc4.Xorshort(this._le.ReadUShort());
		}

		// Token: 0x060014C5 RID: 5317 RVA: 0x0004C03B File Offset: 0x0004A23B
		public int ReadInt()
		{
			return this._rc4.XorInt(this._le.ReadInt());
		}

		// Token: 0x060014C6 RID: 5318 RVA: 0x0004C053 File Offset: 0x0004A253
		public long ReadLong()
		{
			return this._rc4.XorLong(this._le.ReadLong());
		}

		// Token: 0x04000BA3 RID: 2979
		private ILittleEndianInput _le;

		// Token: 0x04000BA4 RID: 2980
		private Biff8RC4 _rc4;
	}
}
