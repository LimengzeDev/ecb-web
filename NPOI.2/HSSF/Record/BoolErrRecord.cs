using System;
using System.Text;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000339 RID: 825
	public class BoolErrRecord : CellRecord
	{
		// Token: 0x06001EE5 RID: 7909 RVA: 0x00058FDC File Offset: 0x000571DC
		public BoolErrRecord()
		{
		}

		// Token: 0x06001EE6 RID: 7910 RVA: 0x00058FE4 File Offset: 0x000571E4
		public BoolErrRecord(RecordInputStream in1) : base(in1)
		{
			switch (in1.Remaining)
			{
			case 2:
				this._value = in1.ReadByte();
				break;
			case 3:
				this._value = in1.ReadUShort();
				break;
			default:
				throw new RecordFormatException("Unexpected size (" + in1.Remaining + ") for BOOLERR record.");
			}
			int num = in1.ReadUByte();
			switch (num)
			{
			case 0:
				this._isError = false;
				return;
			case 1:
				this._isError = true;
				return;
			default:
				throw new RecordFormatException("Unexpected isError flag (" + num + ") for BOOLERR record.");
			}
		}

		// Token: 0x06001EE7 RID: 7911 RVA: 0x00059090 File Offset: 0x00057290
		public void SetValue(bool value)
		{
			this._value = (value ? 1 : 0);
			this._isError = false;
		}

		// Token: 0x06001EE8 RID: 7912 RVA: 0x000590A8 File Offset: 0x000572A8
		public void SetValue(byte value)
		{
			if (value <= 15)
			{
				if (value != 0 && value != 7 && value != 15)
				{
					goto IL_40;
				}
			}
			else if (value <= 29)
			{
				if (value != 23 && value != 29)
				{
					goto IL_40;
				}
			}
			else if (value != 36 && value != 42)
			{
				goto IL_40;
			}
			this._value = (int)value;
			this._isError = true;
			return;
			IL_40:
			throw new ArgumentException("Error Value can only be 0,7,15,23,29,36 or 42. It cannot be " + value);
		}

		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x06001EE9 RID: 7913 RVA: 0x0005910A File Offset: 0x0005730A
		public bool BooleanValue
		{
			get
			{
				return this._value != 0;
			}
		}

		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x06001EEA RID: 7914 RVA: 0x00059118 File Offset: 0x00057318
		public byte ErrorValue
		{
			get
			{
				return (byte)this._value;
			}
		}

		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x06001EEB RID: 7915 RVA: 0x00059121 File Offset: 0x00057321
		public bool IsBoolean
		{
			get
			{
				return !this._isError;
			}
		}

		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x06001EEC RID: 7916 RVA: 0x0005912C File Offset: 0x0005732C
		public bool IsError
		{
			get
			{
				return this._isError;
			}
		}

		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x06001EED RID: 7917 RVA: 0x00059134 File Offset: 0x00057334
		protected override string RecordName
		{
			get
			{
				return "BOOLERR";
			}
		}

		// Token: 0x06001EEE RID: 7918 RVA: 0x0005913C File Offset: 0x0005733C
		protected override void AppendValueText(StringBuilder buffer)
		{
			if (this.IsBoolean)
			{
				buffer.Append("    .boolValue   = ").Append(this.BooleanValue).Append("\n");
				return;
			}
			buffer.Append("    .errCode     = ").Append(this.ErrorValue).Append("\n");
		}

		// Token: 0x06001EEF RID: 7919 RVA: 0x00059194 File Offset: 0x00057394
		protected override void SerializeValue(LittleEndianOutput out1)
		{
			out1.WriteByte(this._value);
			out1.WriteByte(this._isError ? 1 : 0);
		}

		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x06001EF0 RID: 7920 RVA: 0x000591B4 File Offset: 0x000573B4
		protected override int ValueDataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x06001EF1 RID: 7921 RVA: 0x000591B7 File Offset: 0x000573B7
		public override short Sid
		{
			get
			{
				return 517;
			}
		}

		// Token: 0x06001EF2 RID: 7922 RVA: 0x000591C0 File Offset: 0x000573C0
		public override object Clone()
		{
			BoolErrRecord boolErrRecord = new BoolErrRecord();
			base.CopyBaseFields(boolErrRecord);
			boolErrRecord._value = this._value;
			boolErrRecord._isError = this._isError;
			return boolErrRecord;
		}

		// Token: 0x04000EFE RID: 3838
		public const short sid = 517;

		// Token: 0x04000EFF RID: 3839
		private int _value;

		// Token: 0x04000F00 RID: 3840
		private bool _isError;
	}
}
