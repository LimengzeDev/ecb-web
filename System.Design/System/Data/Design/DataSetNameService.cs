using System;

namespace System.Data.Design
{
	// Token: 0x02000262 RID: 610
	internal class DataSetNameService : SimpleNameService
	{
		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x06001771 RID: 6001 RVA: 0x00081808 File Offset: 0x0007FA08
		internal new static DataSetNameService DefaultInstance
		{
			get
			{
				if (DataSetNameService.defaultInstance == null)
				{
					DataSetNameService.defaultInstance = new DataSetNameService();
				}
				return DataSetNameService.defaultInstance;
			}
		}

		// Token: 0x06001772 RID: 6002 RVA: 0x00003937 File Offset: 0x00001B37
		public override void ValidateName(string name)
		{
		}

		// Token: 0x04000BFD RID: 3069
		private static DataSetNameService defaultInstance;
	}
}
