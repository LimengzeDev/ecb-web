using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200043C RID: 1084
	public interface IDataBoundControl
	{
		// Token: 0x17000F36 RID: 3894
		// (get) Token: 0x06003481 RID: 13441
		// (set) Token: 0x06003482 RID: 13442
		string DataSourceID { get; set; }

		// Token: 0x17000F37 RID: 3895
		// (get) Token: 0x06003483 RID: 13443
		IDataSource DataSourceObject { get; }

		// Token: 0x17000F38 RID: 3896
		// (get) Token: 0x06003484 RID: 13444
		// (set) Token: 0x06003485 RID: 13445
		object DataSource { get; set; }

		// Token: 0x17000F39 RID: 3897
		// (get) Token: 0x06003486 RID: 13446
		// (set) Token: 0x06003487 RID: 13447
		string[] DataKeyNames { get; set; }

		// Token: 0x17000F3A RID: 3898
		// (get) Token: 0x06003488 RID: 13448
		// (set) Token: 0x06003489 RID: 13449
		string DataMember { get; set; }
	}
}
