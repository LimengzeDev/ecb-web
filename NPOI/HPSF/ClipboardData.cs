using System;
using System.IO;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x0200000E RID: 14
	public class ClipboardData
	{
		// Token: 0x06000058 RID: 88 RVA: 0x000031DC File Offset: 0x000013DC
		public ClipboardData(byte[] data, int offset)
		{
			int @int = LittleEndian.GetInt(data, offset);
			if (@int < 4)
			{
				this._format = 0;
				this._value = new byte[0];
				return;
			}
			this._format = LittleEndian.GetInt(data, offset + 4);
			this._value = LittleEndian.GetByteArray(data, offset + 8, @int - 4);
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00003230 File Offset: 0x00001430
		public int Size
		{
			get
			{
				return 8 + this._value.Length;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600005A RID: 90 RVA: 0x0000323C File Offset: 0x0000143C
		public byte[] Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00003244 File Offset: 0x00001444
		public byte[] ToByteArray()
		{
			byte[] array = new byte[this.Size];
			LittleEndian.PutInt(array, 0, 4 + this._value.Length);
			LittleEndian.PutInt(array, 4, this._format);
			Array.Copy(this._value, 0, array, 8, this._value.Length);
			return array;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00003292 File Offset: 0x00001492
		public int Write(Stream out1)
		{
			LittleEndian.PutInt(4 + this._value.Length, out1);
			LittleEndian.PutInt(this._format, out1);
			out1.Write(this._value, 0, this._value.Length);
			return 8 + this._value.Length;
		}

		// Token: 0x0400002E RID: 46
		private int _format;

		// Token: 0x0400002F RID: 47
		private byte[] _value;
	}
}
