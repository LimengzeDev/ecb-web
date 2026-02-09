using System;
using NPOI.Util;

namespace NPOI.HSSF.Record.AutoFilter
{
	// Token: 0x020001B4 RID: 436
	public class DOPERRecord : RecordBase
	{
		// Token: 0x06000E77 RID: 3703 RVA: 0x00038B04 File Offset: 0x00036D04
		public DOPERRecord()
		{
		}

		// Token: 0x06000E78 RID: 3704 RVA: 0x00038B0C File Offset: 0x00036D0C
		public DOPERRecord(RecordInputStream in1)
		{
			this.vt = (DOPERType)in1.ReadByte();
			switch (this.vt)
			{
			case DOPERType.RKNumber:
				this.grbitSgn = (byte)in1.ReadByte();
				this._RK = new RKRecord(in1);
				in1.ReadInt();
				return;
			case DOPERType.IEEENumber:
				this.grbitSgn = (byte)in1.ReadByte();
				this._IEEENumber = in1.ReadDouble();
				return;
			case DOPERType.String:
				this.grbitSgn = (byte)in1.ReadByte();
				in1.ReadInt();
				this.CCH = (byte)in1.ReadByte();
				in1.ReadByte();
				in1.ReadShort();
				return;
			case DOPERType.BooleanOrErrors:
				this.grbitSgn = (byte)in1.ReadByte();
				this.fError = (byte)in1.ReadByte();
				this.bBoolErr = (byte)in1.ReadByte();
				in1.ReadShort();
				in1.ReadInt();
				return;
			}
			this.grbitSgn = 0;
			in1.ReadByte();
			in1.ReadLong();
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06000E79 RID: 3705 RVA: 0x00038C12 File Offset: 0x00036E12
		public override int RecordSize
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x06000E7A RID: 3706 RVA: 0x00038C18 File Offset: 0x00036E18
		public int Serialize(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)this.vt);
			switch (this.vt)
			{
			case DOPERType.RKNumber:
				out1.WriteByte((int)this.grbitSgn);
				this._RK.Serialize(out1);
				out1.WriteInt(0);
				goto IL_EC;
			case DOPERType.IEEENumber:
				out1.WriteByte((int)this.grbitSgn);
				out1.WriteDouble(this._IEEENumber);
				goto IL_EC;
			case DOPERType.String:
				out1.WriteByte((int)this.grbitSgn);
				out1.WriteInt(0);
				out1.WriteByte((int)this.CCH);
				out1.WriteByte(0);
				out1.WriteShort(0);
				goto IL_EC;
			case DOPERType.BooleanOrErrors:
				out1.WriteByte((int)this.grbitSgn);
				out1.WriteByte((int)this.fError);
				out1.WriteByte((int)this.bBoolErr);
				out1.WriteShort(0);
				out1.WriteInt(0);
				goto IL_EC;
			}
			out1.WriteByte(0);
			out1.WriteLong(0L);
			IL_EC:
			return this.RecordSize;
		}

		// Token: 0x06000E7B RID: 3707 RVA: 0x00038D17 File Offset: 0x00036F17
		public virtual Record CloneViaReserialise()
		{
			throw new NotImplementedException("Please implement it in subclass");
		}

		// Token: 0x06000E7C RID: 3708 RVA: 0x00038D24 File Offset: 0x00036F24
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndianByteArrayOutputStream littleEndianByteArrayOutputStream = new LittleEndianByteArrayOutputStream(data, offset, this.RecordSize);
			int result = this.Serialize(littleEndianByteArrayOutputStream);
			if (littleEndianByteArrayOutputStream.WriteIndex - offset != this.RecordSize)
			{
				throw new InvalidOperationException(string.Concat(new object[]
				{
					"Error in serialization of (",
					base.GetType().Name,
					"): Incorrect number of bytes written - expected ",
					this.RecordSize,
					" but got ",
					littleEndianByteArrayOutputStream.WriteIndex - offset
				}));
			}
			return result;
		}

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06000E7D RID: 3709 RVA: 0x00038DAF File Offset: 0x00036FAF
		// (set) Token: 0x06000E7E RID: 3710 RVA: 0x00038DB7 File Offset: 0x00036FB7
		public DOPERType DataType
		{
			get
			{
				return this.vt;
			}
			set
			{
				this.vt = value;
			}
		}

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06000E7F RID: 3711 RVA: 0x00038DC0 File Offset: 0x00036FC0
		// (set) Token: 0x06000E80 RID: 3712 RVA: 0x00038DC8 File Offset: 0x00036FC8
		public DOPERComparisonCode ComparisonCode
		{
			get
			{
				return (DOPERComparisonCode)this.grbitSgn;
			}
			set
			{
				this.grbitSgn = (byte)value;
			}
		}

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06000E81 RID: 3713 RVA: 0x00038DD1 File Offset: 0x00036FD1
		// (set) Token: 0x06000E82 RID: 3714 RVA: 0x00038DD9 File Offset: 0x00036FD9
		public double IEEENumber
		{
			get
			{
				return this._IEEENumber;
			}
			set
			{
				this._IEEENumber = value;
				this.vt = DOPERType.IEEENumber;
			}
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06000E83 RID: 3715 RVA: 0x00038DE9 File Offset: 0x00036FE9
		// (set) Token: 0x06000E84 RID: 3716 RVA: 0x00038DF1 File Offset: 0x00036FF1
		public RKRecord RK
		{
			get
			{
				return this._RK;
			}
			set
			{
				this._RK = value;
				this.vt = DOPERType.RKNumber;
			}
		}

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06000E85 RID: 3717 RVA: 0x00038E01 File Offset: 0x00037001
		// (set) Token: 0x06000E86 RID: 3718 RVA: 0x00038E09 File Offset: 0x00037009
		public byte LengthOfString
		{
			get
			{
				return this.CCH;
			}
			set
			{
				if (value > 252)
				{
					throw new ArgumentOutOfRangeException("The length of string must be less than or equal to 252");
				}
				this.CCH = value;
				this.vt = DOPERType.String;
			}
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06000E87 RID: 3719 RVA: 0x00038E2C File Offset: 0x0003702C
		public bool IsBooleanValue
		{
			get
			{
				return this.fError == 0;
			}
		}

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06000E88 RID: 3720 RVA: 0x00038E37 File Offset: 0x00037037
		public bool IsErrorValue
		{
			get
			{
				return this.fError == 1;
			}
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06000E89 RID: 3721 RVA: 0x00038E42 File Offset: 0x00037042
		// (set) Token: 0x06000E8A RID: 3722 RVA: 0x00038E4D File Offset: 0x0003704D
		public bool BooleanValue
		{
			get
			{
				return this.bBoolErr == 1;
			}
			set
			{
				this.bBoolErr = (value ? 1 : 0);
				this.fError = 0;
				this.vt = DOPERType.BooleanOrErrors;
			}
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06000E8B RID: 3723 RVA: 0x00038E6A File Offset: 0x0003706A
		// (set) Token: 0x06000E8C RID: 3724 RVA: 0x00038E72 File Offset: 0x00037072
		public DOPERErrorValue ErrorValue
		{
			get
			{
				return (DOPERErrorValue)this.bBoolErr;
			}
			set
			{
				this.bBoolErr = (byte)value;
				this.fError = 1;
				this.vt = DOPERType.BooleanOrErrors;
			}
		}

		// Token: 0x04000888 RID: 2184
		private DOPERType vt;

		// Token: 0x04000889 RID: 2185
		private byte grbitSgn;

		// Token: 0x0400088A RID: 2186
		private RKRecord _RK;

		// Token: 0x0400088B RID: 2187
		private double _IEEENumber;

		// Token: 0x0400088C RID: 2188
		private byte CCH;

		// Token: 0x0400088D RID: 2189
		private byte fError;

		// Token: 0x0400088E RID: 2190
		private byte bBoolErr;
	}
}
