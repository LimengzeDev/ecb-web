using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000583 RID: 1411
	[TypeConverter(typeof(ExpandableObjectConverter))]
	[ParseChildren(true, "Transformers")]
	public sealed class WebPartConnection
	{
		// Token: 0x06004780 RID: 18304 RVA: 0x000EBC4C File Offset: 0x000E9E4C
		public WebPartConnection()
		{
			this._isStatic = true;
			this._isShared = true;
		}

		// Token: 0x17001512 RID: 5394
		// (get) Token: 0x06004781 RID: 18305 RVA: 0x000EBC64 File Offset: 0x000E9E64
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public WebPart Consumer
		{
			get
			{
				string consumerID = this.ConsumerID;
				if (consumerID.Length == 0)
				{
					throw new InvalidOperationException(SR.GetString("WebPartConnection_ConsumerIDNotSet"));
				}
				if (this._webPartManager != null)
				{
					return this._webPartManager.WebParts[consumerID];
				}
				return null;
			}
		}

		// Token: 0x17001513 RID: 5395
		// (get) Token: 0x06004782 RID: 18306 RVA: 0x000EBCAC File Offset: 0x000E9EAC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public ConsumerConnectionPoint ConsumerConnectionPoint
		{
			get
			{
				WebPart consumer = this.Consumer;
				if (consumer != null && this._webPartManager != null)
				{
					return this._webPartManager.GetConsumerConnectionPoint(consumer, this.ConsumerConnectionPointID);
				}
				return null;
			}
		}

		// Token: 0x17001514 RID: 5396
		// (get) Token: 0x06004783 RID: 18307 RVA: 0x000EBCDF File Offset: 0x000E9EDF
		// (set) Token: 0x06004784 RID: 18308 RVA: 0x000EBCFA File Offset: 0x000E9EFA
		[DefaultValue("default")]
		public string ConsumerConnectionPointID
		{
			get
			{
				if (string.IsNullOrEmpty(this._consumerConnectionPointID))
				{
					return ConnectionPoint.DefaultID;
				}
				return this._consumerConnectionPointID;
			}
			set
			{
				this._consumerConnectionPointID = value;
			}
		}

		// Token: 0x17001515 RID: 5397
		// (get) Token: 0x06004785 RID: 18309 RVA: 0x000EBD03 File Offset: 0x000E9F03
		// (set) Token: 0x06004786 RID: 18310 RVA: 0x000EBD19 File Offset: 0x000E9F19
		[DefaultValue("")]
		public string ConsumerID
		{
			get
			{
				if (this._consumerID == null)
				{
					return string.Empty;
				}
				return this._consumerID;
			}
			set
			{
				this._consumerID = value;
			}
		}

		// Token: 0x17001516 RID: 5398
		// (get) Token: 0x06004787 RID: 18311 RVA: 0x000EBD22 File Offset: 0x000E9F22
		// (set) Token: 0x06004788 RID: 18312 RVA: 0x000EBD2A File Offset: 0x000E9F2A
		internal bool Deleted
		{
			get
			{
				return this._deleted;
			}
			set
			{
				this._deleted = value;
			}
		}

		// Token: 0x17001517 RID: 5399
		// (get) Token: 0x06004789 RID: 18313 RVA: 0x000EBD33 File Offset: 0x000E9F33
		// (set) Token: 0x0600478A RID: 18314 RVA: 0x000EBD49 File Offset: 0x000E9F49
		[DefaultValue("")]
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
			set
			{
				this._id = value;
			}
		}

		// Token: 0x17001518 RID: 5400
		// (get) Token: 0x0600478B RID: 18315 RVA: 0x000EBD52 File Offset: 0x000E9F52
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsActive
		{
			get
			{
				return this._isActive;
			}
		}

		// Token: 0x17001519 RID: 5401
		// (get) Token: 0x0600478C RID: 18316 RVA: 0x000EBD5A File Offset: 0x000E9F5A
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsShared
		{
			get
			{
				return this._isShared;
			}
		}

		// Token: 0x1700151A RID: 5402
		// (get) Token: 0x0600478D RID: 18317 RVA: 0x000EBD62 File Offset: 0x000E9F62
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsStatic
		{
			get
			{
				return this._isStatic;
			}
		}

		// Token: 0x1700151B RID: 5403
		// (get) Token: 0x0600478E RID: 18318 RVA: 0x000EBD6C File Offset: 0x000E9F6C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public WebPart Provider
		{
			get
			{
				string providerID = this.ProviderID;
				if (providerID.Length == 0)
				{
					throw new InvalidOperationException(SR.GetString("WebPartConnection_ProviderIDNotSet"));
				}
				if (this._webPartManager != null)
				{
					return this._webPartManager.WebParts[providerID];
				}
				return null;
			}
		}

		// Token: 0x1700151C RID: 5404
		// (get) Token: 0x0600478F RID: 18319 RVA: 0x000EBDB4 File Offset: 0x000E9FB4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public ProviderConnectionPoint ProviderConnectionPoint
		{
			get
			{
				WebPart provider = this.Provider;
				if (provider != null && this._webPartManager != null)
				{
					return this._webPartManager.GetProviderConnectionPoint(provider, this.ProviderConnectionPointID);
				}
				return null;
			}
		}

		// Token: 0x1700151D RID: 5405
		// (get) Token: 0x06004790 RID: 18320 RVA: 0x000EBDE7 File Offset: 0x000E9FE7
		// (set) Token: 0x06004791 RID: 18321 RVA: 0x000EBE02 File Offset: 0x000EA002
		[DefaultValue("default")]
		public string ProviderConnectionPointID
		{
			get
			{
				if (string.IsNullOrEmpty(this._providerConnectionPointID))
				{
					return ConnectionPoint.DefaultID;
				}
				return this._providerConnectionPointID;
			}
			set
			{
				this._providerConnectionPointID = value;
			}
		}

		// Token: 0x1700151E RID: 5406
		// (get) Token: 0x06004792 RID: 18322 RVA: 0x000EBE0B File Offset: 0x000EA00B
		// (set) Token: 0x06004793 RID: 18323 RVA: 0x000EBE21 File Offset: 0x000EA021
		[DefaultValue("")]
		public string ProviderID
		{
			get
			{
				if (this._providerID == null)
				{
					return string.Empty;
				}
				return this._providerID;
			}
			set
			{
				this._providerID = value;
			}
		}

		// Token: 0x1700151F RID: 5407
		// (get) Token: 0x06004794 RID: 18324 RVA: 0x000EBE2A File Offset: 0x000EA02A
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public WebPartTransformer Transformer
		{
			get
			{
				if (this._transformers == null || this._transformers.Count == 0)
				{
					return null;
				}
				return this._transformers[0];
			}
		}

		// Token: 0x17001520 RID: 5408
		// (get) Token: 0x06004795 RID: 18325 RVA: 0x000EBE4F File Offset: 0x000EA04F
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		public WebPartTransformerCollection Transformers
		{
			get
			{
				if (this._transformers == null)
				{
					this._transformers = new WebPartTransformerCollection();
				}
				return this._transformers;
			}
		}

		// Token: 0x06004796 RID: 18326 RVA: 0x000EBE6C File Offset: 0x000EA06C
		internal void Activate()
		{
			this.Transformers.SetReadOnly();
			WebPart provider = this.Provider;
			WebPart consumer = this.Consumer;
			Control control = provider.ToControl();
			Control control2 = consumer.ToControl();
			ProviderConnectionPoint providerConnectionPoint = this.ProviderConnectionPoint;
			if (!providerConnectionPoint.GetEnabled(control))
			{
				consumer.SetConnectErrorMessage(SR.GetString("WebPartConnection_DisabledConnectionPoint", new object[]
				{
					providerConnectionPoint.DisplayName,
					provider.DisplayTitle
				}));
				return;
			}
			ConsumerConnectionPoint consumerConnectionPoint = this.ConsumerConnectionPoint;
			if (!consumerConnectionPoint.GetEnabled(control2))
			{
				consumer.SetConnectErrorMessage(SR.GetString("WebPartConnection_DisabledConnectionPoint", new object[]
				{
					consumerConnectionPoint.DisplayName,
					consumer.DisplayTitle
				}));
				return;
			}
			if (!provider.IsClosed && !consumer.IsClosed)
			{
				WebPartTransformer transformer = this.Transformer;
				if (transformer == null)
				{
					if (!(providerConnectionPoint.InterfaceType == consumerConnectionPoint.InterfaceType))
					{
						consumer.SetConnectErrorMessage(SR.GetString("WebPartConnection_NoCommonInterface", new string[]
						{
							providerConnectionPoint.DisplayName,
							provider.DisplayTitle,
							consumerConnectionPoint.DisplayName,
							consumer.DisplayTitle
						}));
						return;
					}
					ConnectionInterfaceCollection secondaryInterfaces = providerConnectionPoint.GetSecondaryInterfaces(control);
					if (consumerConnectionPoint.SupportsConnection(control2, secondaryInterfaces))
					{
						object @object = providerConnectionPoint.GetObject(control);
						consumerConnectionPoint.SetObject(control2, @object);
						this._isActive = true;
						return;
					}
					consumer.SetConnectErrorMessage(SR.GetString("WebPartConnection_IncompatibleSecondaryInterfaces", new string[]
					{
						consumerConnectionPoint.DisplayName,
						consumer.DisplayTitle,
						providerConnectionPoint.DisplayName,
						provider.DisplayTitle
					}));
					return;
				}
				else
				{
					Type type = transformer.GetType();
					if (!this._webPartManager.AvailableTransformers.Contains(type))
					{
						string @string;
						if (this._webPartManager.Context != null && this._webPartManager.Context.IsCustomErrorEnabled)
						{
							@string = SR.GetString("WebPartConnection_TransformerNotAvailable");
						}
						else
						{
							@string = SR.GetString("WebPartConnection_TransformerNotAvailableWithType", new object[]
							{
								type.FullName
							});
						}
						consumer.SetConnectErrorMessage(@string);
					}
					Type consumerType = WebPartTransformerAttribute.GetConsumerType(type);
					Type providerType = WebPartTransformerAttribute.GetProviderType(type);
					if (providerConnectionPoint.InterfaceType == consumerType && providerType == consumerConnectionPoint.InterfaceType)
					{
						if (consumerConnectionPoint.SupportsConnection(control2, ConnectionInterfaceCollection.Empty))
						{
							object object2 = providerConnectionPoint.GetObject(control);
							object data = transformer.Transform(object2);
							consumerConnectionPoint.SetObject(control2, data);
							this._isActive = true;
							return;
						}
						consumer.SetConnectErrorMessage(SR.GetString("WebPartConnection_ConsumerRequiresSecondaryInterfaces", new object[]
						{
							consumerConnectionPoint.DisplayName,
							consumer.DisplayTitle
						}));
						return;
					}
					else
					{
						if (providerConnectionPoint.InterfaceType != consumerType)
						{
							string string2;
							if (this._webPartManager.Context != null && this._webPartManager.Context.IsCustomErrorEnabled)
							{
								string2 = SR.GetString("WebPartConnection_IncompatibleProviderTransformer", new object[]
								{
									providerConnectionPoint.DisplayName,
									provider.DisplayTitle
								});
							}
							else
							{
								string2 = SR.GetString("WebPartConnection_IncompatibleProviderTransformerWithType", new object[]
								{
									providerConnectionPoint.DisplayName,
									provider.DisplayTitle,
									type.FullName
								});
							}
							consumer.SetConnectErrorMessage(string2);
							return;
						}
						string string3;
						if (this._webPartManager.Context != null && this._webPartManager.Context.IsCustomErrorEnabled)
						{
							string3 = SR.GetString("WebPartConnection_IncompatibleConsumerTransformer", new object[]
							{
								consumerConnectionPoint.DisplayName,
								consumer.DisplayTitle
							});
						}
						else
						{
							string3 = SR.GetString("WebPartConnection_IncompatibleConsumerTransformerWithType", new object[]
							{
								type.FullName,
								consumerConnectionPoint.DisplayName,
								consumer.DisplayTitle
							});
						}
						consumer.SetConnectErrorMessage(string3);
					}
				}
			}
		}

		// Token: 0x06004797 RID: 18327 RVA: 0x000EC209 File Offset: 0x000EA409
		internal bool ConflictsWith(WebPartConnection otherConnection)
		{
			return this.ConflictsWithConsumer(otherConnection) || this.ConflictsWithProvider(otherConnection);
		}

		// Token: 0x06004798 RID: 18328 RVA: 0x000EC21D File Offset: 0x000EA41D
		internal bool ConflictsWithConsumer(WebPartConnection otherConnection)
		{
			return !this.ConsumerConnectionPoint.AllowsMultipleConnections && this.Consumer == otherConnection.Consumer && this.ConsumerConnectionPoint == otherConnection.ConsumerConnectionPoint;
		}

		// Token: 0x06004799 RID: 18329 RVA: 0x000EC24A File Offset: 0x000EA44A
		internal bool ConflictsWithProvider(WebPartConnection otherConnection)
		{
			return !this.ProviderConnectionPoint.AllowsMultipleConnections && this.Provider == otherConnection.Provider && this.ProviderConnectionPoint == otherConnection.ProviderConnectionPoint;
		}

		// Token: 0x0600479A RID: 18330 RVA: 0x000EC277 File Offset: 0x000EA477
		internal void SetIsShared(bool isShared)
		{
			this._isShared = isShared;
		}

		// Token: 0x0600479B RID: 18331 RVA: 0x000EC280 File Offset: 0x000EA480
		internal void SetIsStatic(bool isStatic)
		{
			this._isStatic = isStatic;
		}

		// Token: 0x0600479C RID: 18332 RVA: 0x000EC289 File Offset: 0x000EA489
		internal void SetTransformer(WebPartTransformer transformer)
		{
			if (this.Transformers.Count == 0)
			{
				this.Transformers.Add(transformer);
				return;
			}
			this.Transformers[0] = transformer;
		}

		// Token: 0x0600479D RID: 18333 RVA: 0x000EC2B3 File Offset: 0x000EA4B3
		internal void SetWebPartManager(WebPartManager webPartManager)
		{
			this._webPartManager = webPartManager;
		}

		// Token: 0x0600479E RID: 18334 RVA: 0x000A99E5 File Offset: 0x000A7BE5
		public override string ToString()
		{
			return base.GetType().Name;
		}

		// Token: 0x040026F8 RID: 9976
		private string _consumerConnectionPointID;

		// Token: 0x040026F9 RID: 9977
		private string _consumerID;

		// Token: 0x040026FA RID: 9978
		private bool _deleted;

		// Token: 0x040026FB RID: 9979
		private string _id;

		// Token: 0x040026FC RID: 9980
		private bool _isActive;

		// Token: 0x040026FD RID: 9981
		private bool _isShared;

		// Token: 0x040026FE RID: 9982
		private bool _isStatic;

		// Token: 0x040026FF RID: 9983
		private string _providerConnectionPointID;

		// Token: 0x04002700 RID: 9984
		private string _providerID;

		// Token: 0x04002701 RID: 9985
		private WebPartTransformerCollection _transformers;

		// Token: 0x04002702 RID: 9986
		private WebPartManager _webPartManager;
	}
}
