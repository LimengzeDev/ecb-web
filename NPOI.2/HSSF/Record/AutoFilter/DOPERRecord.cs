using System;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.AutoFilter
{
	// Token: 0x02000045 RID: 69
	public class DOPERRecord : RecordBase
	{
		// Token: 0x06000236 RID: 566 RVA: 0x00006747 File Offset: 0x00004947
		public DOPERRecord()
		{
		}

		// Token: 0x06000237 RID: 567 RVA: 0x00006750 File Offset: 0x00004950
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

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000238 RID: 568 RVA: 0x00006856 File Offset: 0x00004A56
		public int RecordSize
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000685C File Offset: 0x00004A5C
		public int Serialize(LittleEndianOutput out1)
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

		// Token: 0x0600023A RID: 570 RVA: 0x0000695B File Offset: 0x00004B5B
		public virtual Record CloneViaReserialise()
		{
			throw new NotImplementedException("Please implement it in subclass");
		}

		// Token: 0x0600023B RID: 571 RVA: 0x00006968 File Offset: 0x00004B68
		public int Serialize(int offset, byte[] data)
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

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x0600023C RID: 572 RVA: 0x000069F3 File Offset: 0x00004BF3
		// (set) Token: 0x0600023D RID: 573 RVA: 0x000069FB File Offset: 0x00004BFB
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

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x0600023E RID: 574 RVA: 0x00006A04 File Offset: 0x00004C04
		// (set) Token: 0x0600023F RID: 575 RVA: 0x00006A0C File Offset: 0x00004C0C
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

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000240 RID: 576 RVA: 0x00006A15 File Offset: 0x00004C15
		// (set) Token: 0x06000241 RID: 577 RVA: 0x00006A1D File Offset: 0x00004C1D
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

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000242 RID: 578 RVA: 0x00006A2D File Offset: 0x00004C2D
		// (set) Token: 0x06000243 RID: 579 RVA: 0x00006A35 File Offset: 0x00004C35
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

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000244 RID: 580 RVA: 0x00006A45 File Offset: 0x00004C45
		// (set) Token: 0x06000245 RID: 581 RVA: 0x00006A4D File Offset: 0x00004C4D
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

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000246 RID: 582 RVA: 0x00006A70 File Offset: 0x00004C70
		public bool IsBooleanValue
		{
			get
			{
				return this.fError == 0;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000247 RID: 583 RVA: 0x00006A7B File Offset: 0x00004C7B
		public bool IsErrorValue
		{
			get
			{
				return this.fError == 1;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000248 RID: 584 RVA: 0x00006A86 File Offset: 0x00004C86
		// (set) Token: 0x06000249 RID: 585 RVA: 0x00006A91 File Offset: 0x00004C91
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

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x0600024A RID: 586 RVA: 0x00006AAE File Offset: 0x00004CAE
		// (set) Token: 0x0600024B RID: 587 RVA: 0x00006AB6 File Offset: 0x00004CB6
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

		// Token: 0x04000122 RID: 290
		private DOPERType vt;

		// Token: 0x04000123 RID: 291
		private byte grbitSgn;

		// Token: 0x04000124 RID: 292
		private RKRecord _RK;

		// Token: 0x04000125 RID: 293
		private double _IEEENumber;

		// Token: 0x04000126 RID: 294
		private byte CCH;

		// Token: 0x04000127 RID: 295
		private byte fError;

		// Token: 0x04000128 RID: 296
		private byte bBoolErr;
	}
}
