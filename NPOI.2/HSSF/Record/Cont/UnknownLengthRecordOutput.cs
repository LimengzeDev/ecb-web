using System;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Cont
{
	// Token: 0x020003FE RID: 1022
	internal class UnknownLengthRecordOutput : LittleEndianOutput
	{
		// Token: 0x060024B7 RID: 9399 RVA: 0x0006F0B0 File Offset: 0x0006D2B0
		public UnknownLengthRecordOutput(LittleEndianOutput out1, int sid)
		{
			this._originalOut = out1;
			out1.WriteShort(sid);
			if (out1 is DelayableLittleEndianOutput)
			{
				DelayableLittleEndianOutput delayableLittleEndianOutput = (DelayableLittleEndianOutput)out1;
				this._dataSizeOutput = delayableLittleEndianOutput.CreateDelayedOutput(2);
				this._byteBuffer = null;
				this._out = out1;
				return;
			}
			this._dataSizeOutput = out1;
			this._byteBuffer = new byte[(int)RecordInputStream.MAX_RECORD_DATA_SIZE];
			this._out = new LittleEndianByteArrayOutputStream(this._byteBuffer, 0);
		}

		// Token: 0x17000A1D RID: 2589
		// (get) Token: 0x060024B8 RID: 9400 RVA: 0x0006F125 File Offset: 0x0006D325
		public int TotalSize
		{
			get
			{
				return 4 + this._size;
			}
		}

		// Token: 0x17000A1E RID: 2590
		// (get) Token: 0x060024B9 RID: 9401 RVA: 0x0006F12F File Offset: 0x0006D32F
		public int AvailableSpace
		{
			get
			{
				if (this._out == null)
				{
					throw new InvalidOperationException("Record already terminated");
				}
				return UnknownLengthRecordOutput.MAX_DATA_SIZE - this._size;
			}
		}

		// Token: 0x060024BA RID: 9402 RVA: 0x0006F150 File Offset: 0x0006D350
		public void Terminate()
		{
			if (this._out == null)
			{
				throw new InvalidOperationException("Record already terminated");
			}
			this._dataSizeOutput.WriteShort(this._size);
			if (this._byteBuffer != null)
			{
				this._originalOut.Write(this._byteBuffer, 0, this._size);
				this._out = null;
				return;
			}
			this._out = null;
		}

		// Token: 0x060024BB RID: 9403 RVA: 0x0006F1B0 File Offset: 0x0006D3B0
		public void Write(byte[] b)
		{
			this._out.Write(b);
			this._size += b.Length;
		}

		// Token: 0x060024BC RID: 9404 RVA: 0x0006F1CE File Offset: 0x0006D3CE
		public void Write(byte[] b, int offset, int len)
		{
			this._out.Write(b, offset, len);
			this._size += len;
		}

		// Token: 0x060024BD RID: 9405 RVA: 0x0006F1EC File Offset: 0x0006D3EC
		public void WriteByte(int v)
		{
			this._out.WriteByte(v);
			this._size++;
		}

		// Token: 0x060024BE RID: 9406 RVA: 0x0006F208 File Offset: 0x0006D408
		public void WriteDouble(double v)
		{
			this._out.WriteDouble(v);
			this._size += 8;
		}

		// Token: 0x060024BF RID: 9407 RVA: 0x0006F224 File Offset: 0x0006D424
		public void WriteInt(int v)
		{
			this._out.WriteInt(v);
			this._size += 4;
		}

		// Token: 0x060024C0 RID: 9408 RVA: 0x0006F240 File Offset: 0x0006D440
		public void WriteLong(long v)
		{
			this._out.WriteLong(v);
			this._size += 8;
		}

		// Token: 0x060024C1 RID: 9409 RVA: 0x0006F25C File Offset: 0x0006D45C
		public void WriteShort(int v)
		{
			this._out.WriteShort(v);
			this._size += 2;
		}

		// Token: 0x04001233 RID: 4659
		private static int MAX_DATA_SIZE = (int)RecordInputStream.MAX_RECORD_DATA_SIZE;

		// Token: 0x04001234 RID: 4660
		private LittleEndianOutput _originalOut;

		// Token: 0x04001235 RID: 4661
		private LittleEndianOutput _dataSizeOutput;

		// Token: 0x04001236 RID: 4662
		private byte[] _byteBuffer;

		// Token: 0x04001237 RID: 4663
		private LittleEndianOutput _out;

		// Token: 0x04001238 RID: 4664
		private int _size;
	}
}
