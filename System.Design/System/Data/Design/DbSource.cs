using System;
using System.CodeDom;
using System.ComponentModel;
using System.Xml;

namespace System.Data.Design
{
	// Token: 0x02000231 RID: 561
	[DataSourceXmlClass("DbSource")]
	internal class DbSource : Source, IDataSourceXmlSpecialOwner
	{
		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x060014BB RID: 5307 RVA: 0x000775AC File Offset: 0x000757AC
		protected internal override DataSourceCollectionBase CollectionParent
		{
			get
			{
				if (base.CollectionParent != null)
				{
					return base.CollectionParent;
				}
				if (this.owner != null && this.owner is DesignTable && ((DesignTable)this.owner).MainSource == this)
				{
					return ((DesignTable)this.owner).Sources;
				}
				return null;
			}
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x060014BC RID: 5308 RVA: 0x00077602 File Offset: 0x00075802
		// (set) Token: 0x060014BD RID: 5309 RVA: 0x0007761E File Offset: 0x0007581E
		[Browsable(false)]
		[DataSourceXmlAttribute]
		public string ConnectionRef
		{
			get
			{
				if (this.connection != null)
				{
					return this.connection.Name;
				}
				return this.connectionRef;
			}
			set
			{
				this.connectionRef = value;
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x060014BE RID: 5310 RVA: 0x00077627 File Offset: 0x00075827
		[Browsable(false)]
		[DataSourceXmlAttribute(SpecialWay = true)]
		public Type ScalarCallRetval
		{
			get
			{
				return this.scalarCallRetval;
			}
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x060014BF RID: 5311 RVA: 0x0007762F File Offset: 0x0007582F
		// (set) Token: 0x060014C0 RID: 5312 RVA: 0x00077637 File Offset: 0x00075837
		[DefaultValue(null)]
		[RefreshProperties(RefreshProperties.All)]
		public IDesignConnection Connection
		{
			get
			{
				return this.connection;
			}
			set
			{
				this.connection = value;
			}
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x060014C1 RID: 5313 RVA: 0x00077640 File Offset: 0x00075840
		// (set) Token: 0x060014C2 RID: 5314 RVA: 0x00077648 File Offset: 0x00075848
		[DefaultValue(TypeEnum.CLR)]
		[DataSourceXmlAttribute]
		public TypeEnum MethodsParameterType
		{
			get
			{
				return this.parameterType;
			}
			set
			{
				this.parameterType = value;
			}
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x060014C3 RID: 5315 RVA: 0x00077651 File Offset: 0x00075851
		public CommandOperation CommandOperation
		{
			get
			{
				if (this.SelectCommand != null)
				{
					return CommandOperation.Select;
				}
				if (this.InsertCommand != null)
				{
					return CommandOperation.Insert;
				}
				if (this.UpdateCommand != null)
				{
					return CommandOperation.Update;
				}
				if (this.DeleteCommand != null)
				{
					return CommandOperation.Delete;
				}
				return CommandOperation.Unknown;
			}
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x060014C4 RID: 5316 RVA: 0x0007767C File Offset: 0x0007587C
		// (set) Token: 0x060014C5 RID: 5317 RVA: 0x00077684 File Offset: 0x00075884
		[DefaultValue(MemberAttributes.Public)]
		[DataSourceXmlAttribute]
		public MemberAttributes FillMethodModifier
		{
			get
			{
				return base.Modifier;
			}
			set
			{
				base.Modifier = value;
			}
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x060014C6 RID: 5318 RVA: 0x0007768D File Offset: 0x0007588D
		// (set) Token: 0x060014C7 RID: 5319 RVA: 0x00077695 File Offset: 0x00075895
		[DefaultValue(MemberAttributes.Public)]
		[DataSourceXmlAttribute]
		public MemberAttributes GetMethodModifier
		{
			get
			{
				return this.getMethodModifier;
			}
			set
			{
				this.getMethodModifier = value;
			}
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x060014C8 RID: 5320 RVA: 0x0007769E File Offset: 0x0007589E
		// (set) Token: 0x060014C9 RID: 5321 RVA: 0x000776C4 File Offset: 0x000758C4
		[Browsable(false)]
		public override string Name
		{
			get
			{
				if (StringUtil.Empty(base.Name) && this.generateMethods == GenerateMethodTypes.Get)
				{
					return this.GetMethodName;
				}
				return base.Name;
			}
			set
			{
				if (this.name != value)
				{
					this.name = value;
					SourceCollection sourceCollection = this.CollectionParent as SourceCollection;
					if (sourceCollection != null)
					{
						sourceCollection.ValidateUniqueDbSourceName(this, value, true);
					}
				}
			}
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x060014CA RID: 5322 RVA: 0x000776FE File Offset: 0x000758FE
		// (set) Token: 0x060014CB RID: 5323 RVA: 0x00077706 File Offset: 0x00075906
		[DataSourceXmlAttribute]
		[DefaultValue("Fill")]
		public string FillMethodName
		{
			get
			{
				return this.Name;
			}
			set
			{
				this.Name = value;
			}
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x060014CC RID: 5324 RVA: 0x0007770F File Offset: 0x0007590F
		// (set) Token: 0x060014CD RID: 5325 RVA: 0x0007774C File Offset: 0x0007594C
		[DefaultValue("GetData")]
		[DataSourceXmlAttribute]
		public string GetMethodName
		{
			get
			{
				if (StringUtil.EmptyOrSpace(this.getMethodName) && this.CollectionParent != null)
				{
					if (base.IsMainSource)
					{
						this.GetMethodName = "GetData";
					}
					else
					{
						this.GetMethodName = "GetDataBy";
					}
				}
				return this.getMethodName;
			}
			set
			{
				this.getMethodName = value;
			}
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x060014CE RID: 5326 RVA: 0x00077755 File Offset: 0x00075955
		// (set) Token: 0x060014CF RID: 5327 RVA: 0x0007775D File Offset: 0x0007595D
		[DataSourceXmlAttribute]
		public string UserGetMethodName
		{
			get
			{
				return this.userGetMethodName;
			}
			set
			{
				this.userGetMethodName = value;
			}
		}

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x060014D0 RID: 5328 RVA: 0x00077766 File Offset: 0x00075966
		// (set) Token: 0x060014D1 RID: 5329 RVA: 0x0007776E File Offset: 0x0007596E
		[DefaultValue(GenerateMethodTypes.Both)]
		[DataSourceXmlAttribute]
		[RefreshProperties(RefreshProperties.All)]
		public GenerateMethodTypes GenerateMethods
		{
			get
			{
				return this.generateMethods;
			}
			set
			{
				this.generateMethods = value;
			}
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x060014D2 RID: 5330 RVA: 0x00077777 File Offset: 0x00075977
		// (set) Token: 0x060014D3 RID: 5331 RVA: 0x0007777F File Offset: 0x0007597F
		[DefaultValue(true)]
		[DataSourceXmlAttribute]
		public bool GeneratePagingMethods
		{
			get
			{
				return this.generatePagingMethods;
			}
			set
			{
				this.generatePagingMethods = value;
			}
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x060014D4 RID: 5332 RVA: 0x00077788 File Offset: 0x00075988
		[Browsable(false)]
		public override object Parent
		{
			get
			{
				if (base.Parent != null)
				{
					return base.Parent;
				}
				return base.Owner;
			}
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x060014D5 RID: 5333 RVA: 0x0007779F File Offset: 0x0007599F
		[Browsable(false)]
		public override string PublicTypeName
		{
			get
			{
				DesignTable designTable = base.Owner as DesignTable;
				return "Query";
			}
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x060014D6 RID: 5334 RVA: 0x000777B2 File Offset: 0x000759B2
		// (set) Token: 0x060014D7 RID: 5335 RVA: 0x000777BA File Offset: 0x000759BA
		[DataSourceXmlAttribute]
		[Browsable(false)]
		public QueryType QueryType
		{
			get
			{
				return this.queryType;
			}
			set
			{
				this.queryType = value;
				if (this.queryType != QueryType.Rowset)
				{
					this.GenerateMethods = GenerateMethodTypes.Fill;
				}
			}
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x060014D8 RID: 5336 RVA: 0x000777D2 File Offset: 0x000759D2
		// (set) Token: 0x060014D9 RID: 5337 RVA: 0x000777DA File Offset: 0x000759DA
		[DataSourceXmlSubItem(Name = "SelectCommand", ItemType = typeof(DbSourceCommand))]
		[Browsable(false)]
		public DbSourceCommand SelectCommand
		{
			get
			{
				return this.selectCommand;
			}
			set
			{
				if (this.selectCommand != null)
				{
					this.selectCommand.SetParent(null);
				}
				this.selectCommand = value;
				if (this.selectCommand != null)
				{
					this.selectCommand.SetParent(this);
					this.selectCommand.CommandOperation = CommandOperation.Select;
				}
			}
		}

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x060014DA RID: 5338 RVA: 0x00077817 File Offset: 0x00075A17
		// (set) Token: 0x060014DB RID: 5339 RVA: 0x0007781F File Offset: 0x00075A1F
		[DataSourceXmlSubItem(Name = "UpdateCommand", ItemType = typeof(DbSourceCommand))]
		[Browsable(false)]
		public DbSourceCommand UpdateCommand
		{
			get
			{
				return this.updateCommand;
			}
			set
			{
				if (this.updateCommand != null)
				{
					this.updateCommand.SetParent(null);
				}
				this.updateCommand = value;
				if (this.updateCommand != null)
				{
					this.updateCommand.SetParent(this);
					this.updateCommand.CommandOperation = CommandOperation.Update;
				}
			}
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x060014DC RID: 5340 RVA: 0x0007785C File Offset: 0x00075A5C
		// (set) Token: 0x060014DD RID: 5341 RVA: 0x00077864 File Offset: 0x00075A64
		[DataSourceXmlSubItem(Name = "DeleteCommand", ItemType = typeof(DbSourceCommand))]
		[Browsable(false)]
		public DbSourceCommand DeleteCommand
		{
			get
			{
				return this.deleteCommand;
			}
			set
			{
				if (this.deleteCommand != null)
				{
					this.deleteCommand.SetParent(null);
				}
				this.deleteCommand = value;
				if (this.deleteCommand != null)
				{
					this.deleteCommand.SetParent(this);
					this.deleteCommand.CommandOperation = CommandOperation.Delete;
				}
			}
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x060014DE RID: 5342 RVA: 0x000778A1 File Offset: 0x00075AA1
		// (set) Token: 0x060014DF RID: 5343 RVA: 0x000778A9 File Offset: 0x00075AA9
		[DataSourceXmlSubItem(Name = "InsertCommand", ItemType = typeof(DbSourceCommand))]
		[Browsable(false)]
		public DbSourceCommand InsertCommand
		{
			get
			{
				return this.insertCommand;
			}
			set
			{
				if (this.insertCommand != null)
				{
					this.insertCommand.SetParent(null);
				}
				this.insertCommand = value;
				if (this.insertCommand != null)
				{
					this.insertCommand.SetParent(this);
					this.insertCommand.CommandOperation = CommandOperation.Insert;
				}
			}
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x060014E0 RID: 5344 RVA: 0x000778E6 File Offset: 0x00075AE6
		// (set) Token: 0x060014E1 RID: 5345 RVA: 0x000778EE File Offset: 0x00075AEE
		[DataSourceXmlAttribute]
		public DbObjectType DbObjectType
		{
			get
			{
				return this.dbObjectType;
			}
			set
			{
				this.dbObjectType = value;
			}
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x060014E2 RID: 5346 RVA: 0x000778F7 File Offset: 0x00075AF7
		// (set) Token: 0x060014E3 RID: 5347 RVA: 0x000778FF File Offset: 0x00075AFF
		[DataSourceXmlAttribute]
		public bool UseOptimisticConcurrency
		{
			get
			{
				return this.useOptimisticConcurrency;
			}
			set
			{
				this.useOptimisticConcurrency = value;
			}
		}

		// Token: 0x060014E4 RID: 5348 RVA: 0x00077908 File Offset: 0x00075B08
		internal override bool NameExist(string nameToCheck)
		{
			return StringUtil.EqualValue(this.FillMethodName, nameToCheck, true) || StringUtil.EqualValue(this.GetMethodName, nameToCheck, true);
		}

		// Token: 0x060014E5 RID: 5349 RVA: 0x00077928 File Offset: 0x00075B28
		public override object Clone()
		{
			DbSource dbSource = new DbSource();
			if (this.connection != null)
			{
				dbSource.connection = (DesignConnection)this.connection.Clone();
			}
			if (this.selectCommand != null)
			{
				dbSource.selectCommand = (DbSourceCommand)this.selectCommand.Clone();
				dbSource.selectCommand.SetParent(dbSource);
			}
			if (this.insertCommand != null)
			{
				dbSource.insertCommand = (DbSourceCommand)this.insertCommand.Clone();
				dbSource.insertCommand.SetParent(dbSource);
			}
			if (this.updateCommand != null)
			{
				dbSource.updateCommand = (DbSourceCommand)this.updateCommand.Clone();
				dbSource.updateCommand.SetParent(dbSource);
			}
			if (this.deleteCommand != null)
			{
				dbSource.deleteCommand = (DbSourceCommand)this.deleteCommand.Clone();
				dbSource.deleteCommand.SetParent(dbSource);
			}
			dbSource.Name = this.Name;
			dbSource.Modifier = base.Modifier;
			dbSource.scalarCallRetval = this.scalarCallRetval;
			dbSource.generateMethods = this.generateMethods;
			dbSource.queryType = this.queryType;
			dbSource.getMethodModifier = this.getMethodModifier;
			dbSource.getMethodName = this.getMethodName;
			dbSource.generatePagingMethods = this.generatePagingMethods;
			return dbSource;
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x060014E6 RID: 5350 RVA: 0x00077A62 File Offset: 0x00075C62
		// (set) Token: 0x060014E7 RID: 5351 RVA: 0x00077A6A File Offset: 0x00075C6A
		[DataSourceXmlAttribute]
		public bool GenerateShortCommands
		{
			get
			{
				return this.generateShortCommands;
			}
			set
			{
				this.generateShortCommands = value;
			}
		}

		// Token: 0x060014E8 RID: 5352 RVA: 0x00077A74 File Offset: 0x00075C74
		internal DbSourceCommand GetActiveCommand()
		{
			switch (this.CommandOperation)
			{
			case CommandOperation.Select:
				return this.SelectCommand;
			case CommandOperation.Insert:
				return this.InsertCommand;
			case CommandOperation.Update:
				return this.UpdateCommand;
			case CommandOperation.Delete:
				return this.DeleteCommand;
			default:
				return null;
			}
		}

		// Token: 0x060014E9 RID: 5353 RVA: 0x00077ABF File Offset: 0x00075CBF
		void IDataSourceXmlSpecialOwner.ReadSpecialItem(string propertyName, XmlNode xmlNode, DataSourceXmlSerializer serializer)
		{
			if (propertyName.Equals("ScalarCallRetval"))
			{
				this.scalarCallRetval = typeof(object);
				if (StringUtil.NotEmptyAfterTrim(xmlNode.InnerText))
				{
					this.scalarCallRetval = Type.GetType(xmlNode.InnerText, false);
				}
			}
		}

		// Token: 0x060014EA RID: 5354 RVA: 0x00077AFD File Offset: 0x00075CFD
		void IDataSourceXmlSpecialOwner.WriteSpecialItem(string propertyName, XmlWriter writer, DataSourceXmlSerializer serializer)
		{
			if (propertyName.Equals("ScalarCallRetval"))
			{
				writer.WriteString(this.scalarCallRetval.AssemblyQualifiedName);
			}
		}

		// Token: 0x04000AF6 RID: 2806
		private IDesignConnection connection;

		// Token: 0x04000AF7 RID: 2807
		private DbSourceCommand selectCommand;

		// Token: 0x04000AF8 RID: 2808
		private DbSourceCommand insertCommand;

		// Token: 0x04000AF9 RID: 2809
		private DbSourceCommand updateCommand;

		// Token: 0x04000AFA RID: 2810
		private DbSourceCommand deleteCommand;

		// Token: 0x04000AFB RID: 2811
		private DbObjectType dbObjectType;

		// Token: 0x04000AFC RID: 2812
		private string connectionRef;

		// Token: 0x04000AFD RID: 2813
		private Type scalarCallRetval = typeof(object);

		// Token: 0x04000AFE RID: 2814
		private string userGetMethodName;

		// Token: 0x04000AFF RID: 2815
		private string getMethodName;

		// Token: 0x04000B00 RID: 2816
		private MemberAttributes getMethodModifier = MemberAttributes.Public;

		// Token: 0x04000B01 RID: 2817
		private QueryType queryType;

		// Token: 0x04000B02 RID: 2818
		private GenerateMethodTypes generateMethods = GenerateMethodTypes.Both;

		// Token: 0x04000B03 RID: 2819
		private bool generatePagingMethods;

		// Token: 0x04000B04 RID: 2820
		private bool generateShortCommands = true;

		// Token: 0x04000B05 RID: 2821
		private bool useOptimisticConcurrency = true;

		// Token: 0x04000B06 RID: 2822
		private TypeEnum parameterType;

		// Token: 0x04000B07 RID: 2823
		internal const string TYPE_NAME_FOR_QUERY = "Query";

		// Token: 0x04000B08 RID: 2824
		internal const string TYPE_NAME_FOR_FUNCTION = "Query";

		// Token: 0x04000B09 RID: 2825
		private const string PROPERTY_COMMANDTEXT = "CommandText";

		// Token: 0x04000B0A RID: 2826
		internal const string INSTANCE_NAME_FOR_FILLMETHOD_MAIN = "Fill";

		// Token: 0x04000B0B RID: 2827
		internal const string INSTANCE_NAME_FOR_GETMETHOD_MAIN = "GetData";

		// Token: 0x04000B0C RID: 2828
		internal const string INSTANCE_NAME_FOR_FILLMETHOD = "FillBy";

		// Token: 0x04000B0D RID: 2829
		internal const string INSTANCE_NAME_FOR_GETMETHOD = "GetDataBy";

		// Token: 0x04000B0E RID: 2830
		internal const string INSTANCE_NAME_FOR_FUNCTION = "Query";
	}
}
