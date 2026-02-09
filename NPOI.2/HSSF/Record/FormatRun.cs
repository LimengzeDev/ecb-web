using System;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002F2 RID: 754
	public class FormatRun : IComparable<FormatRun>
	{
		// Token: 0x06001BCB RID: 7115 RVA: 0x0004F198 File Offset: 0x0004D398
		public FormatRun(short character, short fontIndex)
		{
			this._character = character;
			this._fontIndex = fontIndex;
		}

		// Token: 0x06001BCC RID: 7116 RVA: 0x0004F1AE File Offset: 0x0004D3AE
		public FormatRun(LittleEndianInput in1) : this(in1.ReadShort(), in1.ReadShort())
		{
		}

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x06001BCD RID: 7117 RVA: 0x0004F1C2 File Offset: 0x0004D3C2
		public short CharacterPos
		{
			get
			{
				return this._character;
			}
		}

		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x06001BCE RID: 7118 RVA: 0x0004F1CA File Offset: 0x0004D3CA
		public short FontIndex
		{
			get
			{
				return this._fontIndex;
			}
		}

		// Token: 0x06001BCF RID: 7119 RVA: 0x0004F1D4 File Offset: 0x0004D3D4
		public override bool Equals(object o)
		{
			if (!(o is FormatRun))
			{
				return false;
			}
			FormatRun formatRun = (FormatRun)o;
			return this._character == formatRun._character && this._fontIndex == formatRun._fontIndex;
		}

		// Token: 0x06001BD0 RID: 7120 RVA: 0x0004F210 File Offset: 0x0004D410
		public int CompareTo(FormatRun r)
		{
			if (this._character == r._character && this._fontIndex == r._fontIndex)
			{
				return 0;
			}
			if (this._character == r._character)
			{
				return (int)(this._fontIndex - r._fontIndex);
			}
			return (int)(this._character - r._character);
		}

		// Token: 0x06001BD1 RID: 7121 RVA: 0x0004F264 File Offset: 0x0004D464
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				"character=",
				this._character,
				",fontIndex=",
				this._fontIndex
			});
		}

		// Token: 0x06001BD2 RID: 7122 RVA: 0x0004F2AA File Offset: 0x0004D4AA
		public void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this._character);
			out1.WriteShort((int)this._fontIndex);
		}

		// Token: 0x04000D37 RID: 3383
		internal short _character;

		// Token: 0x04000D38 RID: 3384
		internal short _fontIndex;
	}
}
