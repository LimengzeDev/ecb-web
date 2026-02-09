using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Google.ProtocolBuffers
{
	// Token: 0x02000014 RID: 20
	public sealed class ByteString : IEnumerable<byte>, IEnumerable, IEquatable<ByteString>
	{
		// Token: 0x060000EC RID: 236 RVA: 0x00002EE9 File Offset: 0x000010E9
		internal static ByteString AttachBytes(byte[] bytes)
		{
			return new ByteString(bytes);
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00002EF1 File Offset: 0x000010F1
		private ByteString(byte[] bytes)
		{
			this.bytes = bytes;
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000EE RID: 238 RVA: 0x00002F00 File Offset: 0x00001100
		public static ByteString Empty
		{
			get
			{
				return ByteString.empty;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000EF RID: 239 RVA: 0x00002F07 File Offset: 0x00001107
		public int Length
		{
			get
			{
				return this.bytes.Length;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x00002F11 File Offset: 0x00001111
		public bool IsEmpty
		{
			get
			{
				return this.Length == 0;
			}
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00002F1C File Offset: 0x0000111C
		public byte[] ToByteArray()
		{
			return (byte[])this.bytes.Clone();
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00002F2E File Offset: 0x0000112E
		public string ToBase64()
		{
			return Convert.ToBase64String(this.bytes);
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00002F3B File Offset: 0x0000113B
		public static ByteString FromBase64(string bytes)
		{
			return new ByteString(Convert.FromBase64String(bytes));
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00002F48 File Offset: 0x00001148
		public static ByteString CopyFrom(byte[] bytes)
		{
			return new ByteString((byte[])bytes.Clone());
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00002F5C File Offset: 0x0000115C
		public static ByteString CopyFrom(byte[] bytes, int offset, int count)
		{
			byte[] dst = new byte[count];
			ByteArray.Copy(bytes, offset, dst, 0, count);
			return new ByteString(dst);
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00002F80 File Offset: 0x00001180
		public static ByteString CopyFrom(string text, Encoding encoding)
		{
			return new ByteString(encoding.GetBytes(text));
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00002F8E File Offset: 0x0000118E
		public static ByteString CopyFromUtf8(string text)
		{
			return ByteString.CopyFrom(text, Encoding.UTF8);
		}

		// Token: 0x17000037 RID: 55
		public byte this[int index]
		{
			get
			{
				return this.bytes[index];
			}
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00002FA5 File Offset: 0x000011A5
		public string ToString(Encoding encoding)
		{
			return encoding.GetString(this.bytes, 0, this.bytes.Length);
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00002FBC File Offset: 0x000011BC
		public string ToStringUtf8()
		{
			return this.ToString(Encoding.UTF8);
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00002FC9 File Offset: 0x000011C9
		public IEnumerator<byte> GetEnumerator()
		{
			return ((IEnumerable<byte>)this.bytes).GetEnumerator();
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00002FDB File Offset: 0x000011DB
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00002FE3 File Offset: 0x000011E3
		public CodedInputStream CreateCodedInput()
		{
			return CodedInputStream.CreateInstance(this.bytes);
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00002FF0 File Offset: 0x000011F0
		public override bool Equals(object obj)
		{
			ByteString other = obj as ByteString;
			return obj != null && this.Equals(other);
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00003010 File Offset: 0x00001210
		public override int GetHashCode()
		{
			int num = 23;
			foreach (byte b in this.bytes)
			{
				num = (num << 8 | (int)b);
			}
			return num;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00003040 File Offset: 0x00001240
		public bool Equals(ByteString other)
		{
			if (other.bytes.Length != this.bytes.Length)
			{
				return false;
			}
			for (int i = 0; i < this.bytes.Length; i++)
			{
				if (other.bytes[i] != this.bytes[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00003089 File Offset: 0x00001289
		internal void WriteRawBytesTo(CodedOutputStream outputStream)
		{
			outputStream.WriteRawBytes(this.bytes, 0, this.bytes.Length);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x000030A0 File Offset: 0x000012A0
		public void CopyTo(byte[] array, int position)
		{
			ByteArray.Copy(this.bytes, 0, array, position, this.bytes.Length);
		}

		// Token: 0x06000103 RID: 259 RVA: 0x000030B8 File Offset: 0x000012B8
		public void WriteTo(Stream outputStream)
		{
			outputStream.Write(this.bytes, 0, this.bytes.Length);
		}

		// Token: 0x0400000A RID: 10
		private static readonly ByteString empty = new ByteString(new byte[0]);

		// Token: 0x0400000B RID: 11
		private readonly byte[] bytes;

		// Token: 0x02000015 RID: 21
		internal sealed class CodedBuilder
		{
			// Token: 0x06000105 RID: 261 RVA: 0x000030E1 File Offset: 0x000012E1
			internal CodedBuilder(int size)
			{
				this.buffer = new byte[size];
				this.output = CodedOutputStream.CreateInstance(this.buffer);
			}

			// Token: 0x06000106 RID: 262 RVA: 0x00003106 File Offset: 0x00001306
			internal ByteString Build()
			{
				this.output.CheckNoSpaceLeft();
				return new ByteString(this.buffer);
			}

			// Token: 0x17000038 RID: 56
			// (get) Token: 0x06000107 RID: 263 RVA: 0x0000311E File Offset: 0x0000131E
			internal CodedOutputStream CodedOutput
			{
				get
				{
					return this.output;
				}
			}

			// Token: 0x0400000C RID: 12
			private readonly CodedOutputStream output;

			// Token: 0x0400000D RID: 13
			private readonly byte[] buffer;
		}
	}
}
