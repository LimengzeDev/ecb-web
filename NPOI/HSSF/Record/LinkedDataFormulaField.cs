using System;
using System.Text;
using NPOI.SS.Formula.PTG;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200027A RID: 634
	public class LinkedDataFormulaField
	{
		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x060017B8 RID: 6072 RVA: 0x000540FC File Offset: 0x000522FC
		public int Size
		{
			get
			{
				return 2 + Ptg.GetEncodedSize(this.formulaTokens);
			}
		}

		// Token: 0x060017B9 RID: 6073 RVA: 0x0005410C File Offset: 0x0005230C
		public int FillField(RecordInputStream in1)
		{
			short num = in1.ReadShort();
			this.formulaTokens = Ptg.ReadTokens((int)num, in1);
			return (int)(num + 2);
		}

		// Token: 0x060017BA RID: 6074 RVA: 0x00054130 File Offset: 0x00052330
		public void toString(StringBuilder buffer)
		{
			for (int i = 0; i < this.formulaTokens.Length; i++)
			{
				buffer.Append("Formula ").Append(i).Append("=").Append(this.formulaTokens[i].ToString()).Append("\n");
			}
		}

		// Token: 0x060017BB RID: 6075 RVA: 0x00054188 File Offset: 0x00052388
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			this.toString(stringBuilder);
			return stringBuilder.ToString();
		}

		// Token: 0x060017BC RID: 6076 RVA: 0x000541A8 File Offset: 0x000523A8
		public int SerializeField(int offset, byte[] data)
		{
			int size = this.Size;
			LittleEndian.PutShort(data, offset, (short)(size - 2));
			int num = offset + 2;
			num += Ptg.SerializePtgs(this.formulaTokens, data, num);
			return size;
		}

		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x060017BD RID: 6077 RVA: 0x000541DC File Offset: 0x000523DC
		// (set) Token: 0x060017BE RID: 6078 RVA: 0x000541EE File Offset: 0x000523EE
		public Ptg[] FormulaTokens
		{
			get
			{
				return (Ptg[])this.formulaTokens.Clone();
			}
			set
			{
				this.formulaTokens = (Ptg[])value.Clone();
			}
		}

		// Token: 0x060017BF RID: 6079 RVA: 0x00054204 File Offset: 0x00052404
		public LinkedDataFormulaField Copy()
		{
			return new LinkedDataFormulaField
			{
				formulaTokens = this.FormulaTokens
			};
		}

		// Token: 0x04000DD8 RID: 3544
		private Ptg[] formulaTokens;
	}
}
