using System;
using System.ComponentModel;
using System.Design;

namespace System.Data.Design
{
	// Token: 0x02000232 RID: 562
	[DataSourceXmlClass("DbCommand")]
	[DefaultProperty("CommandText")]
	internal class DbSourceCommand : DataSourceComponent, ICloneable, INamedObject
	{
		// Token: 0x060014EB RID: 5355 RVA: 0x00077B1D File Offset: 0x00075D1D
		public DbSourceCommand()
		{
			this.commandText = string.Empty;
			this.commandType = CommandType.Text;
			this.parameterCollection = new DbSourceParameterCollection(this);
		}

		// Token: 0x060014EC RID: 5356 RVA: 0x00077B43 File Offset: 0x00075D43
		public DbSourceCommand(DbSource parent, CommandOperation operation) : this()
		{
			this.SetParent(parent);
			this.CommandOperation = operation;
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x060014ED RID: 5357 RVA: 0x00077B59 File Offset: 0x00075D59
		// (set) Token: 0x060014EE RID: 5358 RVA: 0x00077B61 File Offset: 0x00075D61
		internal CommandOperation CommandOperation
		{
			get
			{
				return this.commandOperation;
			}
			set
			{
				this.commandOperation = value;
			}
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x060014EF RID: 5359 RVA: 0x00077B6A File Offset: 0x00075D6A
		// (set) Token: 0x060014F0 RID: 5360 RVA: 0x00077B72 File Offset: 0x00075D72
		[DataSourceXmlElement]
		[Browsable(false)]
		public string CommandText
		{
			get
			{
				return this.commandText;
			}
			set
			{
				this.commandText = value;
			}
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x060014F1 RID: 5361 RVA: 0x00077B7B File Offset: 0x00075D7B
		// (set) Token: 0x060014F2 RID: 5362 RVA: 0x00077B84 File Offset: 0x00075D84
		[DataSourceXmlAttribute(ItemType = typeof(CommandType))]
		[DefaultValue(CommandType.Text)]
		public CommandType CommandType
		{
			get
			{
				return this.commandType;
			}
			set
			{
				if (value == CommandType.TableDirect && this._parent != null && this._parent.Connection != null)
				{
					string provider = this._parent.Connection.Provider;
					if (!StringUtil.EqualValue(provider, "System.Data.OleDb"))
					{
						throw new Exception(SR.GetString("DD_E_TableDirectValidForOleDbOnly"));
					}
				}
				this.commandType = value;
			}
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x060014F3 RID: 5363 RVA: 0x00077BE3 File Offset: 0x00075DE3
		// (set) Token: 0x060014F4 RID: 5364 RVA: 0x00077BEB File Offset: 0x00075DEB
		[Browsable(false)]
		[DataSourceXmlAttribute(ItemType = typeof(bool))]
		public bool ModifiedByUser
		{
			get
			{
				return this.modifiedByUser;
			}
			set
			{
				this.modifiedByUser = value;
			}
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x060014F5 RID: 5365 RVA: 0x00077BF4 File Offset: 0x00075DF4
		// (set) Token: 0x060014F6 RID: 5366 RVA: 0x00077BFC File Offset: 0x00075DFC
		[Browsable(false)]
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x060014F7 RID: 5367 RVA: 0x00077C05 File Offset: 0x00075E05
		[DataSourceXmlSubItem(ItemType = typeof(DesignParameter))]
		public DbSourceParameterCollection Parameters
		{
			get
			{
				return this.parameterCollection;
			}
		}

		// Token: 0x060014F8 RID: 5368 RVA: 0x00077C0D File Offset: 0x00075E0D
		private bool ShouldSerializeParameters()
		{
			return this.parameterCollection != null && 0 < this.parameterCollection.Count;
		}

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x060014F9 RID: 5369 RVA: 0x00077C27 File Offset: 0x00075E27
		[Browsable(false)]
		public override object Parent
		{
			get
			{
				return this._parent;
			}
		}

		// Token: 0x060014FA RID: 5370 RVA: 0x00077C30 File Offset: 0x00075E30
		public object Clone()
		{
			DbSourceCommand dbSourceCommand = new DbSourceCommand();
			dbSourceCommand.commandText = this.commandText;
			dbSourceCommand.commandType = this.commandType;
			dbSourceCommand.commandOperation = this.commandOperation;
			dbSourceCommand.parameterCollection = (DbSourceParameterCollection)this.parameterCollection.Clone();
			dbSourceCommand.parameterCollection.CollectionHost = dbSourceCommand;
			return dbSourceCommand;
		}

		// Token: 0x060014FB RID: 5371 RVA: 0x00077C8A File Offset: 0x00075E8A
		internal void SetParent(DbSource parent)
		{
			this._parent = parent;
		}

		// Token: 0x060014FC RID: 5372 RVA: 0x00077C93 File Offset: 0x00075E93
		public override string ToString()
		{
			if (StringUtil.NotEmptyAfterTrim(((INamedObject)this).Name))
			{
				return ((INamedObject)this).Name;
			}
			return base.ToString();
		}

		// Token: 0x04000B0F RID: 2831
		private DbSource _parent;

		// Token: 0x04000B10 RID: 2832
		private CommandOperation commandOperation;

		// Token: 0x04000B11 RID: 2833
		private string commandText;

		// Token: 0x04000B12 RID: 2834
		private CommandType commandType;

		// Token: 0x04000B13 RID: 2835
		private DbSourceParameterCollection parameterCollection;

		// Token: 0x04000B14 RID: 2836
		private bool modifiedByUser;

		// Token: 0x04000B15 RID: 2837
		private string name;
	}
}
