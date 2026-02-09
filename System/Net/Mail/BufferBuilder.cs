using System;
using System.Text;

namespace System.Net.Mail
{
	// Token: 0x02000259 RID: 601
	internal class BufferBuilder
	{
		// Token: 0x060016E0 RID: 5856 RVA: 0x00075C61 File Offset: 0x00073E61
		internal BufferBuilder() : this(256)
		{
		}

		// Token: 0x060016E1 RID: 5857 RVA: 0x00075C6E File Offset: 0x00073E6E
		internal BufferBuilder(int initialSize)
		{
			this.buffer = new byte[initialSize];
		}

		// Token: 0x060016E2 RID: 5858 RVA: 0x00075C84 File Offset: 0x00073E84
		private void EnsureBuffer(int count)
		{
			if (count > this.buffer.Length - this.offset)
			{
				byte[] dst = new byte[(this.buffer.Length * 2 > this.buffer.Length + count) ? (this.buffer.Length * 2) : (this.buffer.Length + count)];
				Buffer.BlockCopy(this.buffer, 0, dst, 0, this.offset);
				this.buffer = dst;
			}
		}

		// Token: 0x060016E3 RID: 5859 RVA: 0x00075CF0 File Offset: 0x00073EF0
		internal void Append(byte value)
		{
			this.EnsureBuffer(1);
			byte[] array = this.buffer;
			int num = this.offset;
			this.offset = num + 1;
			array[num] = value;
		}

		// Token: 0x060016E4 RID: 5860 RVA: 0x00075D1D File Offset: 0x00073F1D
		internal void Append(byte[] value)
		{
			this.Append(value, 0, value.Length);
		}

		// Token: 0x060016E5 RID: 5861 RVA: 0x00075D2A File Offset: 0x00073F2A
		internal void Append(byte[] value, int offset, int count)
		{
			this.EnsureBuffer(count);
			Buffer.BlockCopy(value, offset, this.buffer, this.offset, count);
			this.offset += count;
		}

		// Token: 0x060016E6 RID: 5862 RVA: 0x00075D55 File Offset: 0x00073F55
		internal void Append(string value)
		{
			this.Append(value, false);
		}

		// Token: 0x060016E7 RID: 5863 RVA: 0x00075D5F File Offset: 0x00073F5F
		internal void Append(string value, bool allowUnicode)
		{
			if (string.IsNullOrEmpty(value))
			{
				return;
			}
			this.Append(value, 0, value.Length, allowUnicode);
		}

		// Token: 0x060016E8 RID: 5864 RVA: 0x00075D7C File Offset: 0x00073F7C
		internal void Append(string value, int offset, int count, bool allowUnicode)
		{
			if (allowUnicode)
			{
				byte[] bytes = Encoding.UTF8.GetBytes(value.ToCharArray(), offset, count);
				this.Append(bytes);
				return;
			}
			this.Append(value, offset, count);
		}

		// Token: 0x060016E9 RID: 5865 RVA: 0x00075DB4 File Offset: 0x00073FB4
		internal void Append(string value, int offset, int count)
		{
			this.EnsureBuffer(count);
			for (int i = 0; i < count; i++)
			{
				char c = value[offset + i];
				if (c > 'ÿ')
				{
					throw new FormatException(SR.GetString("MailHeaderFieldInvalidCharacter", new object[]
					{
						c
					}));
				}
				this.buffer[this.offset + i] = (byte)c;
			}
			this.offset += count;
		}

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x060016EA RID: 5866 RVA: 0x00075E24 File Offset: 0x00074024
		internal int Length
		{
			get
			{
				return this.offset;
			}
		}

		// Token: 0x060016EB RID: 5867 RVA: 0x00075E2C File Offset: 0x0007402C
		internal byte[] GetBuffer()
		{
			return this.buffer;
		}

		// Token: 0x060016EC RID: 5868 RVA: 0x00075E34 File Offset: 0x00074034
		internal void Reset()
		{
			this.offset = 0;
		}

		// Token: 0x04001757 RID: 5975
		private byte[] buffer;

		// Token: 0x04001758 RID: 5976
		private int offset;
	}
}
