using System;
using System.ComponentModel;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004D3 RID: 1235
	public class CT_RevisionSheetRename
	{
		// Token: 0x06003049 RID: 12361 RVA: 0x0007A26E File Offset: 0x0007846E
		public CT_RevisionSheetRename()
		{
			this.extLstField = new CT_ExtensionList();
			this.uaField = false;
			this.raField = false;
		}

		// Token: 0x17001197 RID: 4503
		// (get) Token: 0x0600304A RID: 12362 RVA: 0x0007A28F File Offset: 0x0007848F
		// (set) Token: 0x0600304B RID: 12363 RVA: 0x0007A297 File Offset: 0x00078497
		public CT_ExtensionList extLst
		{
			get
			{
				return this.extLstField;
			}
			set
			{
				this.extLstField = value;
			}
		}

		// Token: 0x17001198 RID: 4504
		// (get) Token: 0x0600304C RID: 12364 RVA: 0x0007A2A0 File Offset: 0x000784A0
		// (set) Token: 0x0600304D RID: 12365 RVA: 0x0007A2A8 File Offset: 0x000784A8
		public uint rId
		{
			get
			{
				return this.rIdField;
			}
			set
			{
				this.rIdField = value;
			}
		}

		// Token: 0x17001199 RID: 4505
		// (get) Token: 0x0600304E RID: 12366 RVA: 0x0007A2B1 File Offset: 0x000784B1
		// (set) Token: 0x0600304F RID: 12367 RVA: 0x0007A2B9 File Offset: 0x000784B9
		[DefaultValue(false)]
		public bool ua
		{
			get
			{
				return this.uaField;
			}
			set
			{
				this.uaField = value;
			}
		}

		// Token: 0x1700119A RID: 4506
		// (get) Token: 0x06003050 RID: 12368 RVA: 0x0007A2C2 File Offset: 0x000784C2
		// (set) Token: 0x06003051 RID: 12369 RVA: 0x0007A2CA File Offset: 0x000784CA
		[DefaultValue(false)]
		public bool ra
		{
			get
			{
				return this.raField;
			}
			set
			{
				this.raField = value;
			}
		}

		// Token: 0x1700119B RID: 4507
		// (get) Token: 0x06003052 RID: 12370 RVA: 0x0007A2D3 File Offset: 0x000784D3
		// (set) Token: 0x06003053 RID: 12371 RVA: 0x0007A2DB File Offset: 0x000784DB
		public uint sheetId
		{
			get
			{
				return this.sheetIdField;
			}
			set
			{
				this.sheetIdField = value;
			}
		}

		// Token: 0x1700119C RID: 4508
		// (get) Token: 0x06003054 RID: 12372 RVA: 0x0007A2E4 File Offset: 0x000784E4
		// (set) Token: 0x06003055 RID: 12373 RVA: 0x0007A2EC File Offset: 0x000784EC
		public string oldName
		{
			get
			{
				return this.oldNameField;
			}
			set
			{
				this.oldNameField = value;
			}
		}

		// Token: 0x1700119D RID: 4509
		// (get) Token: 0x06003056 RID: 12374 RVA: 0x0007A2F5 File Offset: 0x000784F5
		// (set) Token: 0x06003057 RID: 12375 RVA: 0x0007A2FD File Offset: 0x000784FD
		public string newName
		{
			get
			{
				return this.newNameField;
			}
			set
			{
				this.newNameField = value;
			}
		}

		// Token: 0x04001F25 RID: 7973
		private CT_ExtensionList extLstField;

		// Token: 0x04001F26 RID: 7974
		private uint rIdField;

		// Token: 0x04001F27 RID: 7975
		private bool uaField;

		// Token: 0x04001F28 RID: 7976
		private bool raField;

		// Token: 0x04001F29 RID: 7977
		private uint sheetIdField;

		// Token: 0x04001F2A RID: 7978
		private string oldNameField;

		// Token: 0x04001F2B RID: 7979
		private string newNameField;
	}
}
