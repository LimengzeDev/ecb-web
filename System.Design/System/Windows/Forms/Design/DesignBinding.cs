using System;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002CB RID: 715
	[Editor("System.Windows.Forms.Design.DesignBindingEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
	internal class DesignBinding
	{
		// Token: 0x06001C46 RID: 7238 RVA: 0x000AA3EF File Offset: 0x000A85EF
		public DesignBinding(object dataSource, string dataMember)
		{
			this.dataSource = dataSource;
			this.dataMember = dataMember;
		}

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x06001C47 RID: 7239 RVA: 0x000AA405 File Offset: 0x000A8605
		public bool IsNull
		{
			get
			{
				return this.dataSource == null;
			}
		}

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x06001C48 RID: 7240 RVA: 0x000AA410 File Offset: 0x000A8610
		public object DataSource
		{
			get
			{
				return this.dataSource;
			}
		}

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x06001C49 RID: 7241 RVA: 0x000AA418 File Offset: 0x000A8618
		public string DataMember
		{
			get
			{
				return this.dataMember;
			}
		}

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x06001C4A RID: 7242 RVA: 0x000AA420 File Offset: 0x000A8620
		public string DataField
		{
			get
			{
				if (string.IsNullOrEmpty(this.dataMember))
				{
					return string.Empty;
				}
				int num = this.dataMember.LastIndexOf(".");
				if (num == -1)
				{
					return this.dataMember;
				}
				return this.dataMember.Substring(num + 1);
			}
		}

		// Token: 0x06001C4B RID: 7243 RVA: 0x000AA46A File Offset: 0x000A866A
		public bool Equals(object dataSource, string dataMember)
		{
			return dataSource == this.dataSource && string.Equals(dataMember, this.dataMember, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x040016CE RID: 5838
		private object dataSource;

		// Token: 0x040016CF RID: 5839
		private string dataMember;

		// Token: 0x040016D0 RID: 5840
		public static DesignBinding Null = new DesignBinding(null, null);
	}
}
