using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000532 RID: 1330
	[AttributeUsage(AttributeTargets.Method)]
	public class ConnectionProviderAttribute : Attribute
	{
		// Token: 0x0600437D RID: 17277 RVA: 0x000DE26A File Offset: 0x000DC46A
		public ConnectionProviderAttribute(string displayName)
		{
			if (string.IsNullOrEmpty(displayName))
			{
				throw new ArgumentNullException("displayName");
			}
			this._displayName = displayName;
			this._allowsMultipleConnections = true;
		}

		// Token: 0x0600437E RID: 17278 RVA: 0x000DE293 File Offset: 0x000DC493
		public ConnectionProviderAttribute(string displayName, string id) : this(displayName)
		{
			if (string.IsNullOrEmpty(id))
			{
				throw new ArgumentNullException("id");
			}
			this._id = id;
		}

		// Token: 0x0600437F RID: 17279 RVA: 0x000DE2B6 File Offset: 0x000DC4B6
		public ConnectionProviderAttribute(string displayName, Type connectionPointType) : this(displayName)
		{
			if (connectionPointType == null)
			{
				throw new ArgumentNullException("connectionPointType");
			}
			this._connectionPointType = connectionPointType;
		}

		// Token: 0x06004380 RID: 17280 RVA: 0x000DE2DA File Offset: 0x000DC4DA
		public ConnectionProviderAttribute(string displayName, string id, Type connectionPointType) : this(displayName, connectionPointType)
		{
			if (string.IsNullOrEmpty(id))
			{
				throw new ArgumentNullException("id");
			}
			this._id = id;
		}

		// Token: 0x170013C8 RID: 5064
		// (get) Token: 0x06004381 RID: 17281 RVA: 0x000DE2FE File Offset: 0x000DC4FE
		// (set) Token: 0x06004382 RID: 17282 RVA: 0x000DE306 File Offset: 0x000DC506
		public bool AllowsMultipleConnections
		{
			get
			{
				return this._allowsMultipleConnections;
			}
			set
			{
				this._allowsMultipleConnections = value;
			}
		}

		// Token: 0x170013C9 RID: 5065
		// (get) Token: 0x06004383 RID: 17283 RVA: 0x000DE30F File Offset: 0x000DC50F
		public string ID
		{
			get
			{
				if (this._id == null)
				{
					return string.Empty;
				}
				return this._id;
			}
		}

		// Token: 0x170013CA RID: 5066
		// (get) Token: 0x06004384 RID: 17284 RVA: 0x000DE325 File Offset: 0x000DC525
		public virtual string DisplayName
		{
			get
			{
				return this.DisplayNameValue;
			}
		}

		// Token: 0x170013CB RID: 5067
		// (get) Token: 0x06004385 RID: 17285 RVA: 0x000DE32D File Offset: 0x000DC52D
		// (set) Token: 0x06004386 RID: 17286 RVA: 0x000DE335 File Offset: 0x000DC535
		protected string DisplayNameValue
		{
			get
			{
				return this._displayName;
			}
			set
			{
				this._displayName = value;
			}
		}

		// Token: 0x170013CC RID: 5068
		// (get) Token: 0x06004387 RID: 17287 RVA: 0x000DE33E File Offset: 0x000DC53E
		public Type ConnectionPointType
		{
			get
			{
				if (WebPartUtil.IsConnectionPointTypeValid(this._connectionPointType, false))
				{
					return this._connectionPointType;
				}
				throw new InvalidOperationException(SR.GetString("ConnectionProviderAttribute_InvalidConnectionPointType", new object[]
				{
					this._connectionPointType.Name
				}));
			}
		}

		// Token: 0x040025E4 RID: 9700
		private string _displayName;

		// Token: 0x040025E5 RID: 9701
		private string _id;

		// Token: 0x040025E6 RID: 9702
		private Type _connectionPointType;

		// Token: 0x040025E7 RID: 9703
		private bool _allowsMultipleConnections;
	}
}
