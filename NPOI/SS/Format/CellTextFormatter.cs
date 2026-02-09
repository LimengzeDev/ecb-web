using System;
using System.Text;
using System.Text.RegularExpressions;

namespace NPOI.SS.Format
{
	// Token: 0x02000232 RID: 562
	public class CellTextFormatter : CellFormatter
	{
		// Token: 0x0600144B RID: 5195 RVA: 0x0004AE6C File Offset: 0x0004906C
		public CellTextFormatter(string format) : base(format)
		{
			int[] array = new int[1];
			CellTextFormatter.PartHandler partHandler = new CellTextFormatter.PartHandler(array[0]);
			this.desc = CellFormatPart.ParseFormat(format, CellFormatType.TEXT, partHandler).ToString();
			this.textPos = new int[partHandler.NumPlace];
			int startIndex = this.desc.Length - 1;
			for (int i = 0; i < this.textPos.Length; i++)
			{
				this.textPos[i] = this.desc.LastIndexOf("\0", startIndex);
				startIndex = this.textPos[i] - 1;
			}
		}

		// Token: 0x0600144C RID: 5196 RVA: 0x0004AF00 File Offset: 0x00049100
		public override void FormatValue(StringBuilder toAppendTo, object obj)
		{
			int length = toAppendTo.Length;
			string text = obj.ToString();
			if (obj is bool)
			{
				text = text.ToUpper();
			}
			toAppendTo.Append(this.desc);
			for (int i = 0; i < this.textPos.Length; i++)
			{
				int num = length + this.textPos[i];
				toAppendTo.Remove(num, 1).Insert(num, text);
			}
		}

		// Token: 0x0600144D RID: 5197 RVA: 0x0004AF65 File Offset: 0x00049165
		public override void SimpleValue(StringBuilder toAppendTo, object value)
		{
			CellTextFormatter.SIMPLE_TEXT.FormatValue(toAppendTo, value);
		}

		// Token: 0x04000B76 RID: 2934
		private int[] textPos;

		// Token: 0x04000B77 RID: 2935
		private string desc;

		// Token: 0x04000B78 RID: 2936
		internal static CellFormatter SIMPLE_TEXT = new CellTextFormatter("@");

		// Token: 0x02000233 RID: 563
		private class PartHandler : CellFormatPart.IPartHandler
		{
			// Token: 0x17000599 RID: 1433
			// (get) Token: 0x0600144F RID: 5199 RVA: 0x0004AF84 File Offset: 0x00049184
			public int NumPlace
			{
				get
				{
					return this.numplace;
				}
			}

			// Token: 0x06001450 RID: 5200 RVA: 0x0004AF8C File Offset: 0x0004918C
			public PartHandler(int numPlace)
			{
				this.numplace = numPlace;
			}

			// Token: 0x06001451 RID: 5201 RVA: 0x0004AF9B File Offset: 0x0004919B
			public string HandlePart(Match m, string part, CellFormatType type, StringBuilder desc)
			{
				if (part.Equals("@"))
				{
					this.numplace++;
					return "\0";
				}
				return null;
			}

			// Token: 0x04000B79 RID: 2937
			private int numplace;
		}
	}
}
