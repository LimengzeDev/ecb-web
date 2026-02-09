using System;
using System.Text;
using NPOI.OpenXmlFormats.Wordprocessing;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000B4 RID: 180
	public class TOC
	{
		// Token: 0x0600095C RID: 2396 RVA: 0x0002423B File Offset: 0x0002243B
		public TOC() : this(new CT_SdtBlock())
		{
		}

		// Token: 0x0600095D RID: 2397 RVA: 0x00024248 File Offset: 0x00022448
		public TOC(CT_SdtBlock block)
		{
			this.block = block;
			CT_SdtPr ct_SdtPr = block.AddNewSdtPr();
			CT_DecimalNumber ct_DecimalNumber = ct_SdtPr.AddNewId();
			ct_DecimalNumber.val = "4844945";
			ct_SdtPr.AddNewDocPartObj().AddNewDocPartGallery().val = "Table of contents";
			CT_SdtEndPr ct_SdtEndPr = block.AddNewSdtEndPr();
			CT_RPr ct_RPr = ct_SdtEndPr.AddNewRPr();
			CT_Fonts ct_Fonts = ct_RPr.AddNewRFonts();
			ct_Fonts.asciiTheme = ST_Theme.minorHAnsi;
			ct_Fonts.eastAsiaTheme = ST_Theme.minorHAnsi;
			ct_Fonts.hAnsiTheme = ST_Theme.minorHAnsi;
			ct_Fonts.cstheme = ST_Theme.minorBidi;
			ct_RPr.AddNewB().val = false;
			ct_RPr.AddNewBCs().val = false;
			ct_RPr.AddNewColor().val = "auto";
			ct_RPr.AddNewSz().val = 24UL;
			ct_RPr.AddNewSzCs().val = 24UL;
			CT_SdtContentBlock ct_SdtContentBlock = block.AddNewSdtContent();
			CT_P ct_P = ct_SdtContentBlock.AddNewP();
			byte[] bytes = Encoding.Unicode.GetBytes("00EF7E24");
			ct_P.rsidR = bytes;
			ct_P.rsidRDefault = bytes;
			ct_P.AddNewPPr().AddNewPStyle().val = "TOCHeading";
			ct_P.AddNewR().AddNewT().Value = "Table of Contents";
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x0002436A File Offset: 0x0002256A
		public CT_SdtBlock GetBlock()
		{
			return this.block;
		}

		// Token: 0x0600095F RID: 2399 RVA: 0x00024374 File Offset: 0x00022574
		public void AddRow(int level, string title, int page, string bookmarkRef)
		{
			CT_SdtContentBlock sdtContent = this.block.sdtContent;
			CT_P ct_P = sdtContent.AddNewP();
			byte[] bytes = Encoding.Unicode.GetBytes("00EF7E24");
			ct_P.rsidR = bytes;
			ct_P.rsidRDefault = bytes;
			CT_PPr ct_PPr = ct_P.AddNewPPr();
			ct_PPr.AddNewPStyle().val = "TOC" + level;
			CT_Tabs ct_Tabs = ct_PPr.AddNewTabs();
			CT_TabStop ct_TabStop = ct_Tabs.AddNewTab();
			ct_TabStop.val = ST_TabJc.right;
			ct_TabStop.leader = ST_TabTlc.dot;
			ct_TabStop.pos = "8290";
			ct_PPr.AddNewRPr().AddNewNoProof();
			CT_R ct_R = ct_P.AddNewR();
			ct_R.AddNewRPr().AddNewNoProof();
			ct_R.AddNewT().Value = title;
			ct_R = ct_P.AddNewR();
			ct_R.AddNewRPr().AddNewNoProof();
			ct_R.AddNewTab();
			ct_R = ct_P.AddNewR();
			ct_R.AddNewRPr().AddNewNoProof();
			ct_R.AddNewFldChar().fldCharType = ST_FldCharType.begin;
			ct_R = ct_P.AddNewR();
			ct_R.AddNewRPr().AddNewNoProof();
			CT_Text ct_Text = ct_R.AddNewInstrText();
			ct_Text.space = "preserve";
			ct_Text.Value = " PAGEREF _Toc" + bookmarkRef + " \\h ";
			ct_P.AddNewR().AddNewRPr().AddNewNoProof();
			ct_R = ct_P.AddNewR();
			ct_R.AddNewRPr().AddNewNoProof();
			ct_R.AddNewFldChar().fldCharType = ST_FldCharType.separate;
			ct_R = ct_P.AddNewR();
			ct_R.AddNewRPr().AddNewNoProof();
			ct_R.AddNewT().Value = page.ToString();
			ct_R = ct_P.AddNewR();
			ct_R.AddNewRPr().AddNewNoProof();
			ct_R.AddNewFldChar().fldCharType = ST_FldCharType.end;
		}

		// Token: 0x04000316 RID: 790
		private CT_SdtBlock block;
	}
}
