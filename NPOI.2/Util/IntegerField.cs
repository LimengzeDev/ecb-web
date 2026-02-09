using System;
using System.IO;

namespace NPOI.Util
{
	// Token: 0x02000284 RID: 644
	public class IntegerField : FixedField
	{
		// Token: 0x06001757 RID: 5975 RVA: 0x0004174F File Offset: 0x0003F94F
		public IntegerField(int offset)
		{
			if (offset < 0)
			{
				throw new IndexOutOfRangeException("negative offset");
			}
			this._offset = offset;
		}

		// Token: 0x06001758 RID: 5976 RVA: 0x0004176D File Offset: 0x0003F96D
		public IntegerField(int offset, int value) : this(offset)
		{
			this._value = value;
		}

		// Token: 0x06001759 RID: 5977 RVA: 0x0004177D File Offset: 0x0003F97D
		public IntegerField(int offset, byte[] data)
		{
			this._offset = offset;
			this.ReadFromBytes(data);
		}

		// Token: 0x0600175A RID: 5978 RVA: 0x00041793 File Offset: 0x0003F993
		public IntegerField(int offset, int value, byte[] data)
		{
			this._offset = offset;
			this.Set(value, data);
		}

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x0600175B RID: 5979 RVA: 0x000417AA File Offset: 0x0003F9AA
		// (set) Token: 0x0600175C RID: 5980 RVA: 0x000417B2 File Offset: 0x0003F9B2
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

		// Token: 0x0600175D RID: 5981 RVA: 0x000417BB File Offset: 0x0003F9BB
		public void Set(int value, byte[] data)
		{
			this._value = value;
			this.WriteToBytes(data);
		}

		// Token: 0x0600175E RID: 5982 RVA: 0x000417CB File Offset: 0x0003F9CB
		public void ReadFromBytes(byte[] data)
		{
			this._value = LittleEndian.GetInt(data, this._offset);
		}

		// Token: 0x0600175F RID: 5983 RVA: 0x000417DF File Offset: 0x0003F9DF
		public void ReadFromStream(Stream stream)
		{
			this._value = LittleEndian.ReadInt(stream);
		}

		// Token: 0x06001760 RID: 5984 RVA: 0x000417ED File Offset: 0x0003F9ED
		public void WriteToBytes(byte[] data)
		{
			LittleEndian.PutInt(data, this._offset, this._value);
		}

		// Token: 0x06001761 RID: 5985 RVA: 0x00041801 File Offset: 0x0003FA01
		public override string ToString()
		{
			return Convert.ToString(this._value);
		}

		// Token: 0x04000B3C RID: 2876
		private int _value;

		// Token: 0x04000B3D RID: 2877
		private int _offset;
	}
}
