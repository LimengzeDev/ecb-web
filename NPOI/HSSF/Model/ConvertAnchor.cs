using System;
using NPOI.DDF;
using NPOI.HSSF.UserModel;

namespace NPOI.HSSF.Model
{
	// Token: 0x02000182 RID: 386
	public class ConvertAnchor
	{
		// Token: 0x06000B95 RID: 2965 RVA: 0x0002C854 File Offset: 0x0002AA54
		public static EscherRecord CreateAnchor(HSSFAnchor userAnchor)
		{
			if (userAnchor is HSSFClientAnchor)
			{
				HSSFClientAnchor hssfclientAnchor = (HSSFClientAnchor)userAnchor;
				return new EscherClientAnchorRecord
				{
					RecordId = -4080,
					Options = 0,
					Flag = (short)hssfclientAnchor.AnchorType,
					Col1 = (short)Math.Min(hssfclientAnchor.Col1, hssfclientAnchor.Col2),
					Dx1 = (short)hssfclientAnchor.Dx1,
					Row1 = (short)Math.Min(hssfclientAnchor.Row1, hssfclientAnchor.Row2),
					Dy1 = (short)hssfclientAnchor.Dy1,
					Col2 = (short)Math.Max(hssfclientAnchor.Col1, hssfclientAnchor.Col2),
					Dx2 = (short)hssfclientAnchor.Dx2,
					Row2 = (short)Math.Max(hssfclientAnchor.Row1, hssfclientAnchor.Row2),
					Dy2 = (short)hssfclientAnchor.Dy2
				};
			}
			HSSFChildAnchor hssfchildAnchor = (HSSFChildAnchor)userAnchor;
			return new EscherChildAnchorRecord
			{
				RecordId = -4081,
				Options = 0,
				Dx1 = (int)((short)Math.Min(hssfchildAnchor.Dx1, hssfchildAnchor.Dx2)),
				Dy1 = (int)((short)Math.Min(hssfchildAnchor.Dy1, hssfchildAnchor.Dy2)),
				Dx2 = (int)((short)Math.Max(hssfchildAnchor.Dx2, hssfchildAnchor.Dx1)),
				Dy2 = (int)((short)Math.Max(hssfchildAnchor.Dy2, hssfchildAnchor.Dy1))
			};
		}
	}
}
