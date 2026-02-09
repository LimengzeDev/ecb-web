using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200052F RID: 1327
	[AttributeUsage(AttributeTargets.Method)]
	public class ConnectionConsumerAttribute : Attribute
	{
		// Token: 0x06004360 RID: 17248 RVA: 0x000DDF29 File Offset: 0x000DC129
		public ConnectionConsumerAttribute(string displayName)
		{
			if (string.IsNullOrEmpty(displayName))
			{
				throw new ArgumentNullException("displayName");
			}
			this._displayName = displayName;
			this._allowsMultipleConnections = false;
		}

		// Token: 0x06004361 RID: 17249 RVA: 0x000DDF52 File Offset: 0x000DC152
		public ConnectionConsumerAttribute(string displayName, string id) : this(displayName)
		{
			if (string.IsNullOrEmpty(id))
			{
				throw new ArgumentNullException("id");
			}
			this._id = id;
		}

		// Token: 0x06004362 RID: 17250 RVA: 0x000DDF75 File Offset: 0x000DC175
		public ConnectionConsumerAttribute(string displayName, Type connectionPointType) : this(displayName)
		{
			if (connectionPointType == null)
			{
				throw new ArgumentNullException("connectionPointType");
			}
			this._connectionPointType = connectionPointType;
		}

		// Token: 0x06004363 RID: 17251 RVA: 0x000DDF99 File Offset: 0x000DC199
		public ConnectionConsumerAttribute(string displayName, string id, Type connectionPointType) : this(displayName, connectionPointType)
		{
			if (string.IsNullOrEmpty(id))
			{
				throw new ArgumentNullException("id");
			}
			this._id = id;
		}

		// Token: 0x170013BC RID: 5052
		// (get) Token: 0x06004364 RID: 17252 RVA: 0x000DDFBD File Offset: 0x000DC1BD
		// (set) Token: 0x06004365 RID: 17253 RVA: 0x000DDFC5 File Offset: 0x000DC1C5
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

		// Token: 0x170013BD RID: 5053
		// (get) Token: 0x06004366 RID: 17254 RVA: 0x000DDFCE File Offset: 0x000DC1CE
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

		// Token: 0x170013BE RID: 5054
		// (get) Token: 0x06004367 RID: 17255 RVA: 0x000DDFE4 File Offset: 0x000DC1E4
		public virtual string DisplayName
		{
			get
			{
				return this.DisplayNameValue;
			}
		}

		// Token: 0x170013BF RID: 5055
		// (get) Token: 0x06004368 RID: 17256 RVA: 0x000DDFEC File Offset: 0x000DC1EC
		// (set) Token: 0x06004369 RID: 17257 RVA: 0x000DDFF4 File Offset: 0x000DC1F4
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

		// Token: 0x170013C0 RID: 5056
		// (get) Token: 0x0600436A RID: 17258 RVA: 0x000DDFFD File Offset: 0x000DC1FD
		public Type ConnectionPointType
		{
			get
			{
				if (WebPartUtil.IsConnectionPointTypeValid(this._connectionPointType, true))
				{
					return this._connectionPointType;
				}
				throw new InvalidOperationException(SR.GetString("ConnectionConsumerAttribute_InvalidConnectionPointType", new object[]
				{
					this._connectionPointType.Name
				}));
			}
		}

		// Token: 0x040025D7 RID: 9687
		private string _displayName;

		// Token: 0x040025D8 RID: 9688
		private string _id;

		// Token: 0x040025D9 RID: 9689
		private Type _connectionPointType;

		// Token: 0x040025DA RID: 9690
		private bool _allowsMultipleConnections;
	}
}
