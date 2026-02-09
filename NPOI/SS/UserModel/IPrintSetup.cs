using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x020003AF RID: 943
	public interface IPrintSetup
	{
		// Token: 0x17000AC4 RID: 2756
		// (get) Token: 0x0600241C RID: 9244
		// (set) Token: 0x0600241D RID: 9245
		short PaperSize { get; set; }

		// Token: 0x17000AC5 RID: 2757
		// (get) Token: 0x0600241E RID: 9246
		// (set) Token: 0x0600241F RID: 9247
		short Scale { get; set; }

		// Token: 0x17000AC6 RID: 2758
		// (get) Token: 0x06002420 RID: 9248
		// (set) Token: 0x06002421 RID: 9249
		short PageStart { get; set; }

		// Token: 0x17000AC7 RID: 2759
		// (get) Token: 0x06002422 RID: 9250
		// (set) Token: 0x06002423 RID: 9251
		short FitWidth { get; set; }

		// Token: 0x17000AC8 RID: 2760
		// (get) Token: 0x06002424 RID: 9252
		// (set) Token: 0x06002425 RID: 9253
		short FitHeight { get; set; }

		// Token: 0x17000AC9 RID: 2761
		// (get) Token: 0x06002426 RID: 9254
		// (set) Token: 0x06002427 RID: 9255
		bool LeftToRight { get; set; }

		// Token: 0x17000ACA RID: 2762
		// (get) Token: 0x06002428 RID: 9256
		// (set) Token: 0x06002429 RID: 9257
		bool Landscape { get; set; }

		// Token: 0x17000ACB RID: 2763
		// (get) Token: 0x0600242A RID: 9258
		// (set) Token: 0x0600242B RID: 9259
		bool ValidSettings { get; set; }

		// Token: 0x17000ACC RID: 2764
		// (get) Token: 0x0600242C RID: 9260
		// (set) Token: 0x0600242D RID: 9261
		bool NoColor { get; set; }

		// Token: 0x17000ACD RID: 2765
		// (get) Token: 0x0600242E RID: 9262
		// (set) Token: 0x0600242F RID: 9263
		bool Draft { get; set; }

		// Token: 0x17000ACE RID: 2766
		// (get) Token: 0x06002430 RID: 9264
		// (set) Token: 0x06002431 RID: 9265
		bool Notes { get; set; }

		// Token: 0x17000ACF RID: 2767
		// (get) Token: 0x06002432 RID: 9266
		// (set) Token: 0x06002433 RID: 9267
		bool NoOrientation { get; set; }

		// Token: 0x17000AD0 RID: 2768
		// (get) Token: 0x06002434 RID: 9268
		// (set) Token: 0x06002435 RID: 9269
		bool UsePage { get; set; }

		// Token: 0x17000AD1 RID: 2769
		// (get) Token: 0x06002436 RID: 9270
		// (set) Token: 0x06002437 RID: 9271
		short HResolution { get; set; }

		// Token: 0x17000AD2 RID: 2770
		// (get) Token: 0x06002438 RID: 9272
		// (set) Token: 0x06002439 RID: 9273
		short VResolution { get; set; }

		// Token: 0x17000AD3 RID: 2771
		// (get) Token: 0x0600243A RID: 9274
		// (set) Token: 0x0600243B RID: 9275
		double HeaderMargin { get; set; }

		// Token: 0x17000AD4 RID: 2772
		// (get) Token: 0x0600243C RID: 9276
		// (set) Token: 0x0600243D RID: 9277
		double FooterMargin { get; set; }

		// Token: 0x17000AD5 RID: 2773
		// (get) Token: 0x0600243E RID: 9278
		// (set) Token: 0x0600243F RID: 9279
		short Copies { get; set; }

		// Token: 0x17000AD6 RID: 2774
		// (get) Token: 0x06002440 RID: 9280
		// (set) Token: 0x06002441 RID: 9281
		bool EndNote { get; set; }

		// Token: 0x17000AD7 RID: 2775
		// (get) Token: 0x06002442 RID: 9282
		// (set) Token: 0x06002443 RID: 9283
		DisplayCellErrorType CellError { get; set; }
	}
}
