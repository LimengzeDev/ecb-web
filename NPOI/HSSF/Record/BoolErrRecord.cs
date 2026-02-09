using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020001BC RID: 444
	public class BoolErrRecord : CellRecord
	{
		// Token: 0x06000ED7 RID: 3799 RVA: 0x000397A8 File Offset: 0x000379A8
		public BoolErrRecord()
		{
		}

		// Token: 0x06000ED8 RID: 3800 RVA: 0x000397B0 File Offset: 0x000379B0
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

		// Token: 0x06000ED9 RID: 3801 RVA: 0x0003985C File Offset: 0x00037A5C
		public void SetValue(bool value)
		{
			this._value = (value ? 1 : 0);
			this._isError = false;
		}

		// Token: 0x06000EDA RID: 3802 RVA: 0x00039874 File Offset: 0x00037A74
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

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06000EDB RID: 3803 RVA: 0x000398D6 File Offset: 0x00037AD6
		public bool BooleanValue
		{
			get
			{
				return this._value != 0;
			}
		}

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06000EDC RID: 3804 RVA: 0x000398E4 File Offset: 0x00037AE4
		public byte ErrorValue
		{
			get
			{
				return (byte)this._value;
			}
		}

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06000EDD RID: 3805 RVA: 0x000398ED File Offset: 0x00037AED
		public bool IsBoolean
		{
			get
			{
				return !this._isError;
			}
		}

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06000EDE RID: 3806 RVA: 0x000398F8 File Offset: 0x00037AF8
		public bool IsError
		{
			get
			{
				return this._isError;
			}
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06000EDF RID: 3807 RVA: 0x00039900 File Offset: 0x00037B00
		protected override string RecordName
		{
			get
			{
				return "BOOLERR";
			}
		}

		// Token: 0x06000EE0 RID: 3808 RVA: 0x00039908 File Offset: 0x00037B08
		protected override void AppendValueText(StringBuilder buffer)
		{
			if (this.IsBoolean)
			{
				buffer.Append("    .boolValue   = ").Append(this.BooleanValue).Append("\n");
				return;
			}
			buffer.Append("    .errCode     = ").Append(this.ErrorValue).Append("\n");
		}

		// Token: 0x06000EE1 RID: 3809 RVA: 0x00039960 File Offset: 0x00037B60
		protected override void SerializeValue(ILittleEndianOutput out1)
		{
			out1.WriteByte(this._value);
			out1.WriteByte(this._isError ? 1 : 0);
		}

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06000EE2 RID: 3810 RVA: 0x00039980 File Offset: 0x00037B80
		protected override int ValueDataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06000EE3 RID: 3811 RVA: 0x00039983 File Offset: 0x00037B83
		public override short Sid
		{
			get
			{
				return 517;
			}
		}

		// Token: 0x06000EE4 RID: 3812 RVA: 0x0003998C File Offset: 0x00037B8C
		public override object Clone()
		{
			BoolErrRecord boolErrRecord = new BoolErrRecord();
			base.CopyBaseFields(boolErrRecord);
			boolErrRecord._value = this._value;
			boolErrRecord._isError = this._isError;
			return boolErrRecord;
		}

		// Token: 0x040008B0 RID: 2224
		public const short sid = 517;

		// Token: 0x040008B1 RID: 2225
		private int _value;

		// Token: 0x040008B2 RID: 2226
		private bool _isError;
	}
}
