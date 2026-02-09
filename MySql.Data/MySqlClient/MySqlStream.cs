using System;
using System.IO;
using System.Text;
using MySql.Data.Common;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000058 RID: 88
	internal class MySqlStream
	{
		// Token: 0x060004BA RID: 1210 RVA: 0x0001E23D File Offset: 0x0001D23D
		public MySqlStream(Encoding encoding)
		{
			this.maxPacketSize = ulong.MaxValue;
			this.maxBlockSize = int.MaxValue;
			this.encoding = encoding;
			this.bufferStream = new MemoryStream();
			this.byteBuffer = new byte[1];
			this.peekByte = -1;
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x0001E280 File Offset: 0x0001D280
		public MySqlStream(Stream baseStream, Encoding encoding, bool compress) : this(encoding)
		{
			this.inStream = new BufferedStream(baseStream);
			this.outStream = new BufferedStream(baseStream);
			if (compress)
			{
				this.inStream = new CompressedStream(this.inStream);
				this.outStream = new CompressedStream(this.outStream);
			}
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x0001E2D1 File Offset: 0x0001D2D1
		public void Close()
		{
			this.inStream.Close();
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x060004BD RID: 1213 RVA: 0x0001E2DE File Offset: 0x0001D2DE
		public bool IsLastPacket
		{
			get
			{
				return this.isLastPacket;
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x060004BE RID: 1214 RVA: 0x0001E2E6 File Offset: 0x0001D2E6
		// (set) Token: 0x060004BF RID: 1215 RVA: 0x0001E2EE File Offset: 0x0001D2EE
		public DBVersion Version
		{
			get
			{
				return this.version;
			}
			set
			{
				this.version = value;
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060004C0 RID: 1216 RVA: 0x0001E2F7 File Offset: 0x0001D2F7
		// (set) Token: 0x060004C1 RID: 1217 RVA: 0x0001E2FF File Offset: 0x0001D2FF
		public Encoding Encoding
		{
			get
			{
				return this.encoding;
			}
			set
			{
				this.encoding = value;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060004C2 RID: 1218 RVA: 0x0001E308 File Offset: 0x0001D308
		public MemoryStream InternalBuffer
		{
			get
			{
				return this.bufferStream;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x060004C3 RID: 1219 RVA: 0x0001E310 File Offset: 0x0001D310
		// (set) Token: 0x060004C4 RID: 1220 RVA: 0x0001E318 File Offset: 0x0001D318
		public byte SequenceByte
		{
			get
			{
				return this.sequenceByte;
			}
			set
			{
				this.sequenceByte = value;
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x060004C5 RID: 1221 RVA: 0x0001E321 File Offset: 0x0001D321
		public bool HasMoreData
		{
			get
			{
				return this.inLength > 0UL && (this.inLength == (ulong)((long)this.maxBlockSize) || this.inPos < this.inLength);
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x060004C6 RID: 1222 RVA: 0x0001E34E File Offset: 0x0001D34E
		// (set) Token: 0x060004C7 RID: 1223 RVA: 0x0001E356 File Offset: 0x0001D356
		public int MaxBlockSize
		{
			get
			{
				return this.maxBlockSize;
			}
			set
			{
				this.maxBlockSize = value;
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x060004C8 RID: 1224 RVA: 0x0001E35F File Offset: 0x0001D35F
		// (set) Token: 0x060004C9 RID: 1225 RVA: 0x0001E367 File Offset: 0x0001D367
		public ulong MaxPacketSize
		{
			get
			{
				return this.maxPacketSize;
			}
			set
			{
				this.maxPacketSize = value;
			}
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x0001E370 File Offset: 0x0001D370
		public void OpenPacket()
		{
			if (this.HasMoreData)
			{
				this.SkipBytes((int)(this.inLength - this.inPos));
			}
			this.LoadPacket();
			int num = this.PeekByte();
			if (num == 255)
			{
				this.ReadByte();
				int errno = this.ReadInteger(2);
				string text = this.ReadString();
				if (text.StartsWith("#"))
				{
					text.Substring(1, 5);
					text = text.Substring(6);
				}
				throw new MySqlException(text, errno);
			}
			this.isLastPacket = (num == 254 && this.inLength < 9UL);
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x0001E408 File Offset: 0x0001D408
		public void LoadPacket()
		{
			try
			{
				int num = this.inStream.ReadByte();
				int num2 = this.inStream.ReadByte();
				int num3 = this.inStream.ReadByte();
				int num4 = this.inStream.ReadByte();
				if (num == -1 || num2 == -1 || num3 == -1 || num4 == -1)
				{
					throw new MySqlException(Resources.ConnectionBroken, true, null);
				}
				this.sequenceByte = (byte)(num4 + 1);
				this.inLength = (ulong)((long)(num + (num2 << 8) + (num3 << 16)));
				this.inPos = 0UL;
			}
			catch (IOException inner)
			{
				throw new MySqlException(Resources.ReadFromStreamFailed, true, inner);
			}
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x0001E4AC File Offset: 0x0001D4AC
		public void SkipPacket()
		{
			byte[] array = new byte[1024];
			while (this.inPos < this.inLength)
			{
				int count = (int)Math.Min((ulong)((long)array.Length), this.inLength - this.inPos);
				this.Read(array, 0, count);
			}
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x0001E4F8 File Offset: 0x0001D4F8
		public void SendEntirePacketDirectly(byte[] buffer, int count)
		{
			buffer[0] = (byte)(count & 255);
			buffer[1] = (byte)(count >> 8 & 255);
			buffer[2] = (byte)(count >> 16 & 255);
			int num = 3;
			byte b;
			this.sequenceByte = (b = this.sequenceByte) + 1;
			buffer[num] = b;
			this.outStream.Write(buffer, 0, count + 4);
			this.outStream.Flush();
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x0001E55C File Offset: 0x0001D55C
		public void StartOutput(ulong length, bool resetSequence)
		{
			this.outLength = (this.outPos = 0UL);
			if (length > 0UL)
			{
				if (length > this.maxPacketSize)
				{
					throw new MySqlException(Resources.QueryTooLarge, 1153);
				}
				this.outLength = length;
			}
			if (resetSequence)
			{
				this.sequenceByte = 0;
			}
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x0001E5AC File Offset: 0x0001D5AC
		private void WriteHeader()
		{
			int num = (int)Math.Min(this.outLength - this.outPos, (ulong)((long)this.maxBlockSize));
			this.outStream.WriteByte((byte)(num & 255));
			this.outStream.WriteByte((byte)(num >> 8 & 255));
			this.outStream.WriteByte((byte)(num >> 16 & 255));
			Stream stream = this.outStream;
			byte value;
			this.sequenceByte = (value = this.sequenceByte) + 1;
			stream.WriteByte(value);
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x0001E62F File Offset: 0x0001D62F
		public void SendEmptyPacket()
		{
			this.outLength = 0UL;
			this.outPos = 0UL;
			this.WriteHeader();
			this.outStream.Flush();
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x0001E654 File Offset: 0x0001D654
		public int ReadNBytes()
		{
			byte b = (byte)this.ReadByte();
			if (b < 1 || b > 4)
			{
				throw new MySqlException(Resources.IncorrectTransmission);
			}
			return this.ReadInteger((int)b);
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x0001E683 File Offset: 0x0001D683
		public void SkipBytes(int len)
		{
			while (len-- > 0)
			{
				this.ReadByte();
			}
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x0001E698 File Offset: 0x0001D698
		public int ReadByte()
		{
			int result;
			if (this.peekByte != -1)
			{
				result = this.PeekByte();
				this.peekByte = -1;
				this.inPos += 1UL;
			}
			else
			{
				int num = this.Read(this.byteBuffer, 0, 1);
				if (num <= 0)
				{
					return -1;
				}
				result = (int)this.byteBuffer[0];
			}
			return result;
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x0001E6EC File Offset: 0x0001D6EC
		public int Read(byte[] buffer, int offset, int count)
		{
			int num = 0;
			while (count > 0)
			{
				if (this.peekByte != -1)
				{
					buffer[offset++] = (byte)this.ReadByte();
					count--;
					num++;
				}
				else
				{
					if (this.inPos == this.inLength)
					{
						if (this.inLength < (ulong)((long)this.maxBlockSize))
						{
							return 0;
						}
						this.LoadPacket();
					}
					int count2 = Math.Min(count, (int)(this.inLength - this.inPos));
					try
					{
						int num2 = this.inStream.Read(buffer, offset, count2);
						if (num2 == 0)
						{
							break;
						}
						count -= num2;
						offset += num2;
						num += num2;
						this.inPos += (ulong)((long)num2);
					}
					catch (IOException inner)
					{
						throw new MySqlException(Resources.ReadFromStreamFailed, true, inner);
					}
				}
			}
			return num;
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x0001E7B8 File Offset: 0x0001D7B8
		public int PeekByte()
		{
			if (this.peekByte == -1)
			{
				this.peekByte = this.ReadByte();
				this.inPos -= 1UL;
			}
			return this.peekByte;
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x0001E7E4 File Offset: 0x0001D7E4
		public void WriteByte(byte value)
		{
			this.byteBuffer[0] = value;
			this.Write(this.byteBuffer, 0, 1);
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x0001E800 File Offset: 0x0001D800
		public void Write(byte[] buffer, int offset, int count)
		{
			if (this.outLength == 0UL)
			{
				this.bufferStream.Write(buffer, offset, count);
				return;
			}
			int num = 0;
			while (count > 0)
			{
				int num2 = (int)Math.Min(this.outLength - this.outPos, (ulong)((long)count));
				num2 = Math.Min(this.maxBlockSize - (int)(this.outPos % (ulong)((long)this.maxBlockSize)), num2);
				if (this.outPos % (ulong)((long)this.maxBlockSize) == 0UL)
				{
					this.WriteHeader();
				}
				try
				{
					this.outStream.Write(buffer, num, num2);
				}
				catch (IOException inner)
				{
					throw new MySqlException(Resources.WriteToStreamFailed, true, inner);
				}
				this.outPos += (ulong)((long)num2);
				num += num2;
				count -= num2;
			}
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x0001E8C8 File Offset: 0x0001D8C8
		public void Write(byte[] buffer)
		{
			this.Write(buffer, 0, buffer.Length);
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x0001E8D8 File Offset: 0x0001D8D8
		public void Flush()
		{
			if (this.outLength == 0UL)
			{
				if (this.bufferStream.Length > 0L)
				{
					byte[] buffer = this.bufferStream.GetBuffer();
					this.StartOutput((ulong)this.bufferStream.Length, false);
					this.Write(buffer, 0, (int)this.bufferStream.Length);
				}
				this.bufferStream.SetLength(0L);
				this.bufferStream.Position = 0L;
			}
			try
			{
				this.outStream.Flush();
			}
			catch (IOException inner)
			{
				throw new MySqlException(Resources.WriteToStreamFailed, true, inner);
			}
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x0001E978 File Offset: 0x0001D978
		public long ReadFieldLength()
		{
			byte b = (byte)this.ReadByte();
			switch (b)
			{
			case 251:
				return -1L;
			case 252:
				return (long)this.ReadInteger(2);
			case 253:
				return (long)this.ReadInteger(3);
			case 254:
				return (long)this.ReadInteger(8);
			default:
				return (long)((ulong)b);
			}
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x0001E9D0 File Offset: 0x0001D9D0
		public ulong ReadLong(int numbytes)
		{
			ulong num = 0UL;
			int num2 = 1;
			for (int i = 0; i < numbytes; i++)
			{
				int num3 = this.ReadByte();
				num += (ulong)((long)(num3 * num2));
				num2 *= 256;
			}
			return num;
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x0001EA05 File Offset: 0x0001DA05
		public int ReadInteger(int numbytes)
		{
			return (int)this.ReadLong(numbytes);
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x0001EA10 File Offset: 0x0001DA10
		public void WriteInteger(long v, int numbytes)
		{
			long num = v;
			for (int i = 0; i < numbytes; i++)
			{
				this.WriteByte((byte)(num & 255L));
				num >>= 8;
			}
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x0001EA40 File Offset: 0x0001DA40
		public int ReadPackedInteger()
		{
			byte result = (byte)this.ReadByte();
			switch (result)
			{
			case 251:
				return -1;
			case 252:
				return this.ReadInteger(2);
			case 253:
				return this.ReadInteger(3);
			case 254:
				return this.ReadInteger(4);
			default:
				return (int)result;
			}
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x0001EA90 File Offset: 0x0001DA90
		public void WriteLength(long length)
		{
			if (length < 251L)
			{
				this.WriteByte((byte)length);
				return;
			}
			if (length < 65536L)
			{
				this.WriteByte(252);
				this.WriteInteger(length, 2);
				return;
			}
			if (length < 16777216L)
			{
				this.WriteByte(253);
				this.WriteInteger(length, 3);
				return;
			}
			this.WriteByte(254);
			this.WriteInteger(length, 4);
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x0001EAFC File Offset: 0x0001DAFC
		public void WriteLenString(string s)
		{
			byte[] bytes = this.encoding.GetBytes(s);
			this.WriteLength((long)bytes.Length);
			this.Write(bytes, 0, bytes.Length);
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x0001EB2C File Offset: 0x0001DB2C
		public void WriteStringNoNull(string v)
		{
			byte[] bytes = this.encoding.GetBytes(v);
			this.Write(bytes, 0, bytes.Length);
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x0001EB51 File Offset: 0x0001DB51
		public void WriteString(string v)
		{
			this.WriteStringNoNull(v);
			this.WriteByte(0);
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x0001EB64 File Offset: 0x0001DB64
		public string ReadLenString()
		{
			long length = (long)this.ReadPackedInteger();
			return this.ReadString(length);
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x0001EB80 File Offset: 0x0001DB80
		public string ReadString(long length)
		{
			if (length == 0L)
			{
				return string.Empty;
			}
			byte[] array = new byte[length];
			this.Read(array, 0, (int)length);
			return this.encoding.GetString(array, 0, array.Length);
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x0001EBBC File Offset: 0x0001DBBC
		public string ReadString()
		{
			MemoryStream memoryStream = new MemoryStream();
			int num = this.ReadByte();
			while (num != 0 && num != -1)
			{
				memoryStream.WriteByte((byte)num);
				num = this.ReadByte();
			}
			return this.encoding.GetString(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
		}

		// Token: 0x04000335 RID: 821
		private byte sequenceByte;

		// Token: 0x04000336 RID: 822
		private int peekByte;

		// Token: 0x04000337 RID: 823
		private Encoding encoding;

		// Token: 0x04000338 RID: 824
		private DBVersion version;

		// Token: 0x04000339 RID: 825
		private MemoryStream bufferStream;

		// Token: 0x0400033A RID: 826
		private int maxBlockSize;

		// Token: 0x0400033B RID: 827
		private ulong maxPacketSize;

		// Token: 0x0400033C RID: 828
		private Stream inStream;

		// Token: 0x0400033D RID: 829
		private ulong inLength;

		// Token: 0x0400033E RID: 830
		private ulong inPos;

		// Token: 0x0400033F RID: 831
		private Stream outStream;

		// Token: 0x04000340 RID: 832
		private ulong outLength;

		// Token: 0x04000341 RID: 833
		private ulong outPos;

		// Token: 0x04000342 RID: 834
		private bool isLastPacket;

		// Token: 0x04000343 RID: 835
		private byte[] byteBuffer;
	}
}
