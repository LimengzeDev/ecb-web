using System;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x02000259 RID: 601
	public abstract class GridItem
	{
		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x0600244A RID: 9290 RVA: 0x000B0CE7 File Offset: 0x000AEEE7
		// (set) Token: 0x0600244B RID: 9291 RVA: 0x000B0CEF File Offset: 0x000AEEEF
		[SRCategory("CatData")]
		[Localizable(false)]
		[Bindable(true)]
		[SRDescription("ControlTagDescr")]
		[DefaultValue(null)]
		[TypeConverter(typeof(StringConverter))]
		public object Tag
		{
			get
			{
				return this.userData;
			}
			set
			{
				this.userData = value;
			}
		}

		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x0600244C RID: 9292
		public abstract GridItemCollection GridItems { get; }

		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x0600244D RID: 9293
		public abstract GridItemType GridItemType { get; }

		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x0600244E RID: 9294
		public abstract string Label { get; }

		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x0600244F RID: 9295
		public abstract GridItem Parent { get; }

		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x06002450 RID: 9296
		public abstract PropertyDescriptor PropertyDescriptor { get; }

		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x06002451 RID: 9297
		public abstract object Value { get; }

		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x06002452 RID: 9298 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		public virtual bool Expandable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x06002453 RID: 9299 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		// (set) Token: 0x06002454 RID: 9300 RVA: 0x000B0CF8 File Offset: 0x000AEEF8
		public virtual bool Expanded
		{
			get
			{
				return false;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("GridItemNotExpandable"));
			}
		}

		// Token: 0x06002455 RID: 9301
		public abstract bool Select();

		// Token: 0x04000F9E RID: 3998
		private object userData;
	}
}
