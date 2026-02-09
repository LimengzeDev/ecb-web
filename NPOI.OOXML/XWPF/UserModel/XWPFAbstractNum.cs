using System;
using System.Collections.Generic;
using NPOI.OpenXmlFormats.Wordprocessing;
using NPOI.Util;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000B7 RID: 183
	public class XWPFAbstractNum
	{
		// Token: 0x06000960 RID: 2400 RVA: 0x0002452E File Offset: 0x0002272E
		protected XWPFAbstractNum()
		{
			this.ctAbstractNum = null;
			this.numbering = null;
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x00024566 File Offset: 0x00022766
		public XWPFAbstractNum(CT_AbstractNum abstractNum)
		{
			this.ctAbstractNum = abstractNum;
		}

		// Token: 0x06000962 RID: 2402 RVA: 0x00024596 File Offset: 0x00022796
		public XWPFAbstractNum(CT_AbstractNum ctAbstractNum, XWPFNumbering numbering)
		{
			this.ctAbstractNum = ctAbstractNum;
			this.numbering = numbering;
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x000245C3 File Offset: 0x000227C3
		public CT_AbstractNum GetAbstractNum()
		{
			return this.ctAbstractNum;
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x000245CB File Offset: 0x000227CB
		public XWPFNumbering GetNumbering()
		{
			return this.numbering;
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x000245D3 File Offset: 0x000227D3
		public CT_AbstractNum GetCTAbstractNum()
		{
			return this.ctAbstractNum;
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x000245DB File Offset: 0x000227DB
		public void SetNumbering(XWPFNumbering numbering)
		{
			this.numbering = numbering;
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000967 RID: 2407 RVA: 0x000245E4 File Offset: 0x000227E4
		// (set) Token: 0x06000968 RID: 2408 RVA: 0x000245FB File Offset: 0x000227FB
		public MultiLevelType MultiLevelType
		{
			get
			{
				return EnumConverter.ValueOf<MultiLevelType, ST_MultiLevelType>(this.ctAbstractNum.multiLevelType.val);
			}
			set
			{
				this.ctAbstractNum.multiLevelType.val = EnumConverter.ValueOf<ST_MultiLevelType, MultiLevelType>(value);
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000969 RID: 2409 RVA: 0x00024613 File Offset: 0x00022813
		// (set) Token: 0x0600096A RID: 2410 RVA: 0x00024620 File Offset: 0x00022820
		public string AbstractNumId
		{
			get
			{
				return this.ctAbstractNum.abstractNumId;
			}
			set
			{
				this.ctAbstractNum.abstractNumId = value;
			}
		}

		// Token: 0x0600096B RID: 2411 RVA: 0x00024630 File Offset: 0x00022830
		internal void InitLvl()
		{
			List<CT_Lvl> list = new List<CT_Lvl>();
			for (int i = 0; i < 9; i++)
			{
				CT_Lvl ct_Lvl = new CT_Lvl();
				ct_Lvl.start.val = "1";
				ct_Lvl.tentative = ((i == 0) ? ST_OnOff.on : ST_OnOff.off);
				ct_Lvl.ilvl = i.ToString();
				ct_Lvl.lvlJc.val = ST_Jc.left;
				ct_Lvl.numFmt.val = ST_NumberFormat.bullet;
				ct_Lvl.lvlText.val = this.lvlText[i % 3].ToString();
				CT_Ind ct_Ind = ct_Lvl.pPr.AddNewInd();
				ct_Ind.left = (420 * (i + 1)).ToString();
				ct_Ind.hanging = 420UL;
				CT_Fonts ct_Fonts = ct_Lvl.rPr.AddNewRFonts();
				ct_Fonts.ascii = "Wingdings";
				ct_Fonts.hAnsi = "Wingdings";
				ct_Fonts.hint = ST_Hint.@default;
				list.Add(ct_Lvl);
			}
			this.ctAbstractNum.lvl = list;
		}

		// Token: 0x0600096C RID: 2412 RVA: 0x0002472D File Offset: 0x0002292D
		internal void SetLevelTentative(int lvl, bool tentative)
		{
			if (tentative)
			{
				this.ctAbstractNum.lvl[lvl].tentative = ST_OnOff.on;
				return;
			}
			this.ctAbstractNum.lvl[lvl].tentative = ST_OnOff.off;
		}

		// Token: 0x0400032E RID: 814
		private CT_AbstractNum ctAbstractNum;

		// Token: 0x0400032F RID: 815
		protected XWPFNumbering numbering;

		// Token: 0x04000330 RID: 816
		private char[] lvlText = new char[]
		{
			'n',
			'l',
			'u'
		};
	}
}
