using System;

namespace Ionic.Zip
{
	// Token: 0x02000039 RID: 57
	public class SelfExtractorSaveOptions
	{
		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060002F4 RID: 756 RVA: 0x00012248 File Offset: 0x00010448
		// (set) Token: 0x060002F5 RID: 757 RVA: 0x00012250 File Offset: 0x00010450
		public SelfExtractorFlavor Flavor { get; set; }

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060002F6 RID: 758 RVA: 0x0001225C File Offset: 0x0001045C
		// (set) Token: 0x060002F7 RID: 759 RVA: 0x00012264 File Offset: 0x00010464
		public string PostExtractCommandLine { get; set; }

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060002F8 RID: 760 RVA: 0x00012270 File Offset: 0x00010470
		// (set) Token: 0x060002F9 RID: 761 RVA: 0x00012278 File Offset: 0x00010478
		public string DefaultExtractDirectory { get; set; }

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060002FA RID: 762 RVA: 0x00012284 File Offset: 0x00010484
		// (set) Token: 0x060002FB RID: 763 RVA: 0x0001228C File Offset: 0x0001048C
		public string IconFile { get; set; }

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060002FC RID: 764 RVA: 0x00012298 File Offset: 0x00010498
		// (set) Token: 0x060002FD RID: 765 RVA: 0x000122A0 File Offset: 0x000104A0
		public bool Quiet { get; set; }

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060002FE RID: 766 RVA: 0x000122AC File Offset: 0x000104AC
		// (set) Token: 0x060002FF RID: 767 RVA: 0x000122B4 File Offset: 0x000104B4
		public ExtractExistingFileAction ExtractExistingFile { get; set; }

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000300 RID: 768 RVA: 0x000122C0 File Offset: 0x000104C0
		// (set) Token: 0x06000301 RID: 769 RVA: 0x000122C8 File Offset: 0x000104C8
		public bool RemoveUnpackedFilesAfterExecute { get; set; }

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000302 RID: 770 RVA: 0x000122D4 File Offset: 0x000104D4
		// (set) Token: 0x06000303 RID: 771 RVA: 0x000122DC File Offset: 0x000104DC
		public Version FileVersion { get; set; }

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000304 RID: 772 RVA: 0x000122E8 File Offset: 0x000104E8
		// (set) Token: 0x06000305 RID: 773 RVA: 0x000122F0 File Offset: 0x000104F0
		public string ProductVersion { get; set; }

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000306 RID: 774 RVA: 0x000122FC File Offset: 0x000104FC
		// (set) Token: 0x06000307 RID: 775 RVA: 0x00012304 File Offset: 0x00010504
		public string Copyright { get; set; }

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000308 RID: 776 RVA: 0x00012310 File Offset: 0x00010510
		// (set) Token: 0x06000309 RID: 777 RVA: 0x00012318 File Offset: 0x00010518
		public string Description { get; set; }

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600030A RID: 778 RVA: 0x00012324 File Offset: 0x00010524
		// (set) Token: 0x0600030B RID: 779 RVA: 0x0001232C File Offset: 0x0001052C
		public string ProductName { get; set; }
	}
}
