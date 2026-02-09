using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.PivotTable
{
	// Token: 0x0200028E RID: 654
	public class PageItemRecord : StandardRecord
	{
		// Token: 0x06001896 RID: 6294 RVA: 0x00056F6C File Offset: 0x0005516C
		public PageItemRecord(RecordInputStream in1)
		{
			int remaining = in1.Remaining;
			if (remaining % 6 != 0)
			{
				throw new RecordFormatException("Bad data size " + remaining);
			}
			int num = remaining / 6;
			PageItemRecord.FieldInfo[] array = new PageItemRecord.FieldInfo[num];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new PageItemRecord.FieldInfo(in1);
			}
			this._fieldInfos = array;
		}

		// Token: 0x06001897 RID: 6295 RVA: 0x00056FCC File Offset: 0x000551CC
		public override void Serialize(ILittleEndianOutput out1)
		{
			for (int i = 0; i < this._fieldInfos.Length; i++)
			{
				this._fieldInfos[i].Serialize(out1);
			}
		}

		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x06001898 RID: 6296 RVA: 0x00056FFA File Offset: 0x000551FA
		protected override int DataSize
		{
			get
			{
				return this._fieldInfos.Length * 6;
			}
		}

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x06001899 RID: 6297 RVA: 0x00057006 File Offset: 0x00055206
		public override short Sid
		{
			get
			{
				return 182;
			}
		}

		// Token: 0x0600189A RID: 6298 RVA: 0x00057010 File Offset: 0x00055210
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SXPI]\n");
			for (int i = 0; i < this._fieldInfos.Length; i++)
			{
				stringBuilder.Append("    item[").Append(i).Append("]=");
				this._fieldInfos[i].AppendDebugInfo(stringBuilder);
				stringBuilder.Append('\n');
			}
			stringBuilder.Append("[/SXPI]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x04000E54 RID: 3668
		public const short sid = 182;

		// Token: 0x04000E55 RID: 3669
		private PageItemRecord.FieldInfo[] _fieldInfos;

		// Token: 0x0200028F RID: 655
		private class FieldInfo
		{
			// Token: 0x0600189B RID: 6299 RVA: 0x00057087 File Offset: 0x00055287
			public FieldInfo(RecordInputStream in1)
			{
				this._isxvi = (int)in1.ReadShort();
				this._isxvd = (int)in1.ReadShort();
				this._idObj = (int)in1.ReadShort();
			}

			// Token: 0x0600189C RID: 6300 RVA: 0x000570B3 File Offset: 0x000552B3
			internal void Serialize(ILittleEndianOutput out1)
			{
				out1.WriteShort(this._isxvi);
				out1.WriteShort(this._isxvd);
				out1.WriteShort(this._idObj);
			}

			// Token: 0x0600189D RID: 6301 RVA: 0x000570DC File Offset: 0x000552DC
			public void AppendDebugInfo(StringBuilder sb)
			{
				sb.Append('(');
				sb.Append("isxvi=").Append(HexDump.ShortToHex(this._isxvi));
				sb.Append(" isxvd=").Append(HexDump.ShortToHex(this._isxvd));
				sb.Append(" idObj=").Append(HexDump.ShortToHex(this._idObj));
				sb.Append(')');
			}

			// Token: 0x04000E56 RID: 3670
			public const int ENCODED_SIZE = 6;

			// Token: 0x04000E57 RID: 3671
			private int _isxvi;

			// Token: 0x04000E58 RID: 3672
			private int _isxvd;

			// Token: 0x04000E59 RID: 3673
			private int _idObj;
		}
	}
}
