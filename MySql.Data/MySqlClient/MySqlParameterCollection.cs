using System;
using System.Collections;
using System.ComponentModel;
using System.Data.Common;
using System.Drawing.Design;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000018 RID: 24
	[ListBindable(true)]
	[Editor("MySql.Data.MySqlClient.Design.DBParametersEditor,MySql.Design", typeof(UITypeEditor))]
	public sealed class MySqlParameterCollection : DbParameterCollection
	{
		// Token: 0x060000E1 RID: 225 RVA: 0x000072AC File Offset: 0x000062AC
		internal MySqlParameterCollection(MySqlCommand cmd)
		{
			this.indexHash = new Hashtable(StringComparer.CurrentCultureIgnoreCase);
			this.Clear();
			this.owningCommand = cmd;
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x000072DC File Offset: 0x000062DC
		internal char ParameterMarker
		{
			get
			{
				if (this.owningCommand.Connection == null)
				{
					return '?';
				}
				return this.owningCommand.Connection.ParameterMarker;
			}
		}

		// Token: 0x17000037 RID: 55
		public MySqlParameter this[int index]
		{
			get
			{
				return (MySqlParameter)this.GetParameter(index);
			}
			set
			{
				this.SetParameter(index, value);
			}
		}

		// Token: 0x17000038 RID: 56
		public MySqlParameter this[string name]
		{
			get
			{
				return (MySqlParameter)this.GetParameter(name);
			}
			set
			{
				this.SetParameter(name, value);
			}
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0000732E File Offset: 0x0000632E
		public MySqlParameter Add(MySqlParameter value)
		{
			return this.InternalAdd(value, -1);
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00007338 File Offset: 0x00006338
		[Obsolete("Add(String parameterName, Object value) has been deprecated.  Use AddWithValue(String parameterName, Object value)")]
		public MySqlParameter Add(string parameterName, object value)
		{
			return this.Add(new MySqlParameter(parameterName, value));
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00007347 File Offset: 0x00006347
		public MySqlParameter AddWithValue(string parameterName, object value)
		{
			return this.Add(new MySqlParameter(parameterName, value));
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00007356 File Offset: 0x00006356
		public MySqlParameter Add(string parameterName, MySqlDbType dbType)
		{
			return this.Add(new MySqlParameter(parameterName, dbType));
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00007365 File Offset: 0x00006365
		public MySqlParameter Add(string parameterName, MySqlDbType dbType, int size)
		{
			return this.Add(new MySqlParameter(parameterName, dbType, size));
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00007375 File Offset: 0x00006375
		public MySqlParameter Add(string parameterName, MySqlDbType dbType, int size, string sourceColumn)
		{
			return this.Add(new MySqlParameter(parameterName, dbType, size, sourceColumn));
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00007388 File Offset: 0x00006388
		public override void AddRange(Array values)
		{
			foreach (object obj in values)
			{
				DbParameter value = (DbParameter)obj;
				this.Add(value);
			}
		}

		// Token: 0x060000EE RID: 238 RVA: 0x000073E0 File Offset: 0x000063E0
		private void CheckIndex(int index)
		{
			if (index < 0 || index >= this.Count)
			{
				throw new IndexOutOfRangeException("Parameter index is out of range.");
			}
		}

		// Token: 0x060000EF RID: 239 RVA: 0x000073FC File Offset: 0x000063FC
		protected override DbParameter GetParameter(string parameterName)
		{
			int num = this.IndexOf(parameterName);
			if (num < 0)
			{
				if (parameterName.StartsWith(this.ParameterMarker.ToString()))
				{
					string parameterName2 = parameterName.Substring(1);
					num = this.IndexOf(parameterName2);
					if (num != -1)
					{
						return (DbParameter)this.items[num];
					}
				}
				throw new ArgumentException("Parameter '" + parameterName + "' not found in the collection.");
			}
			return (DbParameter)this.items[num];
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00007478 File Offset: 0x00006478
		protected override DbParameter GetParameter(int index)
		{
			this.CheckIndex(index);
			return (DbParameter)this.items[index];
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00007494 File Offset: 0x00006494
		protected override void SetParameter(string parameterName, DbParameter value)
		{
			int num = this.IndexOf(parameterName);
			if (num < 0)
			{
				throw new ArgumentException("Parameter '" + parameterName + "' not found in the collection.");
			}
			this.SetParameter(num, value);
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x000074CC File Offset: 0x000064CC
		protected override void SetParameter(int index, DbParameter value)
		{
			this.CheckIndex(index);
			MySqlParameter mySqlParameter = (MySqlParameter)this.items[index];
			this.indexHash.Remove(mySqlParameter.ParameterName);
			this.items[index] = value;
			this.indexHash.Add(value.ParameterName, index);
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00007528 File Offset: 0x00006528
		public override int Add(object value)
		{
			if (!(value is MySqlParameter))
			{
				throw new MySqlException("Only MySqlParameter objects may be stored");
			}
			MySqlParameter mySqlParameter = (MySqlParameter)value;
			if (mySqlParameter.ParameterName == null || mySqlParameter.ParameterName == string.Empty)
			{
				throw new MySqlException("Parameters must be named");
			}
			mySqlParameter = this.Add(mySqlParameter);
			return this.IndexOf(mySqlParameter);
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00007584 File Offset: 0x00006584
		public override void Clear()
		{
			foreach (object obj in this.items)
			{
				MySqlParameter mySqlParameter = (MySqlParameter)obj;
				mySqlParameter.Collection = null;
			}
			this.items.Clear();
			this.indexHash.Clear();
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x000075F4 File Offset: 0x000065F4
		public override bool Contains(string parameterName)
		{
			return this.IndexOf(parameterName) != -1;
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00007603 File Offset: 0x00006603
		public override bool Contains(object value)
		{
			return this.items.Contains(value);
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00007611 File Offset: 0x00006611
		public override void CopyTo(Array array, int index)
		{
			this.items.CopyTo(array, index);
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x00007620 File Offset: 0x00006620
		public override int Count
		{
			get
			{
				return this.items.Count;
			}
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x0000762D File Offset: 0x0000662D
		public override IEnumerator GetEnumerator()
		{
			return this.items.GetEnumerator();
		}

		// Token: 0x060000FA RID: 250 RVA: 0x0000763C File Offset: 0x0000663C
		public override int IndexOf(string parameterName)
		{
			object obj = this.indexHash[parameterName];
			if (obj == null)
			{
				return -1;
			}
			return (int)obj;
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00007661 File Offset: 0x00006661
		public override int IndexOf(object value)
		{
			return this.items.IndexOf(value);
		}

		// Token: 0x060000FC RID: 252 RVA: 0x0000766F File Offset: 0x0000666F
		public override void Insert(int index, object value)
		{
			if (!(value is MySqlParameter))
			{
				throw new MySqlException("Only MySqlParameter objects may be stored");
			}
			this.InternalAdd((MySqlParameter)value, index);
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000FD RID: 253 RVA: 0x00007692 File Offset: 0x00006692
		public override bool IsFixedSize
		{
			get
			{
				return this.items.IsFixedSize;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000FE RID: 254 RVA: 0x0000769F File Offset: 0x0000669F
		public override bool IsReadOnly
		{
			get
			{
				return this.items.IsReadOnly;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000FF RID: 255 RVA: 0x000076AC File Offset: 0x000066AC
		public override bool IsSynchronized
		{
			get
			{
				return this.items.IsSynchronized;
			}
		}

		// Token: 0x06000100 RID: 256 RVA: 0x000076BC File Offset: 0x000066BC
		public override void Remove(object value)
		{
			MySqlParameter mySqlParameter = value as MySqlParameter;
			mySqlParameter.Collection = null;
			int keyIndex = this.IndexOf(mySqlParameter);
			this.items.Remove(mySqlParameter);
			this.indexHash.Remove(mySqlParameter.ParameterName);
			this.AdjustHash(keyIndex, false);
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00007704 File Offset: 0x00006704
		public override void RemoveAt(string parameterName)
		{
			DbParameter parameter = this.GetParameter(parameterName);
			this.Remove(parameter);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00007720 File Offset: 0x00006720
		public override void RemoveAt(int index)
		{
			object value = this.items[index];
			this.Remove(value);
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000103 RID: 259 RVA: 0x00007741 File Offset: 0x00006741
		public override object SyncRoot
		{
			get
			{
				return this.items.SyncRoot;
			}
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00007750 File Offset: 0x00006750
		internal void ParameterNameChanged(MySqlParameter p, string oldName, string newName)
		{
			int num = this.IndexOf(oldName);
			this.indexHash.Remove(oldName);
			this.indexHash.Add(newName, num);
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00007784 File Offset: 0x00006784
		private MySqlParameter InternalAdd(MySqlParameter value, int index)
		{
			if (value == null)
			{
				throw new ArgumentException("The MySqlParameterCollection only accepts non-null MySqlParameter type objects.", "value");
			}
			string text = value.ParameterName;
			if (this.indexHash.ContainsKey(text))
			{
				throw new MySqlException(string.Format(Resources.ParameterAlreadyDefined, value.ParameterName));
			}
			if (text[0] == this.ParameterMarker)
			{
				text = text.Substring(1, text.Length - 1);
			}
			if (this.indexHash.ContainsKey(text))
			{
				throw new MySqlException(string.Format(Resources.ParameterAlreadyDefined, value.ParameterName));
			}
			if (index == -1)
			{
				index = this.items.Add(value);
				this.indexHash.Add(value.ParameterName, index);
			}
			else
			{
				this.items.Insert(index, value);
				this.AdjustHash(index, true);
				this.indexHash.Add(value.ParameterName, index);
			}
			value.Collection = this;
			return value;
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00007874 File Offset: 0x00006874
		private void AdjustHash(int keyIndex, bool addEntry)
		{
			for (int i = 0; i < this.Count; i++)
			{
				MySqlParameter mySqlParameter = (MySqlParameter)this.items[i];
				if (!this.indexHash.ContainsKey(mySqlParameter.ParameterName))
				{
					return;
				}
				int num = (int)this.indexHash[mySqlParameter.ParameterName];
				if (num >= keyIndex)
				{
					this.indexHash[mySqlParameter.ParameterName] = (addEntry ? (num + 1) : (num - 1));
				}
			}
		}

		// Token: 0x0400013B RID: 315
		private const char DefaultParameterMarker = '?';

		// Token: 0x0400013C RID: 316
		private ArrayList items = new ArrayList();

		// Token: 0x0400013D RID: 317
		private Hashtable indexHash;

		// Token: 0x0400013E RID: 318
		private MySqlCommand owningCommand;
	}
}
