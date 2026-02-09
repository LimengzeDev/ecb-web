using System;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x02000019 RID: 25
	public class UnicodeString
	{
		// Token: 0x0600008C RID: 140 RVA: 0x00003E2C File Offset: 0x0000202C
		public UnicodeString(byte[] data, int offset)
		{
			int @int = LittleEndian.GetInt(data, offset);
			int offset2 = offset + 4;
			if (!this.validLength(@int, data, offset2))
			{
				bool flag = false;
				int num = offset % 4;
				if (num != 0)
				{
					offset += num;
					@int = LittleEndian.GetInt(data, offset);
					offset2 = offset + 4;
					flag = this.validLength(@int, data, offset2);
				}
				if (!flag)
				{
					throw new IllegalPropertySetDataException("UnicodeString started at offset #" + offset + " is not NULL-terminated");
				}
			}
			if (@int == 0)
			{
				this._value = new byte[0];
				return;
			}
			this._value = LittleEndian.GetByteArray(data, offset2, @int * 2);
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00003EB8 File Offset: 0x000020B8
		private bool validLength(int length, byte[] data, int offset)
		{
			if (length == 0)
			{
				return true;
			}
			int num = offset + length * 2;
			return num <= data.Length && data[num - 1] == 0 && data[num - 2] == 0;
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00003EE7 File Offset: 0x000020E7
		public int Size
		{
			get
			{
				return 4 + this._value.Length;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600008F RID: 143 RVA: 0x00003EF3 File Offset: 0x000020F3
		public byte[] Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00003EFC File Offset: 0x000020FC
		public string ToJavaString()
		{
			if (this._value.Length == 0)
			{
				return null;
			}
			string fromUnicodeLE = StringUtil.GetFromUnicodeLE(this._value, 0, this._value.Length >> 1);
			int num = fromUnicodeLE.IndexOf('\0');
			if (num == -1)
			{
				return fromUnicodeLE;
			}
			int num2 = fromUnicodeLE.Length - 1;
			return fromUnicodeLE.Substring(0, num);
		}

		// Token: 0x0400004B RID: 75
		private byte[] _value;
	}
}
