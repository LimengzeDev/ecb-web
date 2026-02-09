using System;
using System.IO;

namespace ICSharpCode.SharpZipLib.Tar
{
	// Token: 0x02000032 RID: 50
	public class TarBuffer
	{
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000193 RID: 403 RVA: 0x0000A9FC File Offset: 0x000099FC
		public int RecordSize
		{
			get
			{
				return this.recordSize;
			}
		}

		// Token: 0x06000194 RID: 404 RVA: 0x0000AA10 File Offset: 0x00009A10
		[Obsolete("Use RecordSize property instead")]
		public int GetRecordSize()
		{
			return this.recordSize;
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000195 RID: 405 RVA: 0x0000AA24 File Offset: 0x00009A24
		public int BlockFactor
		{
			get
			{
				return this.blockFactor;
			}
		}

		// Token: 0x06000196 RID: 406 RVA: 0x0000AA38 File Offset: 0x00009A38
		[Obsolete("Use BlockFactor property instead")]
		public int GetBlockFactor()
		{
			return this.blockFactor;
		}

		// Token: 0x06000197 RID: 407 RVA: 0x0000AA4C File Offset: 0x00009A4C
		protected TarBuffer()
		{
		}

		// Token: 0x06000198 RID: 408 RVA: 0x0000AA7C File Offset: 0x00009A7C
		public static TarBuffer CreateInputTarBuffer(Stream inputStream)
		{
			if (inputStream == null)
			{
				throw new ArgumentNullException("inputStream");
			}
			return TarBuffer.CreateInputTarBuffer(inputStream, 20);
		}

		// Token: 0x06000199 RID: 409 RVA: 0x0000AAA0 File Offset: 0x00009AA0
		public static TarBuffer CreateInputTarBuffer(Stream inputStream, int blockFactor)
		{
			if (inputStream == null)
			{
				throw new ArgumentNullException("inputStream");
			}
			if (blockFactor <= 0)
			{
				throw new ArgumentOutOfRangeException("blockFactor", "Factor cannot be negative");
			}
			TarBuffer tarBuffer = new TarBuffer();
			tarBuffer.inputStream = inputStream;
			tarBuffer.outputStream = null;
			tarBuffer.Initialize(blockFactor);
			return tarBuffer;
		}

		// Token: 0x0600019A RID: 410 RVA: 0x0000AAEC File Offset: 0x00009AEC
		public static TarBuffer CreateOutputTarBuffer(Stream outputStream)
		{
			if (outputStream == null)
			{
				throw new ArgumentNullException("outputStream");
			}
			return TarBuffer.CreateOutputTarBuffer(outputStream, 20);
		}

		// Token: 0x0600019B RID: 411 RVA: 0x0000AB10 File Offset: 0x00009B10
		public static TarBuffer CreateOutputTarBuffer(Stream outputStream, int blockFactor)
		{
			if (outputStream == null)
			{
				throw new ArgumentNullException("outputStream");
			}
			if (blockFactor <= 0)
			{
				throw new ArgumentOutOfRangeException("blockFactor", "Factor cannot be negative");
			}
			TarBuffer tarBuffer = new TarBuffer();
			tarBuffer.inputStream = null;
			tarBuffer.outputStream = outputStream;
			tarBuffer.Initialize(blockFactor);
			return tarBuffer;
		}

		// Token: 0x0600019C RID: 412 RVA: 0x0000AB5C File Offset: 0x00009B5C
		private void Initialize(int archiveBlockFactor)
		{
			this.blockFactor = archiveBlockFactor;
			this.recordSize = archiveBlockFactor * 512;
			this.recordBuffer = new byte[this.RecordSize];
			if (this.inputStream != null)
			{
				this.currentRecordIndex = -1;
				this.currentBlockIndex = this.BlockFactor;
				return;
			}
			this.currentRecordIndex = 0;
			this.currentBlockIndex = 0;
		}

		// Token: 0x0600019D RID: 413 RVA: 0x0000ABB8 File Offset: 0x00009BB8
		[Obsolete("Use IsEndOfArchiveBlock instead")]
		public bool IsEOFBlock(byte[] block)
		{
			if (block == null)
			{
				throw new ArgumentNullException("block");
			}
			if (block.Length != 512)
			{
				throw new ArgumentException("block length is invalid");
			}
			for (int i = 0; i < 512; i++)
			{
				if (block[i] != 0)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600019E RID: 414 RVA: 0x0000AC00 File Offset: 0x00009C00
		public static bool IsEndOfArchiveBlock(byte[] block)
		{
			if (block == null)
			{
				throw new ArgumentNullException("block");
			}
			if (block.Length != 512)
			{
				throw new ArgumentException("block length is invalid");
			}
			for (int i = 0; i < 512; i++)
			{
				if (block[i] != 0)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0000AC48 File Offset: 0x00009C48
		public void SkipBlock()
		{
			if (this.inputStream == null)
			{
				throw new TarException("no input stream defined");
			}
			if (this.currentBlockIndex >= this.BlockFactor && !this.ReadRecord())
			{
				throw new TarException("Failed to read a record");
			}
			this.currentBlockIndex++;
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0000AC98 File Offset: 0x00009C98
		public byte[] ReadBlock()
		{
			if (this.inputStream == null)
			{
				throw new TarException("TarBuffer.ReadBlock - no input stream defined");
			}
			if (this.currentBlockIndex >= this.BlockFactor && !this.ReadRecord())
			{
				throw new TarException("Failed to read a record");
			}
			byte[] array = new byte[512];
			Array.Copy(this.recordBuffer, this.currentBlockIndex * 512, array, 0, 512);
			this.currentBlockIndex++;
			return array;
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0000AD14 File Offset: 0x00009D14
		private bool ReadRecord()
		{
			if (this.inputStream == null)
			{
				throw new TarException("no input stream stream defined");
			}
			this.currentBlockIndex = 0;
			int num = 0;
			long num2;
			for (int i = this.RecordSize; i > 0; i -= (int)num2)
			{
				num2 = (long)this.inputStream.Read(this.recordBuffer, num, i);
				if (num2 <= 0L)
				{
					break;
				}
				num += (int)num2;
			}
			this.currentRecordIndex++;
			return true;
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x0000AD80 File Offset: 0x00009D80
		public int CurrentBlock
		{
			get
			{
				return this.currentBlockIndex;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x0000AD94 File Offset: 0x00009D94
		// (set) Token: 0x060001A4 RID: 420 RVA: 0x0000ADA8 File Offset: 0x00009DA8
		public bool IsStreamOwner
		{
			get
			{
				return this.isStreamOwner_;
			}
			set
			{
				this.isStreamOwner_ = value;
			}
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0000ADBC File Offset: 0x00009DBC
		[Obsolete("Use CurrentBlock property instead")]
		public int GetCurrentBlockNum()
		{
			return this.currentBlockIndex;
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x0000ADD0 File Offset: 0x00009DD0
		public int CurrentRecord
		{
			get
			{
				return this.currentRecordIndex;
			}
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0000ADE4 File Offset: 0x00009DE4
		[Obsolete("Use CurrentRecord property instead")]
		public int GetCurrentRecordNum()
		{
			return this.currentRecordIndex;
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x0000ADF8 File Offset: 0x00009DF8
		public void WriteBlock(byte[] block)
		{
			if (block == null)
			{
				throw new ArgumentNullException("block");
			}
			if (this.outputStream == null)
			{
				throw new TarException("TarBuffer.WriteBlock - no output stream defined");
			}
			if (block.Length != 512)
			{
				string message = string.Format("TarBuffer.WriteBlock - block to write has length '{0}' which is not the block size of '{1}'", block.Length, 512);
				throw new TarException(message);
			}
			if (this.currentBlockIndex >= this.BlockFactor)
			{
				this.WriteRecord();
			}
			Array.Copy(block, 0, this.recordBuffer, this.currentBlockIndex * 512, 512);
			this.currentBlockIndex++;
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x0000AE94 File Offset: 0x00009E94
		public void WriteBlock(byte[] buffer, int offset)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (this.outputStream == null)
			{
				throw new TarException("TarBuffer.WriteBlock - no output stream stream defined");
			}
			if (offset < 0 || offset >= buffer.Length)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (offset + 512 > buffer.Length)
			{
				string message = string.Format("TarBuffer.WriteBlock - record has length '{0}' with offset '{1}' which is less than the record size of '{2}'", buffer.Length, offset, this.recordSize);
				throw new TarException(message);
			}
			if (this.currentBlockIndex >= this.BlockFactor)
			{
				this.WriteRecord();
			}
			Array.Copy(buffer, offset, this.recordBuffer, this.currentBlockIndex * 512, 512);
			this.currentBlockIndex++;
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0000AF50 File Offset: 0x00009F50
		private void WriteRecord()
		{
			if (this.outputStream == null)
			{
				throw new TarException("TarBuffer.WriteRecord no output stream defined");
			}
			this.outputStream.Write(this.recordBuffer, 0, this.RecordSize);
			this.outputStream.Flush();
			this.currentBlockIndex = 0;
			this.currentRecordIndex++;
		}

		// Token: 0x060001AB RID: 427 RVA: 0x0000AFA8 File Offset: 0x00009FA8
		private void WriteFinalRecord()
		{
			if (this.outputStream == null)
			{
				throw new TarException("TarBuffer.WriteFinalRecord no output stream defined");
			}
			if (this.currentBlockIndex > 0)
			{
				int num = this.currentBlockIndex * 512;
				Array.Clear(this.recordBuffer, num, this.RecordSize - num);
				this.WriteRecord();
			}
			this.outputStream.Flush();
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0000B004 File Offset: 0x0000A004
		public void Close()
		{
			if (this.outputStream != null)
			{
				this.WriteFinalRecord();
				if (this.isStreamOwner_)
				{
					this.outputStream.Close();
				}
				this.outputStream = null;
				return;
			}
			if (this.inputStream != null)
			{
				if (this.isStreamOwner_)
				{
					this.inputStream.Close();
				}
				this.inputStream = null;
			}
		}

		// Token: 0x040000D8 RID: 216
		public const int BlockSize = 512;

		// Token: 0x040000D9 RID: 217
		public const int DefaultBlockFactor = 20;

		// Token: 0x040000DA RID: 218
		public const int DefaultRecordSize = 10240;

		// Token: 0x040000DB RID: 219
		private Stream inputStream;

		// Token: 0x040000DC RID: 220
		private Stream outputStream;

		// Token: 0x040000DD RID: 221
		private byte[] recordBuffer;

		// Token: 0x040000DE RID: 222
		private int currentBlockIndex;

		// Token: 0x040000DF RID: 223
		private int currentRecordIndex;

		// Token: 0x040000E0 RID: 224
		private int recordSize = 10240;

		// Token: 0x040000E1 RID: 225
		private int blockFactor = 20;

		// Token: 0x040000E2 RID: 226
		private bool isStreamOwner_ = true;
	}
}
