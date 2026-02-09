using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004BD RID: 1213
	public class CT_RevisionHeaders
	{
		// Token: 0x06002EE6 RID: 12006 RVA: 0x00079450 File Offset: 0x00077650
		public CT_RevisionHeaders()
		{
			this.headerField = new List<CT_RevisionHeader>();
			this.sharedField = true;
			this.diskRevisionsField = false;
			this.historyField = true;
			this.trackRevisionsField = true;
			this.exclusiveField = false;
			this.revisionIdField = 0U;
			this.versionField = 1;
			this.keepChangeHistoryField = true;
			this.protectedField = false;
			this.preserveHistoryField = 30U;
		}

		// Token: 0x170010EF RID: 4335
		// (get) Token: 0x06002EE7 RID: 12007 RVA: 0x000794B5 File Offset: 0x000776B5
		// (set) Token: 0x06002EE8 RID: 12008 RVA: 0x000794BD File Offset: 0x000776BD
		public List<CT_RevisionHeader> header
		{
			get
			{
				return this.headerField;
			}
			set
			{
				this.headerField = value;
			}
		}

		// Token: 0x170010F0 RID: 4336
		// (get) Token: 0x06002EE9 RID: 12009 RVA: 0x000794C6 File Offset: 0x000776C6
		// (set) Token: 0x06002EEA RID: 12010 RVA: 0x000794CE File Offset: 0x000776CE
		public string guid
		{
			get
			{
				return this.guidField;
			}
			set
			{
				this.guidField = value;
			}
		}

		// Token: 0x170010F1 RID: 4337
		// (get) Token: 0x06002EEB RID: 12011 RVA: 0x000794D7 File Offset: 0x000776D7
		// (set) Token: 0x06002EEC RID: 12012 RVA: 0x000794DF File Offset: 0x000776DF
		public string lastGuid
		{
			get
			{
				return this.lastGuidField;
			}
			set
			{
				this.lastGuidField = value;
			}
		}

		// Token: 0x170010F2 RID: 4338
		// (get) Token: 0x06002EED RID: 12013 RVA: 0x000794E8 File Offset: 0x000776E8
		// (set) Token: 0x06002EEE RID: 12014 RVA: 0x000794F0 File Offset: 0x000776F0
		[DefaultValue(true)]
		public bool shared
		{
			get
			{
				return this.sharedField;
			}
			set
			{
				this.sharedField = value;
			}
		}

		// Token: 0x170010F3 RID: 4339
		// (get) Token: 0x06002EEF RID: 12015 RVA: 0x000794F9 File Offset: 0x000776F9
		// (set) Token: 0x06002EF0 RID: 12016 RVA: 0x00079501 File Offset: 0x00077701
		[DefaultValue(false)]
		public bool diskRevisions
		{
			get
			{
				return this.diskRevisionsField;
			}
			set
			{
				this.diskRevisionsField = value;
			}
		}

		// Token: 0x170010F4 RID: 4340
		// (get) Token: 0x06002EF1 RID: 12017 RVA: 0x0007950A File Offset: 0x0007770A
		// (set) Token: 0x06002EF2 RID: 12018 RVA: 0x00079512 File Offset: 0x00077712
		[DefaultValue(true)]
		public bool history
		{
			get
			{
				return this.historyField;
			}
			set
			{
				this.historyField = value;
			}
		}

		// Token: 0x170010F5 RID: 4341
		// (get) Token: 0x06002EF3 RID: 12019 RVA: 0x0007951B File Offset: 0x0007771B
		// (set) Token: 0x06002EF4 RID: 12020 RVA: 0x00079523 File Offset: 0x00077723
		[DefaultValue(true)]
		public bool trackRevisions
		{
			get
			{
				return this.trackRevisionsField;
			}
			set
			{
				this.trackRevisionsField = value;
			}
		}

		// Token: 0x170010F6 RID: 4342
		// (get) Token: 0x06002EF5 RID: 12021 RVA: 0x0007952C File Offset: 0x0007772C
		// (set) Token: 0x06002EF6 RID: 12022 RVA: 0x00079534 File Offset: 0x00077734
		[DefaultValue(false)]
		public bool exclusive
		{
			get
			{
				return this.exclusiveField;
			}
			set
			{
				this.exclusiveField = value;
			}
		}

		// Token: 0x170010F7 RID: 4343
		// (get) Token: 0x06002EF7 RID: 12023 RVA: 0x0007953D File Offset: 0x0007773D
		// (set) Token: 0x06002EF8 RID: 12024 RVA: 0x00079545 File Offset: 0x00077745
		[DefaultValue(typeof(uint), "0")]
		public uint revisionId
		{
			get
			{
				return this.revisionIdField;
			}
			set
			{
				this.revisionIdField = value;
			}
		}

		// Token: 0x170010F8 RID: 4344
		// (get) Token: 0x06002EF9 RID: 12025 RVA: 0x0007954E File Offset: 0x0007774E
		// (set) Token: 0x06002EFA RID: 12026 RVA: 0x00079556 File Offset: 0x00077756
		[DefaultValue(1)]
		public int version
		{
			get
			{
				return this.versionField;
			}
			set
			{
				this.versionField = value;
			}
		}

		// Token: 0x170010F9 RID: 4345
		// (get) Token: 0x06002EFB RID: 12027 RVA: 0x0007955F File Offset: 0x0007775F
		// (set) Token: 0x06002EFC RID: 12028 RVA: 0x00079567 File Offset: 0x00077767
		[DefaultValue(true)]
		public bool keepChangeHistory
		{
			get
			{
				return this.keepChangeHistoryField;
			}
			set
			{
				this.keepChangeHistoryField = value;
			}
		}

		// Token: 0x170010FA RID: 4346
		// (get) Token: 0x06002EFD RID: 12029 RVA: 0x00079570 File Offset: 0x00077770
		// (set) Token: 0x06002EFE RID: 12030 RVA: 0x00079578 File Offset: 0x00077778
		[DefaultValue(false)]
		public bool @protected
		{
			get
			{
				return this.protectedField;
			}
			set
			{
				this.protectedField = value;
			}
		}

		// Token: 0x170010FB RID: 4347
		// (get) Token: 0x06002EFF RID: 12031 RVA: 0x00079581 File Offset: 0x00077781
		// (set) Token: 0x06002F00 RID: 12032 RVA: 0x00079589 File Offset: 0x00077789
		[DefaultValue(typeof(uint), "30")]
		public uint preserveHistory
		{
			get
			{
				return this.preserveHistoryField;
			}
			set
			{
				this.preserveHistoryField = value;
			}
		}

		// Token: 0x04001E6F RID: 7791
		private List<CT_RevisionHeader> headerField;

		// Token: 0x04001E70 RID: 7792
		private string guidField;

		// Token: 0x04001E71 RID: 7793
		private string lastGuidField;

		// Token: 0x04001E72 RID: 7794
		private bool sharedField;

		// Token: 0x04001E73 RID: 7795
		private bool diskRevisionsField;

		// Token: 0x04001E74 RID: 7796
		private bool historyField;

		// Token: 0x04001E75 RID: 7797
		private bool trackRevisionsField;

		// Token: 0x04001E76 RID: 7798
		private bool exclusiveField;

		// Token: 0x04001E77 RID: 7799
		private uint revisionIdField;

		// Token: 0x04001E78 RID: 7800
		private int versionField;

		// Token: 0x04001E79 RID: 7801
		private bool keepChangeHistoryField;

		// Token: 0x04001E7A RID: 7802
		private bool protectedField;

		// Token: 0x04001E7B RID: 7803
		private uint preserveHistoryField;
	}
}
