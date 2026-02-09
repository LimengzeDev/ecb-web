using System;

namespace System.Web.Management
{
	// Token: 0x02000187 RID: 391
	internal class WebEventFieldData
	{
		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x0600151F RID: 5407 RVA: 0x00040CA9 File Offset: 0x0003EEA9
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x06001520 RID: 5408 RVA: 0x00040CB1 File Offset: 0x0003EEB1
		public string Data
		{
			get
			{
				return this._data;
			}
		}

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x06001521 RID: 5409 RVA: 0x00040CB9 File Offset: 0x0003EEB9
		public WebEventFieldType Type
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x06001522 RID: 5410 RVA: 0x00040CC1 File Offset: 0x0003EEC1
		public WebEventFieldData(string name, string data, WebEventFieldType type)
		{
			this._name = name;
			this._data = data;
			this._type = type;
		}

		// Token: 0x04001626 RID: 5670
		private string _name;

		// Token: 0x04001627 RID: 5671
		private string _data;

		// Token: 0x04001628 RID: 5672
		private WebEventFieldType _type;
	}
}
