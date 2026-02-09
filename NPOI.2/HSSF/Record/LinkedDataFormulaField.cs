using System;
using System.Text;
using NPOI.HSSF.Record.Formula;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020003C3 RID: 963
	public class LinkedDataFormulaField
	{
		// Token: 0x170009B6 RID: 2486
		// (get) Token: 0x060022FE RID: 8958 RVA: 0x00067895 File Offset: 0x00065A95
		public int Size
		{
			get
			{
				return 2 + Ptg.GetEncodedSize(this.formulaTokens);
			}
		}

		// Token: 0x060022FF RID: 8959 RVA: 0x000678A4 File Offset: 0x00065AA4
		public int FillField(RecordInputStream in1)
		{
			short num = in1.ReadShort();
			this.formulaTokens = Ptg.ReadTokens((int)num, in1);
			return (int)(num + 2);
		}

		// Token: 0x06002300 RID: 8960 RVA: 0x000678C8 File Offset: 0x00065AC8
		public void toString(StringBuilder buffer)
		{
			for (int i = 0; i < this.formulaTokens.Length; i++)
			{
				buffer.Append("Formula ").Append(i).Append("=").Append(this.formulaTokens[i].ToString()).Append("\n");
			}
		}

		// Token: 0x06002301 RID: 8961 RVA: 0x00067920 File Offset: 0x00065B20
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			this.toString(stringBuilder);
			return stringBuilder.ToString();
		}

		// Token: 0x06002302 RID: 8962 RVA: 0x00067940 File Offset: 0x00065B40
		public int SerializeField(int offset, byte[] data)
		{
			int size = this.Size;
			LittleEndian.PutShort(data, offset, (short)(size - 2));
			int num = offset + 2;
			num += Ptg.SerializePtgs(this.formulaTokens, data, num);
			return size;
		}

		// Token: 0x170009B7 RID: 2487
		// (get) Token: 0x06002303 RID: 8963 RVA: 0x00067974 File Offset: 0x00065B74
		// (set) Token: 0x06002304 RID: 8964 RVA: 0x00067986 File Offset: 0x00065B86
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

		// Token: 0x06002305 RID: 8965 RVA: 0x0006799C File Offset: 0x00065B9C
		public LinkedDataFormulaField Copy()
		{
			return new LinkedDataFormulaField
			{
				formulaTokens = this.FormulaTokens
			};
		}

		// Token: 0x04001085 RID: 4229
		private Ptg[] formulaTokens;
	}
}
