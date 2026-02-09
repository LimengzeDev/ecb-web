using System;
using System.Globalization;
using System.IO;

namespace NPOI.Util
{
	// Token: 0x02000582 RID: 1410
	public class IntegerField : FixedField
	{
		// Token: 0x06002FC7 RID: 12231 RVA: 0x0009BC73 File Offset: 0x00099E73
		public IntegerField(int offset)
		{
			if (offset < 0)
			{
				throw new IndexOutOfRangeException("negative offset");
			}
			this._offset = offset;
		}

		// Token: 0x06002FC8 RID: 12232 RVA: 0x0009BC91 File Offset: 0x00099E91
		public IntegerField(int offset, int value) : this(offset)
		{
			this._value = value;
		}

		// Token: 0x06002FC9 RID: 12233 RVA: 0x0009BCA1 File Offset: 0x00099EA1
		public IntegerField(int offset, byte[] data) : this(offset)
		{
			this.ReadFromBytes(data);
		}

		// Token: 0x06002FCA RID: 12234 RVA: 0x0009BCB1 File Offset: 0x00099EB1
		public IntegerField(int offset, int value, byte[] data) : this(offset)
		{
			this.Set(value, data);
		}

		// Token: 0x17000CF4 RID: 3316
		// (get) Token: 0x06002FCB RID: 12235 RVA: 0x0009BCC2 File Offset: 0x00099EC2
		// (set) Token: 0x06002FCC RID: 12236 RVA: 0x0009BCCA File Offset: 0x00099ECA
		public int Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value;
			}
		}

		// Token: 0x06002FCD RID: 12237 RVA: 0x0009BCD3 File Offset: 0x00099ED3
		public void Set(int value, byte[] data)
		{
			this._value = value;
			this.WriteToBytes(data);
		}

		// Token: 0x06002FCE RID: 12238 RVA: 0x0009BCE3 File Offset: 0x00099EE3
		public void ReadFromBytes(byte[] data)
		{
			this._value = LittleEndian.GetInt(data, this._offset);
		}

		// Token: 0x06002FCF RID: 12239 RVA: 0x0009BCF7 File Offset: 0x00099EF7
		public void ReadFromStream(Stream stream)
		{
			this._value = LittleEndian.ReadInt(stream);
		}

		// Token: 0x06002FD0 RID: 12240 RVA: 0x0009BD05 File Offset: 0x00099F05
		public void WriteToBytes(byte[] data)
		{
			LittleEndian.PutInt(data, this._offset, this._value);
		}

		// Token: 0x06002FD1 RID: 12241 RVA: 0x0009BD19 File Offset: 0x00099F19
		public static void Write(int offset, int value, byte[] data)
		{
			LittleEndian.PutInt(data, offset, value);
		}

		// Token: 0x06002FD2 RID: 12242 RVA: 0x0009BD23 File Offset: 0x00099F23
		public override string ToString()
		{
			return Convert.ToString(this._value, CultureInfo.CurrentCulture);
		}

		// Token: 0x040017DC RID: 6108
		private int _value;

		// Token: 0x040017DD RID: 6109
		private int _offset;
	}
}
