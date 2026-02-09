using System;
using NPOI.Util;

namespace NPOI.HSSF.Record.Cont
{
	// Token: 0x0200023D RID: 573
	internal class UnknownLengthRecordOutput : ILittleEndianOutput
	{
		// Token: 0x06001497 RID: 5271 RVA: 0x0004BA00 File Offset: 0x00049C00
		public UnknownLengthRecordOutput(ILittleEndianOutput out1, int sid)
		{
			this._originalOut = out1;
			out1.WriteShort(sid);
			if (out1 is IDelayableLittleEndianOutput)
			{
				IDelayableLittleEndianOutput delayableLittleEndianOutput = (IDelayableLittleEndianOutput)out1;
				this._dataSizeOutput = delayableLittleEndianOutput.CreateDelayedOutput(2);
				this._byteBuffer = null;
				this._out = out1;
				return;
			}
			this._dataSizeOutput = out1;
			this._byteBuffer = new byte[8224];
			this._out = new LittleEndianByteArrayOutputStream(this._byteBuffer, 0);
		}

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06001498 RID: 5272 RVA: 0x0004BA75 File Offset: 0x00049C75
		public int TotalSize
		{
			get
			{
				return 4 + this._size;
			}
		}

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06001499 RID: 5273 RVA: 0x0004BA7F File Offset: 0x00049C7F
		public int AvailableSpace
		{
			get
			{
				if (this._out == null)
				{
					throw new InvalidOperationException("Record already terminated");
				}
				return 8224 - this._size;
			}
		}

		// Token: 0x0600149A RID: 5274 RVA: 0x0004BAA0 File Offset: 0x00049CA0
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

		// Token: 0x0600149B RID: 5275 RVA: 0x0004BB00 File Offset: 0x00049D00
		public void Write(byte[] b)
		{
			this._out.Write(b);
			this._size += b.Length;
		}

		// Token: 0x0600149C RID: 5276 RVA: 0x0004BB1E File Offset: 0x00049D1E
		public void Write(byte[] b, int offset, int len)
		{
			this._out.Write(b, offset, len);
			this._size += len;
		}

		// Token: 0x0600149D RID: 5277 RVA: 0x0004BB3C File Offset: 0x00049D3C
		public void WriteByte(int v)
		{
			this._out.WriteByte(v);
			this._size++;
		}

		// Token: 0x0600149E RID: 5278 RVA: 0x0004BB58 File Offset: 0x00049D58
		public void WriteDouble(double v)
		{
			this._out.WriteDouble(v);
			this._size += 8;
		}

		// Token: 0x0600149F RID: 5279 RVA: 0x0004BB74 File Offset: 0x00049D74
		public void WriteInt(int v)
		{
			this._out.WriteInt(v);
			this._size += 4;
		}

		// Token: 0x060014A0 RID: 5280 RVA: 0x0004BB90 File Offset: 0x00049D90
		public void WriteLong(long v)
		{
			this._out.WriteLong(v);
			this._size += 8;
		}

		// Token: 0x060014A1 RID: 5281 RVA: 0x0004BBAC File Offset: 0x00049DAC
		public void WriteShort(int v)
		{
			this._out.WriteShort(v);
			this._size += 2;
		}

		// Token: 0x04000B91 RID: 2961
		private const int MAX_DATA_SIZE = 8224;

		// Token: 0x04000B92 RID: 2962
		private ILittleEndianOutput _originalOut;

		// Token: 0x04000B93 RID: 2963
		private ILittleEndianOutput _dataSizeOutput;

		// Token: 0x04000B94 RID: 2964
		private byte[] _byteBuffer;

		// Token: 0x04000B95 RID: 2965
		private ILittleEndianOutput _out;

		// Token: 0x04000B96 RID: 2966
		private int _size;
	}
}
